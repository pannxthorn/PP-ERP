using MediatR;
using PP_ERP.Application.Common;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.Organization.Purchase;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.DTO.PurchaseOrder;

namespace PP_ERP.Application.Organization.PurchaseOrder
{
    public class CommandCancelPurchaseOrderHandler : IRequestHandler<CommandCancelPurchaseOrder, RESULT_PURCHASE_ORDER_DTO?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public CommandCancelPurchaseOrderHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<RESULT_PURCHASE_ORDER_DTO?> Handle(CommandCancelPurchaseOrder request, CancellationToken cancellationToken)
        {
            var (companyId, branchId) = PurchaseCommon.RequireWorkContext(_currentUser);
            var userId = _currentUser.USER_ID;

            return await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                var entity = await PurchaseOrderHelper.LoadAsync(_unitOfWork, request.PURCHASE_ORDER_ID, companyId, branchId);
                if (entity == null) return null;

                PurchaseCommon.EnsureStatus(entity, "ยกเลิกใบสั่งซื้อ", DocumentStatus.Draft, DocumentStatus.Approved);
                await PurchaseOrderHelper.EnsureNotReferencedAsync(_unitOfWork, entity.PURCHASE_ORDER_ID, "ยกเลิกใบสั่งซื้อ");

                await PurchaseCommon.SetStatusAsync(_unitOfWork, entity, DocumentStatus.Cancelled, userId, request.REASON ?? string.Empty);
                await _unitOfWork.SaveChangesAsync();

                await PurchaseLinkSync.SyncPurchaseRequestAsync(_unitOfWork, entity.PURCHASE_REQUEST_ID, userId);

                return await PurchaseOrderHelper.GetResultAsync(_unitOfWork, entity.PURCHASE_ORDER_ID, companyId, branchId);
            });
        }
    }
}
