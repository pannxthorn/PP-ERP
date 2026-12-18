using MediatR;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.Organization.Purchase;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.DTO.PurchaseOrder;

namespace PP_ERP.Application.Organization.PurchaseOrder
{
    public class QueryGetPurchaseOrderByIdHandler : IRequestHandler<QueryGetPurchaseOrderById, RESULT_PURCHASE_ORDER_DTO?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public QueryGetPurchaseOrderByIdHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public Task<RESULT_PURCHASE_ORDER_DTO?> Handle(QueryGetPurchaseOrderById request, CancellationToken cancellationToken)
        {
            var (companyId, branchId) = PurchaseCommon.RequireWorkContext(_currentUser);
            return PurchaseOrderHelper.GetResultAsync(_unitOfWork, request.PURCHASE_ORDER_ID, companyId, branchId);
        }
    }
}
