using MediatR;
using PP_ERP.Application.Common;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.Organization.Purchase;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.DTO.PurchaseOrder;

namespace PP_ERP.Application.Organization.PurchaseOrder
{
    public class CommandClosePurchaseOrderHandler : IRequestHandler<CommandClosePurchaseOrder, RESULT_PURCHASE_ORDER_DTO?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public CommandClosePurchaseOrderHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<RESULT_PURCHASE_ORDER_DTO?> Handle(CommandClosePurchaseOrder request, CancellationToken cancellationToken)
        {
            var (companyId, branchId) = PurchaseCommon.RequireWorkContext(_currentUser);
            var entity = await PurchaseOrderHelper.LoadAsync(_unitOfWork, request.PURCHASE_ORDER_ID, companyId, branchId);
            if (entity == null) return null;

            PurchaseCommon.EnsureStatus(entity, "ปิดใบสั่งซื้อ", DocumentStatus.Approved);
            entity.IS_CLOSED_MANUALLY = true;
            await PurchaseCommon.SetStatusAsync(_unitOfWork, entity, DocumentStatus.Closed, _currentUser.USER_ID, request.REASON ?? string.Empty);
            await _unitOfWork.SaveChangesAsync();

            return await PurchaseOrderHelper.GetResultAsync(_unitOfWork, entity.PURCHASE_ORDER_ID, companyId, branchId);
        }
    }
}
