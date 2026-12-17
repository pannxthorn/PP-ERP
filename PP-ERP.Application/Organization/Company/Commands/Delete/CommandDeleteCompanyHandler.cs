using PP_ERP.Application.Interfaces;
using MediatR;
using PP_ERP.Application.UnitOfWork;

namespace PP_ERP.Application.Organization.Company
{
    public class CommandDeleteCompanyHandler : IRequestHandler<CommandDeleteCompany, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public CommandDeleteCompanyHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<bool> Handle(CommandDeleteCompany request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Company.GetAsync(
                x => x.COMPANY_ID == request.COMPANY_ID && !x.IS_DELETE);

            if (entity == null) return false;

            entity.IS_DELETE = true;
            entity.IS_ACTIVE = false;
            entity.LAST_UPDATE_ID = _currentUser.USER_ID;
            entity.LAST_UPDATE_DATE = DateTime.Now;

            _unitOfWork.Company.Update(entity);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
