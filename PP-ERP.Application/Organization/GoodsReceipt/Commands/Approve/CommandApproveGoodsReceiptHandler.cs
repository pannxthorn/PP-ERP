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

        public CommandApproveGoodsReceiptHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<RESULT_GOODS_RECEIPT_DTO?> Handle(CommandApproveGoodsReceipt request, CancellationToken cancellationToken)
        {
            var (companyId, branchId) = PurchaseCommon.RequireWorkContext(_currentUser);
            var entity = await GoodsReceiptHelper.LoadAsync(_unitOfWork, request.GOODS_RECEIPT_ID, companyId, branchId);
            if (entity == null) return null;

            PurchaseCommon.EnsureStatus(entity, "อนุมัติใบรับสินค้า", DocumentStatus.Draft);
            await PurchaseCommon.SetStatusAsync(_unitOfWork, entity, DocumentStatus.Approved, _currentUser.USER_ID);
            await _unitOfWork.SaveChangesAsync();

            return await GoodsReceiptHelper.GetResultAsync(_unitOfWork, entity.GOODS_RECEIPT_ID, companyId, branchId);
        }
    }
}
