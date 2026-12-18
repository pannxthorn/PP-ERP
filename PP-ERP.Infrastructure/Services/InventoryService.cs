using System.Globalization;
using Microsoft.EntityFrameworkCore;
using PP_ERP.Application.Exceptions;
using PP_ERP.Application.Interfaces;
using PP_ERP.Domain.Entities;

namespace PP_ERP.Infrastructure.Services
{
    /// <summary>
    /// สต็อก + ต้นทุน FIFO แบบ real-time
    /// <list type="bullet">
    /// <item>แถวรับเข้าใน STOCK_TRANSACTION = ชั้นต้นทุน (QTY_REMAINING)</item>
    /// <item>แถวตัดออกถูกจับคู่กับชั้นรับเข้าที่เก่าที่สุดก่อน (วันที่, ID) ผลอยู่ใน STOCK_COST_ALLOCATION</item>
    /// <item>ลง/ถอยรายการ = คำนวณใหม่ตั้งแต่วันที่ของเอกสาร: ลบผลการตัดของรายการตัดออกตั้งแต่วันนั้น คืนจำนวนให้ชั้นต้นทุน แล้วตัดใหม่ตามลำดับ</item>
    /// <item>รายการตัดออกใช้ได้เฉพาะของที่รับเข้าภายในวันเดียวกันหรือก่อนหน้า สต็อกห้ามติดลบ ณ วันใด ๆ</item>
    /// </list>
    /// ล็อกด้วย sp_getapplock ต่อ บริษัท/สาขา/สินค้า ภายใน transaction เพื่อไม่ให้สองคำขอคำนวณสินค้าเดียวกันพร้อมกัน
    /// </summary>
    public class InventoryService : IInventoryService
    {
        private const int CostDecimals = 4;
        private static readonly CultureInfo Thai = new("th-TH");

        private readonly ApplicationDbContext _context;

        public InventoryService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task PostAsync(StockPosting posting, CancellationToken cancellationToken = default)
        {
            EnsureTransaction();

            foreach (var line in posting.Lines)
            {
                if (line.QtyIn < 0 || line.QtyOut < 0 || (line.QtyIn > 0 && line.QtyOut > 0))
                    throw new ArgumentException("รายการสต็อกต้องเป็นรับเข้าหรือตัดออกอย่างใดอย่างหนึ่ง และจำนวนต้องไม่ติดลบ");
            }

            var productIds = posting.Lines.Select(l => l.ProductId).Distinct().ToList();
            var stockProductIds = (await _context.PRODUCT
                    .Where(x => productIds.Contains(x.PRODUCT_ID) && x.IS_STOCK_ITEM)
                    .Select(x => x.PRODUCT_ID)
                    .ToListAsync(cancellationToken))
                .ToHashSet();

            var lines = posting.Lines
                .Where(l => stockProductIds.Contains(l.ProductId) && (l.QtyIn > 0 || l.QtyOut > 0))
                .ToList();
            if (lines.Count == 0) return;

            var alreadyPosted = await _context.STOCK_TRANSACTION.AnyAsync(
                x => x.DOCUMENT_TYPE == posting.DocumentType && x.DOCUMENT_ID == posting.DocumentId && !x.IS_DELETE, cancellationToken);
            if (alreadyPosted)
                throw new InvalidOperationException($"เอกสาร {posting.DocumentNo} ลงสต็อกไปแล้ว");

            var lockedProducts = lines.Select(l => l.ProductId).Distinct().OrderBy(x => x).ToList();
            foreach (var productId in lockedProducts)
                await LockAsync(posting.CompanyId, posting.BranchId, productId, cancellationToken);

            var now = DateTime.Now;
            var date = posting.DocumentDate.Date;
            foreach (var line in lines)
            {
                var isIn = line.QtyIn > 0;
                var costAmount = isIn ? Math.Round(line.CostAmount, CostDecimals, MidpointRounding.AwayFromZero) : 0m;
                _context.STOCK_TRANSACTION.Add(new STOCK_TRANSACTION
                {
                    COMPANY_ID = posting.CompanyId,
                    BRANCH_ID = posting.BranchId,
                    PRODUCT_ID = line.ProductId,
                    TRANSACTION_DATE = date,
                    DOCUMENT_TYPE = posting.DocumentType,
                    DOCUMENT_ID = posting.DocumentId,
                    DOCUMENT_LINE_ID = line.DocumentLineId,
                    DOCUMENT_NO = posting.DocumentNo,
                    QTY_IN = line.QtyIn,
                    QTY_OUT = line.QtyOut,
                    QTY_REMAINING = line.QtyIn,
                    UNIT_COST = isIn ? Math.Round(costAmount / line.QtyIn, CostDecimals, MidpointRounding.AwayFromZero) : 0m,
                    COST_AMOUNT = costAmount,
                    REMARK = string.IsNullOrWhiteSpace(line.Remark) ? null : line.Remark.Trim(),
                    IS_ACTIVE = true,
                    IS_DELETE = false,
                    CREATED_BY_ID = posting.UserId,
                    CREATED_DATE = now,
                    LAST_UPDATE_ID = posting.UserId,
                    LAST_UPDATE_DATE = now,
                    ROW_UN = Guid.NewGuid()
                });
            }

            await _context.SaveChangesAsync(cancellationToken);

            foreach (var productId in lockedProducts)
                await RecalculateAsync(posting.CompanyId, posting.BranchId, productId, date, posting.UserId, cancellationToken);
        }

        public async Task UnpostAsync(string documentType, int documentId, int userId, CancellationToken cancellationToken = default)
        {
            EnsureTransaction();

            var rows = await _context.STOCK_TRANSACTION
                .Where(x => x.DOCUMENT_TYPE == documentType && x.DOCUMENT_ID == documentId && !x.IS_DELETE)
                .ToListAsync(cancellationToken);
            if (rows.Count == 0) return;

            var keys = rows
                .GroupBy(x => (x.COMPANY_ID, x.BRANCH_ID, x.PRODUCT_ID))
                .Select(g => (g.Key.COMPANY_ID, g.Key.BRANCH_ID, g.Key.PRODUCT_ID, FromDate: g.Min(x => x.TRANSACTION_DATE)))
                .OrderBy(k => k.COMPANY_ID).ThenBy(k => k.BRANCH_ID).ThenBy(k => k.PRODUCT_ID)
                .ToList();

            foreach (var key in keys)
                await LockAsync(key.COMPANY_ID, key.BRANCH_ID, key.PRODUCT_ID, cancellationToken);

            var now = DateTime.Now;
            foreach (var row in rows)
            {
                row.IS_DELETE = true;
                row.IS_ACTIVE = false;
                row.QTY_REMAINING = 0;
                row.LAST_UPDATE_ID = userId;
                row.LAST_UPDATE_DATE = now;
            }

            await _context.SaveChangesAsync(cancellationToken);

            foreach (var key in keys)
                await RecalculateAsync(key.COMPANY_ID, key.BRANCH_ID, key.PRODUCT_ID, key.FromDate, userId, cancellationToken);
        }

        /// <summary>คำนวณ FIFO ของ บริษัท/สาขา/สินค้า ใหม่ตั้งแต่ fromDate</summary>
        private async Task RecalculateAsync(int companyId, int branchId, int productId, DateTime fromDate, int userId,
                                            CancellationToken cancellationToken)
        {
            var transactions = _context.STOCK_TRANSACTION
                .Where(x => x.COMPANY_ID == companyId && x.BRANCH_ID == branchId && x.PRODUCT_ID == productId);

            // 1) ลบผลการตัดของรายการตัดออกที่ถูกยกเลิก หรืออยู่ตั้งแต่วันที่ต้องคำนวณใหม่
            await _context.STOCK_COST_ALLOCATION
                .Where(a => transactions.Any(t => t.STOCK_TRANSACTION_ID == a.OUT_TRANSACTION_ID
                                                  && (t.IS_DELETE || t.TRANSACTION_DATE >= fromDate)))
                .ExecuteDeleteAsync(cancellationToken);

            // 2) ชั้นต้นทุน: คืนจำนวน/มูลค่า เหลือเฉพาะที่ถูกตัดโดยรายการก่อน fromDate
            var layers = await transactions
                .Where(x => !x.IS_DELETE && x.QTY_IN > 0)
                .OrderBy(x => x.TRANSACTION_DATE).ThenBy(x => x.STOCK_TRANSACTION_ID)
                .ToListAsync(cancellationToken);

            var layerIds = layers.Select(x => x.STOCK_TRANSACTION_ID).ToList();
            var consumed = await _context.STOCK_COST_ALLOCATION
                .Where(a => layerIds.Contains(a.IN_TRANSACTION_ID))
                .GroupBy(a => a.IN_TRANSACTION_ID)
                .Select(g => new { InId = g.Key, Qty = g.Sum(a => a.QTY), Amount = g.Sum(a => a.COST_AMOUNT) })
                .ToDictionaryAsync(x => x.InId, cancellationToken);

            var remainingAmount = new Dictionary<int, decimal>();
            foreach (var layer in layers)
            {
                var used = consumed.GetValueOrDefault(layer.STOCK_TRANSACTION_ID);
                layer.QTY_REMAINING = layer.QTY_IN - (used?.Qty ?? 0m);
                remainingAmount[layer.STOCK_TRANSACTION_ID] = layer.COST_AMOUNT - (used?.Amount ?? 0m);
            }

            // 3) ตัดใหม่ตามลำดับวันที่
            var outs = await transactions
                .Where(x => !x.IS_DELETE && x.QTY_OUT > 0 && x.TRANSACTION_DATE >= fromDate)
                .OrderBy(x => x.TRANSACTION_DATE).ThenBy(x => x.STOCK_TRANSACTION_ID)
                .ToListAsync(cancellationToken);

            var now = DateTime.Now;
            foreach (var outRow in outs)
            {
                var need = outRow.QTY_OUT;
                var cost = 0m;

                foreach (var layer in layers)
                {
                    if (need <= 0) break;
                    if (layer.TRANSACTION_DATE > outRow.TRANSACTION_DATE) break;
                    if (layer.QTY_REMAINING <= 0) continue;

                    var take = Math.Min(need, layer.QTY_REMAINING);
                    var amountLeft = remainingAmount[layer.STOCK_TRANSACTION_ID];
                    // หยิบหมดชั้น = ใช้มูลค่าที่เหลือทั้งหมด เพื่อไม่ให้มีเศษจากการปัด
                    var amount = take == layer.QTY_REMAINING
                        ? amountLeft
                        : Math.Round(take * layer.UNIT_COST, CostDecimals, MidpointRounding.AwayFromZero);

                    layer.QTY_REMAINING -= take;
                    remainingAmount[layer.STOCK_TRANSACTION_ID] = amountLeft - amount;
                    need -= take;
                    cost += amount;

                    _context.STOCK_COST_ALLOCATION.Add(new STOCK_COST_ALLOCATION
                    {
                        OUT_TRANSACTION_ID = outRow.STOCK_TRANSACTION_ID,
                        IN_TRANSACTION_ID = layer.STOCK_TRANSACTION_ID,
                        QTY = take,
                        UNIT_COST = layer.UNIT_COST,
                        COST_AMOUNT = amount,
                        CREATED_DATE = now
                    });
                }

                if (need > 0)
                    throw new ConflictException(await ShortageMessageAsync(outRow, need, cancellationToken));

                if (outRow.COST_AMOUNT != cost || outRow.UNIT_COST != Math.Round(cost / outRow.QTY_OUT, CostDecimals, MidpointRounding.AwayFromZero))
                {
                    outRow.COST_AMOUNT = cost;
                    outRow.UNIT_COST = Math.Round(cost / outRow.QTY_OUT, CostDecimals, MidpointRounding.AwayFromZero);
                    outRow.LAST_UPDATE_ID = userId;
                    outRow.LAST_UPDATE_DATE = now;
                }
            }

            await _context.SaveChangesAsync(cancellationToken);
        }

        private async Task<string> ShortageMessageAsync(STOCK_TRANSACTION outRow, decimal shortage, CancellationToken cancellationToken)
        {
            var product = await _context.PRODUCT
                .Where(x => x.PRODUCT_ID == outRow.PRODUCT_ID)
                .Select(x => new { x.PRODUCT_CODE, x.PRODUCT_NAME })
                .FirstOrDefaultAsync(cancellationToken);

            var name = product == null ? $"ID {outRow.PRODUCT_ID}" : $"{product.PRODUCT_CODE} {product.PRODUCT_NAME}";
            return $"สต็อกสินค้า {name} ไม่พอ ณ วันที่ {outRow.TRANSACTION_DATE.ToString("dd/MM/yyyy", Thai)} " +
                   $"(เอกสาร {outRow.DOCUMENT_NO} ตัดออก {outRow.QTY_OUT:N2} ขาดอยู่ {shortage:N2})";
        }

        private void EnsureTransaction()
        {
            if (_context.Database.CurrentTransaction == null)
                throw new InvalidOperationException("ต้องเรียก IInventoryService ภายใน IUnitOfWork.ExecuteInTransactionAsync");
        }

        private Task LockAsync(int companyId, int branchId, int productId, CancellationToken cancellationToken)
            => _context.Database.ExecuteSqlRawAsync(
                "DECLARE @result int; " +
                "EXEC @result = sp_getapplock @Resource = {0}, @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 30000; " +
                "IF @result < 0 THROW 51000, 'Stock lock timeout', 1;",
                new object[] { $"STOCK:{companyId}:{branchId}:{productId}" }, cancellationToken);
    }
}
