using MediatR;
using PP_ERP.Application.Common;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.Organization.Purchase;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.Domain.Entities;
using PP_ERP.DTO.Inventory;

namespace PP_ERP.Application.Organization.StockAdjustment
{
    public class QueryGetStockAdjustmentByIdHandler : IRequestHandler<QueryGetStockAdjustmentById, RESULT_STOCK_ADJUSTMENT_DTO?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public QueryGetStockAdjustmentByIdHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<RESULT_STOCK_ADJUSTMENT_DTO?> Handle(QueryGetStockAdjustmentById request, CancellationToken cancellationToken)
        {
            var (companyId, branchId) = PurchaseCommon.RequireWorkContext(_currentUser);
            return await StockAdjustmentHelper.GetResultAsync(_unitOfWork, request.STOCK_ADJUSTMENT_ID, companyId, branchId);
        }
    }
}
