using MediatR;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.Organization.Purchase;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.DTO.PurchaseRequest;

namespace PP_ERP.Application.Organization.PurchaseRequest
{
    public class QueryGetPurchaseRequestByIdHandler : IRequestHandler<QueryGetPurchaseRequestById, RESULT_PURCHASE_REQUEST_DTO?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public QueryGetPurchaseRequestByIdHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public Task<RESULT_PURCHASE_REQUEST_DTO?> Handle(QueryGetPurchaseRequestById request, CancellationToken cancellationToken)
        {
            var (companyId, branchId) = PurchaseCommon.RequireWorkContext(_currentUser);
            return PurchaseRequestHelper.GetResultAsync(_unitOfWork, request.PURCHASE_REQUEST_ID, companyId, branchId);
        }
    }
}
