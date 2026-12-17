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

        public CommandCreateCustomerHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<RESULT_CUSTOMER_DTO> Handle(CommandCreateCustomer request, CancellationToken cancellationToken)
        {
            var data = request.Data;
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
        }
    }
}
