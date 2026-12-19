using MediatR;
using PP_ERP.Application.Common;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.Organization.Purchase;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.Domain.Entities;
using PP_ERP.DTO.Inventory;

namespace PP_ERP.Application.Organization.StockAdjustment
{
    public class CommandApproveStockAdjustmentHandler : IRequestHandler<CommandApproveStockAdjustment, RESULT_STOCK_ADJUSTMENT_DTO?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;
        private readonly IInventoryService _inventory;

        public CommandApproveStockAdjustmentHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser, IInventoryService inventory)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
            _inventory = inventory;
        }

        public async Task<RESULT_STOCK_ADJUSTMENT_DTO?> Handle(CommandApproveStockAdjustment request, CancellationToken cancellationToken)
        {
            var (companyId, branchId) = PurchaseCommon.RequireWorkContext(_currentUser);
            var userId = _currentUser.USER_ID;

            return await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                var entity = await StockAdjustmentHelper.LoadAsync(_unitOfWork, request.STOCK_ADJUSTMENT_ID, companyId, branchId);
                if (entity == null) return null;

                PurchaseCommon.EnsureStatus(entity, "อนุมัติใบปรับปรุงสต็อก", DocumentStatus.Draft);
                await PurchaseCommon.SetStatusAsync(_unitOfWork, entity, DocumentStatus.Approved, userId);
                await _unitOfWork.SaveChangesAsync();

                // ลงสต็อก: รับเข้า = ชั้นต้นทุนใหม่, ตัดออก = ตัดต้นทุน FIFO (ของไม่พอ = 409 และไม่อนุมัติ)
                await _inventory.PostAsync(StockAdjustmentHelper.BuildStockPosting(entity, userId), cancellationToken);

                return await StockAdjustmentHelper.GetResultAsync(_unitOfWork, entity.STOCK_ADJUSTMENT_ID, companyId, branchId);
            });
        }
    }
}
