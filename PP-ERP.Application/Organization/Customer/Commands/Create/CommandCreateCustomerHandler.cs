using PP_ERP.Application.Common;
using MediatR;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.Domain.Entities;
using PP_ERP.DTO.Customer;

namespace PP_ERP.Application.Organization.Customer
{
    public class CommandCreateCustomerHandler : IRequestHandler<CommandCreateCustomer, RESULT_CUSTOMER_DTO>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;
        private readonly IDocumentNumberService _documentNumber;

        public CommandCreateCustomerHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser, IDocumentNumberService documentNumber)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
            _documentNumber = documentNumber;
        }

        public async Task<RESULT_CUSTOMER_DTO> Handle(CommandCreateCustomer request, CancellationToken cancellationToken)
        {
            var data = request.Data;
            var autoCode = await _documentNumber.IsAutoAsync(DocumentTypes.Customer, _currentUser.BRANCH_ID);

            // เลขรันถูกจองใน transaction เดียวกับการบันทึก ถ้าบันทึกไม่ผ่าน เลขจะไม่ถูกใช้
            return await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                if (autoCode)
                {
                    data.CUSTOMER_CODE = await AutoCode.NextAsync(_documentNumber, DocumentTypes.Customer, _currentUser.BRANCH_ID, _currentUser.USER_ID,
                        code => _unitOfWork.Customer.AnyAsync(x => x.CUSTOMER_CODE == code && !x.IS_DELETE));
                }

                await CustomerHelper.ValidateAsync(_unitOfWork, data, null);

                var now = DateTime.Now;
                var entity = new CUSTOMER
                {
                    IS_DELETE = false,
                    CREATED_BY_ID = _currentUser.USER_ID,
                    CREATED_DATE = now,
                    LAST_UPDATE_ID = _currentUser.USER_ID,
                    LAST_UPDATE_DATE = now,
                    ROW_UN = Guid.NewGuid()
                };
                CustomerHelper.Apply(entity, data);

                await _unitOfWork.Customer.AddAsync(entity);
                await _unitOfWork.SaveChangesAsync();

                return (await CustomerHelper.GetResultAsync(_unitOfWork, entity.CUSTOMER_ID))!;
            });
        }
    }
}
