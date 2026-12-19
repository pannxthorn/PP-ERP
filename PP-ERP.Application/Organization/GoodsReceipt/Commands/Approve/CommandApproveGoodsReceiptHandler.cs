using MediatR;
using PP_ERP.Application.Common;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.Organization.Purchase;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.DTO.GoodsReceipt;

namespace PP_ERP.Application.Organization.GoodsReceipt
{
    public class CommandApproveGoodsReceiptHandler : IRequestHandler<CommandApproveGoodsReceipt, RESULT_GOODS_RECEIPT_DTO?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;
        private readonly IInventoryService _inventory;

        public CommandApproveGoodsReceiptHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser, IInventoryService inventory)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
            _inventory = inventory;
        }

        public async Task<RESULT_GOODS_RECEIPT_DTO?> Handle(CommandApproveGoodsReceipt request, CancellationToken cancellationToken)
        {
            var (companyId, branchId) = PurchaseCommon.RequireWorkContext(_currentUser);
            var userId = _currentUser.USER_ID;

            return await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                var entity = await GoodsReceiptHelper.LoadAsync(_unitOfWork, request.GOODS_RECEIPT_ID, companyId, branchId);
                if (entity == null) return null;

                PurchaseCommon.EnsureStatus(entity, "อนุมัติใบรับสินค้า", DocumentStatus.Draft);
                await PurchaseCommon.SetStatusAsync(_unitOfWork, entity, DocumentStatus.Approved, userId);
                await _unitOfWork.SaveChangesAsync();

                // อนุมัติ = รับของเข้าสต็อกพร้อมชั้นต้นทุน FIFO
                await _inventory.PostAsync(GoodsReceiptHelper.BuildStockPosting(entity, userId), cancellationToken);

                return await GoodsReceiptHelper.GetResultAsync(_unitOfWork, entity.GOODS_RECEIPT_ID, companyId, branchId);
            });
        }
    }
}
