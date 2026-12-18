using MediatR;
using PP_ERP.Application.Common;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.Organization.Purchase;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.Domain.Entities;
using PP_ERP.DTO.Inventory;

namespace PP_ERP.Application.Organization.StockAdjustment
{
    public class CommandCreateStockAdjustmentHandler : IRequestHandler<CommandCreateStockAdjustment, RESULT_STOCK_ADJUSTMENT_DTO>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;
        private readonly IDocumentNumberService _documentNumber;

        public CommandCreateStockAdjustmentHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser, IDocumentNumberService documentNumber)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
            _documentNumber = documentNumber;
        }

        public async Task<RESULT_STOCK_ADJUSTMENT_DTO> Handle(CommandCreateStockAdjustment request, CancellationToken cancellationToken)
        {
            var data = request.Data;
            var (companyId, branchId) = PurchaseCommon.RequireWorkContext(_currentUser);
            var userId = _currentUser.USER_ID;

            return await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                var now = DateTime.Now;
                var entity = new STOCK_ADJUSTMENT
                {
                    COMPANY_ID = companyId,
                    BRANCH_ID = branchId,
                    STOCK_ADJUSTMENT_NO = string.Empty,
                    IS_ACTIVE = true,
                    IS_DELETE = false,
                    CREATED_BY_ID = userId,
                    CREATED_DATE = now,
                    LAST_UPDATE_ID = userId,
                    LAST_UPDATE_DATE = now,
                    ROW_UN = Guid.NewGuid()
                };

                await StockAdjustmentHelper.ValidateAndApplyAsync(_unitOfWork, entity, data, userId);

                entity.STOCK_ADJUSTMENT_NO = await PurchaseCommon.ResolveDocumentNoAsync(_documentNumber, DocumentTypes.StockAdjustment, companyId, branchId,
                    data.STOCK_ADJUSTMENT_DATE, userId, data.STOCK_ADJUSTMENT_NO, StockAdjustmentHelper.DocumentName,
                    code => _unitOfWork.StockAdjustment.AnyAsync(x => x.COMPANY_ID == companyId && x.BRANCH_ID == branchId && x.STOCK_ADJUSTMENT_NO == code));

                await PurchaseCommon.SetStatusAsync(_unitOfWork, entity, DocumentStatus.Draft, userId);
                await _unitOfWork.StockAdjustment.AddAsync(entity);
                await _unitOfWork.SaveChangesAsync();

                return (await StockAdjustmentHelper.GetResultAsync(_unitOfWork, entity.STOCK_ADJUSTMENT_ID, companyId, branchId))!;
            });
        }
    }
}
