using Microsoft.EntityFrameworkCore;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.DTO.Inventory;

namespace PP_ERP.Application.Organization.Inventory
{
    /// <summary>query ที่ใช้ร่วมกันของสต็อก: ยอดคงเหลือ = รับเข้า - ตัดออก, มูลค่า = ต้นทุนรับเข้า - ต้นทุน FIFO ที่ตัดออก</summary>
    internal static class InventoryQueries
    {
        internal sealed record BalanceSum(decimal Qty, decimal Amount, DateTime? LastDate);

        public static async Task<Dictionary<int, BalanceSum>> BalancesAsync(IUnitOfWork unitOfWork, int companyId, int branchId,
                                                                            int? productId, CancellationToken cancellationToken,
                                                                            DateTime? beforeDate = null)
        {
            var rows = await unitOfWork.StockTransaction
                .GetQueryable(x => x.COMPANY_ID == companyId && x.BRANCH_ID == branchId && !x.IS_DELETE
                                   && (productId == null || x.PRODUCT_ID == productId)
                                   && (beforeDate == null || x.TRANSACTION_DATE < beforeDate))
                .GroupBy(x => x.PRODUCT_ID)
                .Select(g => new
                {
                    ProductId = g.Key,
                    Qty = g.Sum(x => x.QTY_IN - x.QTY_OUT),
                    Amount = g.Sum(x => x.QTY_IN > 0 ? x.COST_AMOUNT : -x.COST_AMOUNT),
                    LastDate = g.Max(x => x.TRANSACTION_DATE)
                })
                .ToListAsync(cancellationToken);

            return rows.ToDictionary(x => x.ProductId, x => new BalanceSum(x.Qty, x.Amount, x.LastDate));
        }

        public static RESULT_STOCK_BALANCE_DTO ToBalance(int productId, string? code, string? name, string? uomName, bool isActive, BalanceSum? sum)
        {
            var qty = sum?.Qty ?? 0m;
            var amount = sum?.Amount ?? 0m;
            return new RESULT_STOCK_BALANCE_DTO
            {
                PRODUCT_ID = productId,
                PRODUCT_CODE = code,
                PRODUCT_NAME = name,
                UOM_NAME = uomName,
                IS_ACTIVE = isActive,
                QTY_ON_HAND = qty,
                COST_AMOUNT = amount,
                AVG_UNIT_COST = qty == 0 ? 0m : Math.Round(amount / qty, 4, MidpointRounding.AwayFromZero),
                LAST_TRANSACTION_DATE = sum?.LastDate
            };
        }
    }
}
