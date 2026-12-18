using MediatR;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.Organization.Purchase;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.DTO.GoodsReceipt;

namespace PP_ERP.Application.Organization.GoodsReceipt
{
    public class QueryGetGoodsReceiptByIdHandler : IRequestHandler<QueryGetGoodsReceiptById, RESULT_GOODS_RECEIPT_DTO?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public QueryGetGoodsReceiptByIdHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public Task<RESULT_GOODS_RECEIPT_DTO?> Handle(QueryGetGoodsReceiptById request, CancellationToken cancellationToken)
        {
            var (companyId, branchId) = PurchaseCommon.RequireWorkContext(_currentUser);
            return GoodsReceiptHelper.GetResultAsync(_unitOfWork, request.GOODS_RECEIPT_ID, companyId, branchId);
        }
    }
}
