using MediatR;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.DTO.Role;

namespace PP_ERP.Application.Organization.Role
{
    public class CommandUpdateRoleHandler : IRequestHandler<CommandUpdateRole, RESULT_ROLE_DTO?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public CommandUpdateRoleHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<RESULT_ROLE_DTO?> Handle(CommandUpdateRole request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Role.GetAsync(
                x => x.ROLE_ID == request.ROLE_ID && !x.IS_DELETE);

            if (entity == null) return null;

            var data = request.Data;
            var currentUserId = _currentUser.USER_ID;

            await RoleHelper.ValidateAsync(_unitOfWork, data, excludeRoleId: entity.ROLE_ID);

            entity.ROLE_CODE = data.ROLE_CODE.Trim().ToUpperInvariant();
            entity.ROLE_NAME = data.ROLE_NAME.Trim();
            entity.DESCRIPTION = data.DESCRIPTION;
            entity.IS_SYSTEM_ADMIN = data.IS_SYSTEM_ADMIN;
            entity.IS_ACTIVE = data.IS_ACTIVE;
            entity.LAST_UPDATE_ID = currentUserId;
            entity.LAST_UPDATE_DATE = DateTime.Now;

            await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                _unitOfWork.Role.Update(entity);
                await RoleHelper.SyncPermissionsAsync(_unitOfWork, entity.ROLE_ID, data.PERMISSION_CODES, currentUserId);
                await RoleHelper.SyncUsersAsync(_unitOfWork, entity.ROLE_ID, data.USER_IDS, currentUserId);
                await _unitOfWork.SaveChangesAsync();
            });

            return await RoleHelper.GetResultAsync(_unitOfWork, entity.ROLE_ID);
        }
    }
}
