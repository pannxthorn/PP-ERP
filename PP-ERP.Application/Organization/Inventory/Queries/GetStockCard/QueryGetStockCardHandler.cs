using MediatR;
using Microsoft.EntityFrameworkCore;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.Organization.Purchase;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.DTO.Inventory;

namespace PP_ERP.Application.Organization.Inventory
{
    public class QueryGetStockCardHandler : IRequestHandler<QueryGetStockCard, RESULT_STOCK_CARD_DTO?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public QueryGetStockCardHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<RESULT_STOCK_CARD_DTO?> Handle(QueryGetStockCard request, CancellationToken cancellationToken)
        {
            var (companyId, branchId) = PurchaseCommon.RequireWorkContext(_currentUser);
            var productId = request.PRODUCT_ID;

            var product = (await _unitOfWork.Product.GetManyAsync(
                    x => x.PRODUCT_ID == productId && !x.IS_DELETE,
                    x => new { x.PRODUCT_ID, x.PRODUCT_CODE, x.PRODUCT_NAME, UOM_NAME = x.UOM.UOM_NAME, x.IS_ACTIVE }))
                .FirstOrDefault();
            if (product == null) return null;

            var from = request.DATE_FROM?.Date;
            var to = request.DATE_TO?.Date;

            var sums = await InventoryQueries.BalancesAsync(_unitOfWork, companyId, branchId, productId, cancellationToken);
            var card = new RESULT_STOCK_CARD_DTO
            {
                BALANCE = InventoryQueries.ToBalance(product.PRODUCT_ID, product.PRODUCT_CODE, product.PRODUCT_NAME, product.UOM_NAME,
                                                     product.IS_ACTIVE, sums.GetValueOrDefault(productId)),
                DATE_FROM = from,
                DATE_TO = to
            };

            if (from != null)
            {
                var opening = (await InventoryQueries.BalancesAsync(_unitOfWork, companyId, branchId, productId, cancellationToken, from))
                    .GetValueOrDefault(productId);
                card.OPENING_QTY = opening?.Qty ?? 0m;
                card.OPENING_AMOUNT = opening?.Amount ?? 0m;
            }

            var transactions = _unitOfWork.StockTransaction.GetQueryable(
                x => x.COMPANY_ID == companyId && x.BRANCH_ID == branchId && x.PRODUCT_ID == productId && !x.IS_DELETE);

            // ชั้นต้นทุนที่ยังเหลือ (เรียงตามลำดับที่จะถูกตัดออก)
            var allocations = _unitOfWork.StockCostAllocation.GetQueryable();
            card.LAYERS = await transactions
                .Where(x => x.QTY_IN > 0 && x.QTY_REMAINING > 0)
                .OrderBy(x => x.TRANSACTION_DATE).ThenBy(x => x.STOCK_TRANSACTION_ID)
                .Select(x => new RESULT_STOCK_LAYER_DTO
                {
                    STOCK_TRANSACTION_ID = x.STOCK_TRANSACTION_ID,
                    TRANSACTION_DATE = x.TRANSACTION_DATE,
                    DOCUMENT_TYPE = x.DOCUMENT_TYPE,
                    DOCUMENT_ID = x.DOCUMENT_ID,
                    DOCUMENT_NO = x.DOCUMENT_NO,
                    QTY_IN = x.QTY_IN,
                    QTY_REMAINING = x.QTY_REMAINING,
                    UNIT_COST = x.UNIT_COST,
                    REMAINING_AMOUNT = x.COST_AMOUNT
                                       - (allocations.Where(a => a.IN_TRANSACTION_ID == x.STOCK_TRANSACTION_ID).Sum(a => (decimal?)a.COST_AMOUNT) ?? 0m)
                })
                .ToListAsync(cancellationToken);

            var movements = await transactions
                .Where(x => (from == null || x.TRANSACTION_DATE >= from) && (to == null || x.TRANSACTION_DATE <= to))
                .OrderBy(x => x.TRANSACTION_DATE).ThenBy(x => x.QTY_IN > 0 ? 0 : 1).ThenBy(x => x.STOCK_TRANSACTION_ID)
                .Select(x => new RESULT_STOCK_MOVEMENT_DTO
                {
                    STOCK_TRANSACTION_ID = x.STOCK_TRANSACTION_ID,
                    TRANSACTION_DATE = x.TRANSACTION_DATE,
                    DOCUMENT_TYPE = x.DOCUMENT_TYPE,
                    DOCUMENT_ID = x.DOCUMENT_ID,
                    DOCUMENT_NO = x.DOCUMENT_NO,
                    QTY_IN = x.QTY_IN,
                    QTY_OUT = x.QTY_OUT,
                    UNIT_COST = x.UNIT_COST,
                    COST_AMOUNT = x.COST_AMOUNT,
                    REMARK = x.REMARK
                })
                .ToListAsync(cancellationToken);

            var outIds = movements.Where(m => m.QTY_OUT > 0).Select(m => m.STOCK_TRANSACTION_ID).ToList();
            var outAllocations = outIds.Count == 0
                ? new List<(int OutId, RESULT_STOCK_ALLOCATION_DTO Row)>()
                : (await allocations
                    .Where(a => outIds.Contains(a.OUT_TRANSACTION_ID))
                    .OrderBy(a => a.IN_TRANSACTION.TRANSACTION_DATE).ThenBy(a => a.IN_TRANSACTION_ID)
                    .Select(a => new
                    {
                        a.OUT_TRANSACTION_ID,
                        Row = new RESULT_STOCK_ALLOCATION_DTO
                        {
                            IN_TRANSACTION_ID = a.IN_TRANSACTION_ID,
                            IN_DATE = a.IN_TRANSACTION.TRANSACTION_DATE,
                            IN_DOCUMENT_NO = a.IN_TRANSACTION.DOCUMENT_NO,
                            QTY = a.QTY,
                            UNIT_COST = a.UNIT_COST,
                            COST_AMOUNT = a.COST_AMOUNT
                        }
                    })
                    .ToListAsync(cancellationToken))
                    .Select(x => (OutId: x.OUT_TRANSACTION_ID, x.Row))
                    .ToList();
            var allocationsByOut = outAllocations.GroupBy(x => x.OutId).ToDictionary(g => g.Key, g => g.Select(x => x.Row).ToList());

            var balanceQty = card.OPENING_QTY;
            var balanceAmount = card.OPENING_AMOUNT;
            foreach (var m in movements)
            {
                var isIn = m.QTY_IN > 0;
                balanceQty += m.QTY_IN - m.QTY_OUT;
                balanceAmount += isIn ? m.COST_AMOUNT : -m.COST_AMOUNT;
                m.BALANCE_QTY = balanceQty;
                m.BALANCE_AMOUNT = balanceAmount;
                if (!isIn && allocationsByOut.TryGetValue(m.STOCK_TRANSACTION_ID, out var rows))
                    m.ALLOCATIONS = rows;
            }

            card.MOVEMENTS = movements;
            return card;
        }
    }
}
