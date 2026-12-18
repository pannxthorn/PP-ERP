using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PP_ERP.Application.Common;
using PP_ERP.Application.Exceptions;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.Organization.Purchase;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.Domain.Entities;
using PP_ERP.DTO.Inventory;

namespace PP_ERP.Application.Organization.StockAdjustment
{
    /// <summary>งานที่ใช้ร่วมกันระหว่าง handler ของใบปรับปรุงสต็อก (ADJ)</summary>
    internal static class StockAdjustmentHelper
    {
        public const string DocumentName = "ใบปรับปรุงสต็อก";

        public static readonly Expression<Func<STOCK_ADJUSTMENT, RESULT_STOCK_ADJUSTMENT_DTO>> Projection = x => new RESULT_STOCK_ADJUSTMENT_DTO
        {
            STOCK_ADJUSTMENT_ID = x.STOCK_ADJUSTMENT_ID,
            STOCK_ADJUSTMENT_NO = x.STOCK_ADJUSTMENT_NO,
            STOCK_ADJUSTMENT_DATE = x.STOCK_ADJUSTMENT_DATE,
            COMPANY_ID = x.COMPANY_ID,
            BRANCH_ID = x.BRANCH_ID,
            BRANCH_NAME = x.BRANCH.BRANCH_NAME,
            REMARK = x.REMARK,
            DOCUMENT_STATUS_ID = x.DOCUMENT_STATUS_ID,
            DOCUMENT_STATUS_CODE = x.DOCUMENT_STATUS_CODE,
            DOCUMENT_STATUS_NAME = x.DOCUMENT_STATUS_NAME,
            DOCUMENT_STATUS_REASON = x.DOCUMENT_STATUS_REASON,
            APPROVED_BY_ID = x.APPROVED_BY_ID,
            APPROVED_DATE = x.APPROVED_DATE,
            LINE_COUNT = x.LINES.Count(l => !l.IS_DELETE),
            TOTAL_IN_AMOUNT = x.LINES.Where(l => !l.IS_DELETE && l.ADJUST_TYPE == StockAdjustTypes.In).Sum(l => (decimal?)l.AMOUNT) ?? 0m,
            IS_ACTIVE = x.IS_ACTIVE,
            IS_DELETE = x.IS_DELETE,
            CREATED_BY_ID = x.CREATED_BY_ID,
            CREATED_DATE = x.CREATED_DATE,
            LAST_UPDATE_ID = x.LAST_UPDATE_ID,
            LAST_UPDATE_DATE = x.LAST_UPDATE_DATE,
            ROW_UN = x.ROW_UN
        };

        public static readonly Expression<Func<STOCK_ADJUSTMENT_LINE, RESULT_STOCK_ADJUSTMENT_LINE_DTO>> LineProjection = x => new RESULT_STOCK_ADJUSTMENT_LINE_DTO
        {
            LINE_ID = x.STOCK_ADJUSTMENT_LINE_ID,
            LINE_NO = x.LINE_NO,
            ADJUST_TYPE = x.ADJUST_TYPE,
            PRODUCT_ID = x.PRODUCT_ID,
            PRODUCT_CODE = x.PRODUCT_CODE,
            PRODUCT_NAME = x.PRODUCT_NAME,
            UOM_ID = x.UOM_ID,
            UOM_NAME = x.UOM_NAME,
            QTY = x.QTY,
            UNIT_COST = x.UNIT_COST,
            AMOUNT = x.AMOUNT,
            REMARK = x.REMARK
        };

        /// <summary>
        /// หัวเอกสาร + รายการ: รายการตัดออกที่ลงสต็อกแล้วใช้ต้นทุน FIFO ปัจจุบันจาก STOCK_TRANSACTION
        /// (เปลี่ยนได้ถ้ามีเอกสารย้อนวันที่มาก่อน)
        /// </summary>
        public static async Task<RESULT_STOCK_ADJUSTMENT_DTO?> GetResultAsync(IUnitOfWork unitOfWork, int id, int companyId, int branchId)
        {
            var header = (await unitOfWork.StockAdjustment.GetManyAsync(
                x => x.STOCK_ADJUSTMENT_ID == id && x.COMPANY_ID == companyId && x.BRANCH_ID == branchId && !x.IS_DELETE,
                Projection)).FirstOrDefault();
            if (header == null) return null;

            header.LINES = (await unitOfWork.StockAdjustmentLine.GetManyAsync(
                    x => x.STOCK_ADJUSTMENT_ID == id && !x.IS_DELETE, LineProjection))
                .OrderBy(x => x.LINE_NO)
                .ToList();

            var posted = (await unitOfWork.StockTransaction.GetManyAsync(
                    x => x.DOCUMENT_TYPE == DocumentTypes.StockAdjustment && x.DOCUMENT_ID == id && !x.IS_DELETE && x.QTY_OUT > 0,
                    x => new { x.DOCUMENT_LINE_ID, x.UNIT_COST, x.COST_AMOUNT }))
                .Where(x => x.DOCUMENT_LINE_ID != null)
                .ToDictionary(x => x.DOCUMENT_LINE_ID!.Value);

            foreach (var line in header.LINES.Where(l => l.ADJUST_TYPE == StockAdjustTypes.Out))
            {
                if (posted.TryGetValue(line.LINE_ID, out var cost))
                {
                    line.UNIT_COST = cost.UNIT_COST;
                    line.AMOUNT = cost.COST_AMOUNT;
                }
            }

            header.TOTAL_IN_AMOUNT = header.LINES.Where(l => l.ADJUST_TYPE == StockAdjustTypes.In).Sum(l => l.AMOUNT);
            header.TOTAL_OUT_AMOUNT = header.LINES.Where(l => l.ADJUST_TYPE == StockAdjustTypes.Out).Sum(l => l.AMOUNT);
            return header;
        }

        public static Task<STOCK_ADJUSTMENT> LoadAsync(IUnitOfWork unitOfWork, int id, int companyId, int branchId)
            => unitOfWork.StockAdjustment.GetAsync(
                x => x.STOCK_ADJUSTMENT_ID == id && x.COMPANY_ID == companyId && x.BRANCH_ID == branchId && !x.IS_DELETE,
                q => q.Include(x => x.LINES), asNoTracking: false);

        /// <summary>ตรวจข้อมูลแล้วคัดลอกลง entity (รายการเดิม = แก้ไข, ใหม่ = เพิ่ม, ที่ไม่ได้ส่งมา = soft delete)</summary>
        public static async Task ValidateAndApplyAsync(IUnitOfWork unitOfWork, STOCK_ADJUSTMENT entity, PARAM_STOCK_ADJUSTMENT_DTO data, int userId)
        {
            if (data.STOCK_ADJUSTMENT_DATE == default)
                throw new ValidationException("กรุณาระบุวันที่ปรับปรุงสต็อก");

            var lines = data.LINES ?? new List<PARAM_STOCK_ADJUSTMENT_LINE_DTO>();
            if (lines.Count == 0)
                throw new ValidationException("กรุณาเพิ่มรายการสินค้าอย่างน้อย 1 รายการ");

            for (var i = 0; i < lines.Count; i++)
            {
                var line = lines[i];
                var no = i + 1;
                line.ADJUST_TYPE = (line.ADJUST_TYPE ?? string.Empty).Trim().ToUpperInvariant();
                if (!StockAdjustTypes.IsValid(line.ADJUST_TYPE))
                    throw new ValidationException($"รายการที่ {no}: กรุณาเลือกรับเข้าหรือตัดออก");
                if (line.PRODUCT_ID <= 0)
                    throw new ValidationException($"รายการที่ {no}: กรุณาเลือกสินค้า");
                if (line.QTY <= 0)
                    throw new ValidationException($"รายการที่ {no}: จำนวนต้องมากกว่า 0");
                if (line.ADJUST_TYPE == StockAdjustTypes.In && line.UNIT_COST < 0)
                    throw new ValidationException($"รายการที่ {no}: ต้นทุนต่อหน่วยต้องไม่ติดลบ");
            }

            var ids = lines.Select(x => x.PRODUCT_ID).Distinct().ToList();
            var products = (await unitOfWork.Product.GetManyAsync(
                    x => ids.Contains(x.PRODUCT_ID) && !x.IS_DELETE, q => q.Include(p => p.UOM)))
                .ToDictionary(x => x.PRODUCT_ID);

            for (var i = 0; i < lines.Count; i++)
            {
                if (!products.TryGetValue(lines[i].PRODUCT_ID, out var product))
                    throw new ValidationException($"รายการที่ {i + 1}: ไม่พบสินค้าที่เลือก");
                if (!product.IS_STOCK_ITEM)
                    throw new ValidationException($"รายการที่ {i + 1}: สินค้า {product.PRODUCT_NAME} ไม่ได้ตั้งให้ติดตามสต็อก");
            }

            entity.STOCK_ADJUSTMENT_DATE = data.STOCK_ADJUSTMENT_DATE.Date;
            entity.REMARK = PurchaseCommon.Clean(data.REMARK);

            var now = DateTime.Now;
            var active = entity.LINES.Where(l => !l.IS_DELETE).ToList();
            var keepIds = lines.Where(l => l.LINE_ID > 0).Select(l => l.LINE_ID).ToHashSet();
            foreach (var removed in active.Where(l => !keepIds.Contains(l.STOCK_ADJUSTMENT_LINE_ID)))
            {
                removed.IS_DELETE = true;
                removed.IS_ACTIVE = false;
                removed.LAST_UPDATE_ID = userId;
                removed.LAST_UPDATE_DATE = now;
            }

            var lineNo = 1;
            foreach (var data_ in lines)
            {
                STOCK_ADJUSTMENT_LINE line;
                if (data_.LINE_ID > 0)
                {
                    line = active.FirstOrDefault(l => l.STOCK_ADJUSTMENT_LINE_ID == data_.LINE_ID)
                           ?? throw new ValidationException($"รายการที่ {lineNo}: ไม่พบรายการเดิม กรุณาโหลดเอกสารใหม่");
                }
                else
                {
                    line = new STOCK_ADJUSTMENT_LINE
                    {
                        ADJUST_TYPE = data_.ADJUST_TYPE,
                        IS_ACTIVE = true,
                        IS_DELETE = false,
                        CREATED_BY_ID = userId,
                        CREATED_DATE = now,
                        ROW_UN = Guid.NewGuid()
                    };
                    entity.LINES.Add(line);
                }

                var product = products[data_.PRODUCT_ID];
                var isIn = data_.ADJUST_TYPE == StockAdjustTypes.In;
                line.LINE_NO = lineNo++;
                line.ADJUST_TYPE = data_.ADJUST_TYPE;
                line.PRODUCT_ID = product.PRODUCT_ID;
                line.PRODUCT_CODE = product.PRODUCT_CODE;
                line.PRODUCT_NAME = product.PRODUCT_NAME;
                line.UOM_ID = product.UOM_ID;
                line.UOM_NAME = product.UOM?.UOM_NAME;
                line.QTY = data_.QTY;
                line.UNIT_COST = isIn ? data_.UNIT_COST : 0m;
                line.AMOUNT = isIn ? Math.Round(data_.QTY * data_.UNIT_COST, 2, MidpointRounding.AwayFromZero) : 0m;
                line.REMARK = PurchaseCommon.Clean(data_.REMARK);
                line.LAST_UPDATE_ID = userId;
                line.LAST_UPDATE_DATE = now;
            }

            entity.LAST_UPDATE_ID = userId;
            entity.LAST_UPDATE_DATE = now;
        }

        public static StockPosting BuildStockPosting(STOCK_ADJUSTMENT entity, int userId) => new()
        {
            DocumentType = DocumentTypes.StockAdjustment,
            DocumentId = entity.STOCK_ADJUSTMENT_ID,
            DocumentNo = entity.STOCK_ADJUSTMENT_NO,
            CompanyId = entity.COMPANY_ID,
            BranchId = entity.BRANCH_ID,
            DocumentDate = entity.STOCK_ADJUSTMENT_DATE,
            UserId = userId,
            Lines = entity.LINES
                .Where(l => !l.IS_DELETE)
                .OrderBy(l => l.LINE_NO)
                .Select(l => new StockPostingLine
                {
                    DocumentLineId = l.STOCK_ADJUSTMENT_LINE_ID,
                    ProductId = l.PRODUCT_ID,
                    QtyIn = l.ADJUST_TYPE == StockAdjustTypes.In ? l.QTY : 0m,
                    QtyOut = l.ADJUST_TYPE == StockAdjustTypes.Out ? l.QTY : 0m,
                    CostAmount = l.ADJUST_TYPE == StockAdjustTypes.In ? l.AMOUNT : 0m,
                    Remark = l.REMARK ?? entity.REMARK
                })
                .ToList()
        };
    }
}
