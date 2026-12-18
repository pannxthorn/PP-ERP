using MediatR;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.Organization.Purchase;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.DTO.PurchaseRequest;

namespace PP_ERP.Application.Organization.PurchaseRequest
{
    public class QueryGetAllPurchaseRequestHandler : IRequestHandler<QueryGetAllPurchaseRequest, IEnumerable<RESULT_PURCHASE_REQUEST_DTO>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public QueryGetAllPurchaseRequestHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<IEnumerable<RESULT_PURCHASE_REQUEST_DTO>> Handle(QueryGetAllPurchaseRequest request, CancellationToken cancellationToken)
        {
            var (companyId, branchId) = PurchaseCommon.RequireWorkContext(_currentUser);
            var status = string.IsNullOrWhiteSpace(request.STATUS) ? null : request.STATUS.Trim().ToUpperInvariant();

            var rows = await _unitOfWork.PurchaseRequest.GetManyAsync(
                x => x.COMPANY_ID == companyId && x.BRANCH_ID == branchId && !x.IS_DELETE
                     && (status == null || x.DOCUMENT_STATUS_CODE == status),
                PurchaseRequestHelper.Projection);

            return rows.OrderByDescending(x => x.PURCHASE_REQUEST_DATE).ThenByDescending(x => x.PURCHASE_REQUEST_NO).ToList();
        }
    }
}
