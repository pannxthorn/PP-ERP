using MediatR;
using PP_ERP.Application.Common;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.Organization.Purchase;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.Domain.Entities;
using PP_ERP.DTO.PurchaseOrder;

namespace PP_ERP.Application.Organization.PurchaseOrder
{
    public class CommandCreatePurchaseOrderHandler : IRequestHandler<CommandCreatePurchaseOrder, RESULT_PURCHASE_ORDER_DTO>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;
        private readonly IDocumentNumberService _documentNumber;

        public CommandCreatePurchaseOrderHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser, IDocumentNumberService documentNumber)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
            _documentNumber = documentNumber;
        }

        public async Task<RESULT_PURCHASE_ORDER_DTO> Handle(CommandCreatePurchaseOrder request, CancellationToken cancellationToken)
        {
            var data = request.Data;
            var (companyId, branchId) = PurchaseCommon.RequireWorkContext(_currentUser);
            var userId = _currentUser.USER_ID;

            return await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                var now = DateTime.Now;
                var entity = new PURCHASE_ORDER
                {
                    COMPANY_ID = companyId,
                    BRANCH_ID = branchId,
                    PURCHASE_ORDER_NO = string.Empty,
                    IS_ACTIVE = true,
                    IS_DELETE = false,
                    CREATED_BY_ID = userId,
                    CREATED_DATE = now,
                    LAST_UPDATE_ID = userId,
                    LAST_UPDATE_DATE = now,
                    ROW_UN = Guid.NewGuid()
                };
                await PurchaseOrderHelper.ValidateAndApplyAsync(_unitOfWork, entity, data, companyId, branchId, userId);

                entity.PURCHASE_ORDER_NO = await PurchaseCommon.ResolveDocumentNoAsync(_documentNumber, DocumentTypes.PurchaseOrder, companyId, branchId,
                    data.PURCHASE_ORDER_DATE, userId, data.PURCHASE_ORDER_NO, PurchaseOrderHelper.DocumentName,
                    code => _unitOfWork.PurchaseOrder.AnyAsync(x => x.COMPANY_ID == companyId && x.BRANCH_ID == branchId && x.PURCHASE_ORDER_NO == code));
                await PurchaseCommon.SetStatusAsync(_unitOfWork, entity, DocumentStatus.Draft, userId);

                await _unitOfWork.PurchaseOrder.AddAsync(entity);
                await _unitOfWork.SaveChangesAsync();

                // จำนวนที่สั่งซื้อแล้วของใบขอซื้อ (ครบแล้วปิดใบขอซื้ออัตโนมัติ)
                await PurchaseLinkSync.SyncPurchaseRequestAsync(_unitOfWork, entity.PURCHASE_REQUEST_ID, userId);

                return (await PurchaseOrderHelper.GetResultAsync(_unitOfWork, entity.PURCHASE_ORDER_ID, companyId, branchId))!;
            });
        }
    }
}
