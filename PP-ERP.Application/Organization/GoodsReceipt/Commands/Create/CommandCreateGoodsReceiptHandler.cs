using MediatR;
using PP_ERP.Application.Common;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.Organization.Purchase;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.Domain.Entities;
using PP_ERP.DTO.GoodsReceipt;

namespace PP_ERP.Application.Organization.GoodsReceipt
{
    public class CommandCreateGoodsReceiptHandler : IRequestHandler<CommandCreateGoodsReceipt, RESULT_GOODS_RECEIPT_DTO>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;
        private readonly IDocumentNumberService _documentNumber;

        public CommandCreateGoodsReceiptHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser, IDocumentNumberService documentNumber)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
            _documentNumber = documentNumber;
        }

        public async Task<RESULT_GOODS_RECEIPT_DTO> Handle(CommandCreateGoodsReceipt request, CancellationToken cancellationToken)
        {
            var data = request.Data;
            var (companyId, branchId) = PurchaseCommon.RequireWorkContext(_currentUser);
            var userId = _currentUser.USER_ID;

            return await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                var now = DateTime.Now;
                var entity = new GOODS_RECEIPT
                {
                    COMPANY_ID = companyId,
                    BRANCH_ID = branchId,
                    GOODS_RECEIPT_NO = string.Empty,
                    IS_ACTIVE = true,
                    IS_DELETE = false,
                    CREATED_BY_ID = userId,
                    CREATED_DATE = now,
                    LAST_UPDATE_ID = userId,
                    LAST_UPDATE_DATE = now,
                    ROW_UN = Guid.NewGuid()
                };
                await GoodsReceiptHelper.ValidateAndApplyAsync(_unitOfWork, entity, data, companyId, branchId, userId);

                entity.GOODS_RECEIPT_NO = await PurchaseCommon.ResolveDocumentNoAsync(_documentNumber, DocumentTypes.GoodsReceipt, companyId, branchId,
                    data.GOODS_RECEIPT_DATE, userId, data.GOODS_RECEIPT_NO, GoodsReceiptHelper.DocumentName,
                    code => _unitOfWork.GoodsReceipt.AnyAsync(x => x.COMPANY_ID == companyId && x.BRANCH_ID == branchId && x.GOODS_RECEIPT_NO == code));
                await PurchaseCommon.SetStatusAsync(_unitOfWork, entity, DocumentStatus.Draft, userId);

                await _unitOfWork.GoodsReceipt.AddAsync(entity);
                await _unitOfWork.SaveChangesAsync();

                // จำนวนที่รับแล้วของใบสั่งซื้อ (ครบแล้วปิดใบสั่งซื้ออัตโนมัติ)
                await PurchaseLinkSync.SyncPurchaseOrderAsync(_unitOfWork, entity.PURCHASE_ORDER_ID, userId);

                return (await GoodsReceiptHelper.GetResultAsync(_unitOfWork, entity.GOODS_RECEIPT_ID, companyId, branchId))!;
            });
        }
    }
}
