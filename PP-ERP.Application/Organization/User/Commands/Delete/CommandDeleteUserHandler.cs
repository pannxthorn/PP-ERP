using PP_ERP.Application.Interfaces;
using MediatR;
using PP_ERP.Application.UnitOfWork;

namespace PP_ERP.Application.Organization.User
{
    public class CommandDeleteUserHandler : IRequestHandler<CommandDeleteUser, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public CommandDeleteUserHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<bool> Handle(CommandDeleteUser request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.User.GetAsync(
                x => x.USER_ID == request.USER_ID && !x.IS_DELETE);

            if (entity == null) return false;

            entity.IS_DELETE = true;
            entity.IS_ACTIVE = false;
            entity.LAST_UPDATE_ID = _currentUser.USER_ID;
            entity.LAST_UPDATE_DATE = DateTime.Now;

            _unitOfWork.User.Update(entity);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
