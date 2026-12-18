using MediatR;
using Microsoft.EntityFrameworkCore;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.Organization.Purchase;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.DTO.Inventory;

namespace PP_ERP.Application.Organization.Inventory
{
    public class QueryGetStockBalanceHandler : IRequestHandler<QueryGetStockBalance, IEnumerable<RESULT_STOCK_BALANCE_DTO>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public QueryGetStockBalanceHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<IEnumerable<RESULT_STOCK_BALANCE_DTO>> Handle(QueryGetStockBalance request, CancellationToken cancellationToken)
        {
            var (companyId, branchId) = PurchaseCommon.RequireWorkContext(_currentUser);

            var sums = await InventoryQueries.BalancesAsync(_unitOfWork, companyId, branchId, null, cancellationToken);
            var movedIds = sums.Keys.ToList();

            var products = await _unitOfWork.Product.GetManyAsync(
                x => !x.IS_DELETE && ((x.IS_STOCK_ITEM && x.IS_ACTIVE) || movedIds.Contains(x.PRODUCT_ID)),
                x => new { x.PRODUCT_ID, x.PRODUCT_CODE, x.PRODUCT_NAME, UOM_NAME = x.UOM.UOM_NAME, x.IS_ACTIVE });

            var rows = products.Select(p =>
                {
                    var sum = sums.GetValueOrDefault(p.PRODUCT_ID);
                    return InventoryQueries.ToBalance(p.PRODUCT_ID, p.PRODUCT_CODE, p.PRODUCT_NAME, p.UOM_NAME, p.IS_ACTIVE, sum);
                })
                .Where(x => !request.ONLY_IN_STOCK || x.QTY_ON_HAND != 0)
                .OrderBy(x => x.PRODUCT_CODE)
                .ToList();

            return rows;
        }
    }
}
