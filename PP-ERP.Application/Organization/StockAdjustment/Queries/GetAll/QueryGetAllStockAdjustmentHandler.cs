using MediatR;
using PP_ERP.Application.Common;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.Organization.Purchase;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.Domain.Entities;
using PP_ERP.DTO.Inventory;

namespace PP_ERP.Application.Organization.StockAdjustment
{
    public class QueryGetAllStockAdjustmentHandler : IRequestHandler<QueryGetAllStockAdjustment, IEnumerable<RESULT_STOCK_ADJUSTMENT_DTO>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public QueryGetAllStockAdjustmentHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<IEnumerable<RESULT_STOCK_ADJUSTMENT_DTO>> Handle(QueryGetAllStockAdjustment request, CancellationToken cancellationToken)
        {
            var (companyId, branchId) = PurchaseCommon.RequireWorkContext(_currentUser);
            var status = string.IsNullOrWhiteSpace(request.STATUS) ? null : request.STATUS.Trim().ToUpperInvariant();

            var rows = await _unitOfWork.StockAdjustment.GetManyAsync(
                x => x.COMPANY_ID == companyId && x.BRANCH_ID == branchId && !x.IS_DELETE
                     && (status == null || x.DOCUMENT_STATUS_CODE == status),
                StockAdjustmentHelper.Projection);

            return rows.OrderByDescending(x => x.STOCK_ADJUSTMENT_DATE).ThenByDescending(x => x.STOCK_ADJUSTMENT_NO).ToList();
        }
    }
}
