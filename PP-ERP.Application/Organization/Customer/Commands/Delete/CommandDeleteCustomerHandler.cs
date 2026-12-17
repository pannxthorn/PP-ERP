using MediatR;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.UnitOfWork;

namespace PP_ERP.Application.Organization.Customer
{
    public class CommandDeleteCustomerHandler : IRequestHandler<CommandDeleteCustomer, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public CommandDeleteCustomerHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<bool> Handle(CommandDeleteCustomer request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Customer.GetAsync(
                x => x.CUSTOMER_ID == request.CUSTOMER_ID && !x.IS_DELETE);

            if (entity == null) return false;

            await CustomerHelper.EnsureCanDeleteAsync(_unitOfWork, entity.CUSTOMER_ID);

            entity.IS_DELETE = true;
            entity.IS_ACTIVE = false;
            entity.LAST_UPDATE_ID = _currentUser.USER_ID;
            entity.LAST_UPDATE_DATE = DateTime.Now;

            _unitOfWork.Customer.Update(entity);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
