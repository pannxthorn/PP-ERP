using MediatR;
using PP_ERP.Application.Common;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.Organization.Purchase;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.DTO.PurchaseRequest;

namespace PP_ERP.Application.Organization.PurchaseRequest
{
    public class QueryGetPendingPurchaseRequestHandler : IRequestHandler<QueryGetPendingPurchaseRequest, IEnumerable<RESULT_PURCHASE_REQUEST_DTO>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public QueryGetPendingPurchaseRequestHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<IEnumerable<RESULT_PURCHASE_REQUEST_DTO>> Handle(QueryGetPendingPurchaseRequest request, CancellationToken cancellationToken)
        {
            var (companyId, branchId) = PurchaseCommon.RequireWorkContext(_currentUser);

            var rows = await _unitOfWork.PurchaseRequest.GetManyAsync(
                x => x.COMPANY_ID == companyId && x.BRANCH_ID == branchId && !x.IS_DELETE
                     && x.DOCUMENT_STATUS_CODE == DocumentStatus.Approved
                     && x.LINES.Any(l => !l.IS_DELETE && l.ORDERED_QTY < l.QTY),
                PurchaseRequestHelper.Projection);

            return rows.OrderBy(x => x.PURCHASE_REQUEST_DATE).ThenBy(x => x.PURCHASE_REQUEST_NO).ToList();
        }
    }
}
