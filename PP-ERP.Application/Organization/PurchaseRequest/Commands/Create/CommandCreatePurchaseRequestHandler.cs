using MediatR;
using PP_ERP.Application.Common;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.Organization.Purchase;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.Domain.Entities;
using PP_ERP.DTO.PurchaseRequest;

namespace PP_ERP.Application.Organization.PurchaseRequest
{
    public class CommandCreatePurchaseRequestHandler : IRequestHandler<CommandCreatePurchaseRequest, RESULT_PURCHASE_REQUEST_DTO>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;
        private readonly IDocumentNumberService _documentNumber;

        public CommandCreatePurchaseRequestHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser, IDocumentNumberService documentNumber)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
            _documentNumber = documentNumber;
        }

        public async Task<RESULT_PURCHASE_REQUEST_DTO> Handle(CommandCreatePurchaseRequest request, CancellationToken cancellationToken)
        {
            var data = request.Data;
            var (companyId, branchId) = PurchaseCommon.RequireWorkContext(_currentUser);
            var userId = _currentUser.USER_ID;

            PurchaseRequestHelper.ValidateHeader(data);
            var products = await PurchaseCommon.ValidateLinesAsync(_unitOfWork, data.LINES, allowDiscount: false);

            // เลขที่เอกสารถูกจองใน transaction เดียวกับการบันทึก ถ้าบันทึกไม่ผ่าน เลขจะไม่ถูกใช้
            return await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                var no = await PurchaseCommon.ResolveDocumentNoAsync(_documentNumber, DocumentTypes.PurchaseRequest, companyId, branchId,
                    data.PURCHASE_REQUEST_DATE, userId, data.PURCHASE_REQUEST_NO, PurchaseRequestHelper.DocumentName,
                    code => _unitOfWork.PurchaseRequest.AnyAsync(x => x.COMPANY_ID == companyId && x.BRANCH_ID == branchId && x.PURCHASE_REQUEST_NO == code));

                var now = DateTime.Now;
                var entity = new PURCHASE_REQUEST
                {
                    COMPANY_ID = companyId,
                    BRANCH_ID = branchId,
                    PURCHASE_REQUEST_NO = no,
                    IS_ACTIVE = true,
                    IS_DELETE = false,
                    CREATED_BY_ID = userId,
                    CREATED_DATE = now,
                    LAST_UPDATE_ID = userId,
                    LAST_UPDATE_DATE = now,
                    ROW_UN = Guid.NewGuid()
                };
                PurchaseRequestHelper.Apply(entity, data, products, userId);
                await PurchaseCommon.SetStatusAsync(_unitOfWork, entity, DocumentStatus.Draft, userId);

                await _unitOfWork.PurchaseRequest.AddAsync(entity);
                await _unitOfWork.SaveChangesAsync();

                return (await PurchaseRequestHelper.GetResultAsync(_unitOfWork, entity.PURCHASE_REQUEST_ID, companyId, branchId))!;
            });
        }
    }
}
