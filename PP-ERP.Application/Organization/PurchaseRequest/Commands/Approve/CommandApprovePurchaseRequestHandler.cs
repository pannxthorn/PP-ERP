using MediatR;
using PP_ERP.Application.Common;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.Organization.Purchase;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.DTO.PurchaseRequest;

namespace PP_ERP.Application.Organization.PurchaseRequest
{
    public class CommandApprovePurchaseRequestHandler : IRequestHandler<CommandApprovePurchaseRequest, RESULT_PURCHASE_REQUEST_DTO?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public CommandApprovePurchaseRequestHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<RESULT_PURCHASE_REQUEST_DTO?> Handle(CommandApprovePurchaseRequest request, CancellationToken cancellationToken)
        {
            var (companyId, branchId) = PurchaseCommon.RequireWorkContext(_currentUser);
            var entity = await PurchaseRequestHelper.LoadAsync(_unitOfWork, request.PURCHASE_REQUEST_ID, companyId, branchId);
            if (entity == null) return null;

            PurchaseCommon.EnsureStatus(entity, "อนุมัติใบขอซื้อ", DocumentStatus.Draft);
            await PurchaseCommon.SetStatusAsync(_unitOfWork, entity, DocumentStatus.Approved, _currentUser.USER_ID);
            await _unitOfWork.SaveChangesAsync();

            return await PurchaseRequestHelper.GetResultAsync(_unitOfWork, entity.PURCHASE_REQUEST_ID, companyId, branchId);
        }
    }
}
