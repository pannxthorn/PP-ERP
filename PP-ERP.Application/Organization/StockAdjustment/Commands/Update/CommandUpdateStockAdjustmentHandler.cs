using MediatR;
using PP_ERP.Application.Common;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.Organization.Purchase;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.Domain.Entities;
using PP_ERP.DTO.Inventory;

namespace PP_ERP.Application.Organization.StockAdjustment
{
    public class CommandUpdateStockAdjustmentHandler : IRequestHandler<CommandUpdateStockAdjustment, RESULT_STOCK_ADJUSTMENT_DTO?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public CommandUpdateStockAdjustmentHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<RESULT_STOCK_ADJUSTMENT_DTO?> Handle(CommandUpdateStockAdjustment request, CancellationToken cancellationToken)
        {
            var (companyId, branchId) = PurchaseCommon.RequireWorkContext(_currentUser);
            var userId = _currentUser.USER_ID;

            return await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                var entity = await StockAdjustmentHelper.LoadAsync(_unitOfWork, request.STOCK_ADJUSTMENT_ID, companyId, branchId);
                if (entity == null) return null;

                PurchaseCommon.EnsureStatus(entity, "แก้ไขใบปรับปรุงสต็อก", DocumentStatus.Draft);
                await StockAdjustmentHelper.ValidateAndApplyAsync(_unitOfWork, entity, request.Data, userId);
                await _unitOfWork.SaveChangesAsync();

                return await StockAdjustmentHelper.GetResultAsync(_unitOfWork, entity.STOCK_ADJUSTMENT_ID, companyId, branchId);
            });
        }
    }
}
