using MediatR;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.Organization.Purchase;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.DTO.GoodsReceipt;

namespace PP_ERP.Application.Organization.GoodsReceipt
{
    public class QueryGetAllGoodsReceiptHandler : IRequestHandler<QueryGetAllGoodsReceipt, IEnumerable<RESULT_GOODS_RECEIPT_DTO>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public QueryGetAllGoodsReceiptHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<IEnumerable<RESULT_GOODS_RECEIPT_DTO>> Handle(QueryGetAllGoodsReceipt request, CancellationToken cancellationToken)
        {
            var (companyId, branchId) = PurchaseCommon.RequireWorkContext(_currentUser);
            var status = string.IsNullOrWhiteSpace(request.STATUS) ? null : request.STATUS.Trim().ToUpperInvariant();

            var rows = await _unitOfWork.GoodsReceipt.GetManyAsync(
                x => x.COMPANY_ID == companyId && x.BRANCH_ID == branchId && !x.IS_DELETE
                     && (status == null || x.DOCUMENT_STATUS_CODE == status),
                GoodsReceiptHelper.Projection);

            return rows.OrderByDescending(x => x.GOODS_RECEIPT_DATE).ThenByDescending(x => x.GOODS_RECEIPT_NO).ToList();
        }
    }
}
