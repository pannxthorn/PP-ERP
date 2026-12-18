using MediatR;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.Organization.Purchase;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.DTO.PurchaseOrder;

namespace PP_ERP.Application.Organization.PurchaseOrder
{
    public class QueryGetAllPurchaseOrderHandler : IRequestHandler<QueryGetAllPurchaseOrder, IEnumerable<RESULT_PURCHASE_ORDER_DTO>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public QueryGetAllPurchaseOrderHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<IEnumerable<RESULT_PURCHASE_ORDER_DTO>> Handle(QueryGetAllPurchaseOrder request, CancellationToken cancellationToken)
        {
            var (companyId, branchId) = PurchaseCommon.RequireWorkContext(_currentUser);
            var status = string.IsNullOrWhiteSpace(request.STATUS) ? null : request.STATUS.Trim().ToUpperInvariant();

            var rows = await _unitOfWork.PurchaseOrder.GetManyAsync(
                x => x.COMPANY_ID == companyId && x.BRANCH_ID == branchId && !x.IS_DELETE
                     && (status == null || x.DOCUMENT_STATUS_CODE == status),
                PurchaseOrderHelper.Projection);

            return rows.OrderByDescending(x => x.PURCHASE_ORDER_DATE).ThenByDescending(x => x.PURCHASE_ORDER_NO).ToList();
        }
    }
}
