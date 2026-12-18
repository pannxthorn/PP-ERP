using MediatR;
using PP_ERP.Application.Common;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.Organization.Purchase;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.DTO.GoodsReceipt;

namespace PP_ERP.Application.Organization.GoodsReceipt
{
    public class CommandCancelGoodsReceiptHandler : IRequestHandler<CommandCancelGoodsReceipt, RESULT_GOODS_RECEIPT_DTO?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;
        private readonly IInventoryService _inventory;

        public CommandCancelGoodsReceiptHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser, IInventoryService inventory)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
            _inventory = inventory;
        }

        public async Task<RESULT_GOODS_RECEIPT_DTO?> Handle(CommandCancelGoodsReceipt request, CancellationToken cancellationToken)
        {
            var (companyId, branchId) = PurchaseCommon.RequireWorkContext(_currentUser);
            var userId = _currentUser.USER_ID;

            return await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                var entity = await GoodsReceiptHelper.LoadAsync(_unitOfWork, request.GOODS_RECEIPT_ID, companyId, branchId);
                if (entity == null) return null;

                PurchaseCommon.EnsureStatus(entity, "ยกเลิกใบรับสินค้า", DocumentStatus.Draft, DocumentStatus.Approved);
                var wasApproved = entity.DOCUMENT_STATUS_CODE == DocumentStatus.Approved;

                await PurchaseCommon.SetStatusAsync(_unitOfWork, entity, DocumentStatus.Cancelled, userId, request.REASON ?? string.Empty);
                await _unitOfWork.SaveChangesAsync();

                // ถอยสต็อก: ถ้าของถูกตัดออกไปแล้วจนสต็อกไม่พอ จะได้ 409 และไม่ยกเลิก
                if (wasApproved)
                    await _inventory.UnpostAsync(DocumentTypes.GoodsReceipt, entity.GOODS_RECEIPT_ID, userId, cancellationToken);

                await PurchaseLinkSync.SyncPurchaseOrderAsync(_unitOfWork, entity.PURCHASE_ORDER_ID, userId);

                return await GoodsReceiptHelper.GetResultAsync(_unitOfWork, entity.GOODS_RECEIPT_ID, companyId, branchId);
            });
        }
    }
}
