using MediatR;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.DTO.PaymentTerm;

namespace PP_ERP.Application.Organization.PaymentTerm
{
    public class CommandUpdatePaymentTermHandler : IRequestHandler<CommandUpdatePaymentTerm, RESULT_PAYMENT_TERM_DTO?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public CommandUpdatePaymentTermHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<RESULT_PAYMENT_TERM_DTO?> Handle(CommandUpdatePaymentTerm request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.PaymentTerm.GetAsync(
                x => x.PAYMENT_TERM_ID == request.PAYMENT_TERM_ID && !x.IS_DELETE);

            if (entity == null) return null;

            var data = request.Data;
            await PaymentTermHelper.ValidateAsync(_unitOfWork, data, request.PAYMENT_TERM_ID);

            PaymentTermHelper.Apply(entity, data);
            entity.LAST_UPDATE_ID = _currentUser.USER_ID;
            entity.LAST_UPDATE_DATE = DateTime.Now;

            _unitOfWork.PaymentTerm.Update(entity);
            await _unitOfWork.SaveChangesAsync();

            return await PaymentTermHelper.GetResultAsync(_unitOfWork, entity.PAYMENT_TERM_ID);
        }
    }
}
