using MediatR;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.UnitOfWork;

namespace PP_ERP.Application.Organization.PaymentTerm
{
    public class CommandDeletePaymentTermHandler : IRequestHandler<CommandDeletePaymentTerm, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public CommandDeletePaymentTermHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<bool> Handle(CommandDeletePaymentTerm request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.PaymentTerm.GetAsync(
                x => x.PAYMENT_TERM_ID == request.PAYMENT_TERM_ID && !x.IS_DELETE);

            if (entity == null) return false;

            await PaymentTermHelper.EnsureCanDeleteAsync(_unitOfWork, entity.PAYMENT_TERM_ID);

            entity.IS_DELETE = true;
            entity.IS_ACTIVE = false;
            entity.LAST_UPDATE_ID = _currentUser.USER_ID;
            entity.LAST_UPDATE_DATE = DateTime.Now;

            _unitOfWork.PaymentTerm.Update(entity);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
