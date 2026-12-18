using MediatR;
using PP_ERP.Application.Common;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.Organization.Purchase;
using PP_ERP.Application.UnitOfWork;

namespace PP_ERP.Application.Organization.GoodsReceipt
{
    public class CommandDeleteGoodsReceiptHandler : IRequestHandler<CommandDeleteGoodsReceipt, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public CommandDeleteGoodsReceiptHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<bool> Handle(CommandDeleteGoodsReceipt request, CancellationToken cancellationToken)
        {
            var (companyId, branchId) = PurchaseCommon.RequireWorkContext(_currentUser);
            var userId = _currentUser.USER_ID;

            return await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                var entity = await GoodsReceiptHelper.LoadAsync(_unitOfWork, request.GOODS_RECEIPT_ID, companyId, branchId);
                if (entity == null) return false;

                PurchaseCommon.EnsureStatus(entity, "ลบใบรับสินค้า", DocumentStatus.Draft);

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
                await PurchaseLinkSync.SyncPurchaseOrderAsync(_unitOfWork, entity.PURCHASE_ORDER_ID, userId);
                return true;
            });
        }
    }
}
