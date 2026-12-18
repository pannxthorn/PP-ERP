using MediatR;
using PP_ERP.Application.Common;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.Organization.Purchase;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.DTO.GoodsReceipt;

namespace PP_ERP.Application.Organization.GoodsReceipt
{
    public class CommandUpdateGoodsReceiptHandler : IRequestHandler<CommandUpdateGoodsReceipt, RESULT_GOODS_RECEIPT_DTO?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public CommandUpdateGoodsReceiptHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<RESULT_GOODS_RECEIPT_DTO?> Handle(CommandUpdateGoodsReceipt request, CancellationToken cancellationToken)
        {
            var (companyId, branchId) = PurchaseCommon.RequireWorkContext(_currentUser);
            var userId = _currentUser.USER_ID;

            return await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                var entity = await GoodsReceiptHelper.LoadAsync(_unitOfWork, request.GOODS_RECEIPT_ID, companyId, branchId);
                if (entity == null) return null;

                PurchaseCommon.EnsureStatus(entity, "แก้ไขใบรับสินค้า", DocumentStatus.Draft);

                var previousOrderId = entity.PURCHASE_ORDER_ID;
                await GoodsReceiptHelper.ValidateAndApplyAsync(_unitOfWork, entity, request.Data, companyId, branchId, userId);
                await _unitOfWork.SaveChangesAsync();

                await PurchaseLinkSync.SyncPurchaseOrderAsync(_unitOfWork, entity.PURCHASE_ORDER_ID, userId);
                if (previousOrderId != entity.PURCHASE_ORDER_ID)
                    await PurchaseLinkSync.SyncPurchaseOrderAsync(_unitOfWork, previousOrderId, userId);

                return await GoodsReceiptHelper.GetResultAsync(_unitOfWork, entity.GOODS_RECEIPT_ID, companyId, branchId);
            });
        }
    }
}
