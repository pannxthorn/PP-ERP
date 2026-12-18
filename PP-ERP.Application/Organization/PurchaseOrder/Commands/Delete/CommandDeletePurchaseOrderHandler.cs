using MediatR;
using PP_ERP.Application.Common;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.Organization.Purchase;
using PP_ERP.Application.UnitOfWork;

namespace PP_ERP.Application.Organization.PurchaseOrder
{
    public class CommandDeletePurchaseOrderHandler : IRequestHandler<CommandDeletePurchaseOrder, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public CommandDeletePurchaseOrderHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<bool> Handle(CommandDeletePurchaseOrder request, CancellationToken cancellationToken)
        {
            var (companyId, branchId) = PurchaseCommon.RequireWorkContext(_currentUser);
            var userId = _currentUser.USER_ID;

            return await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                var entity = await PurchaseOrderHelper.LoadAsync(_unitOfWork, request.PURCHASE_ORDER_ID, companyId, branchId);
                if (entity == null) return false;

                PurchaseCommon.EnsureStatus(entity, "ลบใบสั่งซื้อ", DocumentStatus.Draft);

                var now = DateTime.Now;
                entity.IS_DELETE = true;
                entity.IS_ACTIVE = false;
                entity.LAST_UPDATE_ID = userId;
                entity.LAST_UPDATE_DATE = now;
                foreach (var line in entity.LINES.Where(l => !l.IS_DELETE))
                {
                    line.IS_DELETE = true;
                    line.IS_ACTIVE = false;
                    line.LAST_UPDATE_ID = userId;
                    line.LAST_UPDATE_DATE = now;
                }

                await _unitOfWork.SaveChangesAsync();
                await PurchaseLinkSync.SyncPurchaseRequestAsync(_unitOfWork, entity.PURCHASE_REQUEST_ID, userId);
                return true;
            });
        }
    }
}
