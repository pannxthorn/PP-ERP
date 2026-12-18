using MediatR;
using PP_ERP.Application.Common;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.Organization.Purchase;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.DTO.PurchaseOrder;

namespace PP_ERP.Application.Organization.PurchaseOrder
{
    public class CommandUpdatePurchaseOrderHandler : IRequestHandler<CommandUpdatePurchaseOrder, RESULT_PURCHASE_ORDER_DTO?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public CommandUpdatePurchaseOrderHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<RESULT_PURCHASE_ORDER_DTO?> Handle(CommandUpdatePurchaseOrder request, CancellationToken cancellationToken)
        {
            var (companyId, branchId) = PurchaseCommon.RequireWorkContext(_currentUser);
            var userId = _currentUser.USER_ID;

            return await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                var entity = await PurchaseOrderHelper.LoadAsync(_unitOfWork, request.PURCHASE_ORDER_ID, companyId, branchId);
                if (entity == null) return null;

                PurchaseCommon.EnsureStatus(entity, "แก้ไขใบสั่งซื้อ", DocumentStatus.Draft);

                var previousRequestId = entity.PURCHASE_REQUEST_ID;
                await PurchaseOrderHelper.ValidateAndApplyAsync(_unitOfWork, entity, request.Data, companyId, branchId, userId);
                await _unitOfWork.SaveChangesAsync();

                await PurchaseLinkSync.SyncPurchaseRequestAsync(_unitOfWork, entity.PURCHASE_REQUEST_ID, userId);
                if (previousRequestId != entity.PURCHASE_REQUEST_ID)
                    await PurchaseLinkSync.SyncPurchaseRequestAsync(_unitOfWork, previousRequestId, userId);

                return await PurchaseOrderHelper.GetResultAsync(_unitOfWork, entity.PURCHASE_ORDER_ID, companyId, branchId);
            });
        }
    }
}
