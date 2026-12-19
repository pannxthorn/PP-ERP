using MediatR;
using PP_ERP.Application.Common;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.Organization.Purchase;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.Domain.Entities;
using PP_ERP.DTO.Inventory;

namespace PP_ERP.Application.Organization.StockAdjustment
{
    public class CommandCancelStockAdjustmentHandler : IRequestHandler<CommandCancelStockAdjustment, RESULT_STOCK_ADJUSTMENT_DTO?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;
        private readonly IInventoryService _inventory;

        public CommandCancelStockAdjustmentHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser, IInventoryService inventory)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
            _inventory = inventory;
        }

        public async Task<RESULT_STOCK_ADJUSTMENT_DTO?> Handle(CommandCancelStockAdjustment request, CancellationToken cancellationToken)
        {
            var (companyId, branchId) = PurchaseCommon.RequireWorkContext(_currentUser);
            var userId = _currentUser.USER_ID;

            return await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                var entity = await StockAdjustmentHelper.LoadAsync(_unitOfWork, request.STOCK_ADJUSTMENT_ID, companyId, branchId);
                if (entity == null) return null;

                PurchaseCommon.EnsureStatus(entity, "ยกเลิกใบปรับปรุงสต็อก", DocumentStatus.Draft, DocumentStatus.Approved);
                var wasApproved = entity.DOCUMENT_STATUS_CODE == DocumentStatus.Approved;

                await PurchaseCommon.SetStatusAsync(_unitOfWork, entity, DocumentStatus.Cancelled, userId, request.REASON ?? string.Empty);
                await _unitOfWork.SaveChangesAsync();

                if (wasApproved)
                    await _inventory.UnpostAsync(DocumentTypes.StockAdjustment, entity.STOCK_ADJUSTMENT_ID, userId, cancellationToken);

                return await StockAdjustmentHelper.GetResultAsync(_unitOfWork, entity.STOCK_ADJUSTMENT_ID, companyId, branchId);
            });
        }
    }
}
