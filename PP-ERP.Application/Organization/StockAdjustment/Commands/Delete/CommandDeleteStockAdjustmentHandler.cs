using MediatR;
using PP_ERP.Application.Common;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.Organization.Purchase;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.Domain.Entities;
using PP_ERP.DTO.Inventory;

namespace PP_ERP.Application.Organization.StockAdjustment
{
    public class CommandDeleteStockAdjustmentHandler : IRequestHandler<CommandDeleteStockAdjustment, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public CommandDeleteStockAdjustmentHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<bool> Handle(CommandDeleteStockAdjustment request, CancellationToken cancellationToken)
        {
            var (companyId, branchId) = PurchaseCommon.RequireWorkContext(_currentUser);
            var userId = _currentUser.USER_ID;

            return await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                var entity = await StockAdjustmentHelper.LoadAsync(_unitOfWork, request.STOCK_ADJUSTMENT_ID, companyId, branchId);
                if (entity == null) return false;

                PurchaseCommon.EnsureStatus(entity, "ลบใบปรับปรุงสต็อก", DocumentStatus.Draft);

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
                return true;
            });
        }
    }
}
