using PP_ERP.Application.Common;
using MediatR;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.DTO.Customer;

namespace PP_ERP.Application.Organization.Customer
{
    public class CommandUpdateCustomerHandler : IRequestHandler<CommandUpdateCustomer, RESULT_CUSTOMER_DTO?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;
        private readonly IDocumentNumberService _documentNumber;

        public CommandUpdateCustomerHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser, IDocumentNumberService documentNumber)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
            _documentNumber = documentNumber;
        }

        public async Task<RESULT_CUSTOMER_DTO?> Handle(CommandUpdateCustomer request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Customer.GetAsync(
                x => x.CUSTOMER_ID == request.CUSTOMER_ID && !x.IS_DELETE);

            if (entity == null) return null;

            var data = request.Data;
            // ตั้งให้ออกรหัสอัตโนมัติ: รหัสแก้ไม่ได้ ใช้รหัสเดิมเสมอ
            if (await _documentNumber.IsAutoAsync(DocumentTypes.Customer, _currentUser.BRANCH_ID))
                data.CUSTOMER_CODE = entity.CUSTOMER_CODE;

            await CustomerHelper.ValidateAsync(_unitOfWork, data, request.CUSTOMER_ID);

            CustomerHelper.Apply(entity, data);
            entity.LAST_UPDATE_ID = _currentUser.USER_ID;
            entity.LAST_UPDATE_DATE = DateTime.Now;

            _unitOfWork.Customer.Update(entity);
            await _unitOfWork.SaveChangesAsync();

            return await CustomerHelper.GetResultAsync(_unitOfWork, entity.CUSTOMER_ID);
        }
    }
}
