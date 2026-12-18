using MediatR;
using PP_ERP.Application.Common;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.Organization.Purchase;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.DTO.PurchaseOrder;

namespace PP_ERP.Application.Organization.PurchaseOrder
{
    public class QueryGetPendingPurchaseOrderHandler : IRequestHandler<QueryGetPendingPurchaseOrder, IEnumerable<RESULT_PURCHASE_ORDER_DTO>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public QueryGetPendingPurchaseOrderHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<IEnumerable<RESULT_PURCHASE_ORDER_DTO>> Handle(QueryGetPendingPurchaseOrder request, CancellationToken cancellationToken)
        {
            var (companyId, branchId) = PurchaseCommon.RequireWorkContext(_currentUser);
            var vendorId = request.VENDOR_ID;

            var rows = await _unitOfWork.PurchaseOrder.GetManyAsync(
                x => x.COMPANY_ID == companyId && x.BRANCH_ID == branchId && !x.IS_DELETE
                     && x.DOCUMENT_STATUS_CODE == DocumentStatus.Approved
                     && (vendorId == null || x.VENDOR_ID == vendorId)
                     && x.LINES.Any(l => !l.IS_DELETE && l.RECEIVED_QTY < l.QTY),
                PurchaseOrderHelper.Projection);

            return rows.OrderBy(x => x.PURCHASE_ORDER_DATE).ThenBy(x => x.PURCHASE_ORDER_NO).ToList();
        }
    }
}
