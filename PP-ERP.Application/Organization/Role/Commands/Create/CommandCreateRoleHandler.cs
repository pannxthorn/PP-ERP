using MediatR;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.Domain.Entities;
using PP_ERP.DTO.Role;

namespace PP_ERP.Application.Organization.Role
{
    public class CommandCreateRoleHandler : IRequestHandler<CommandCreateRole, RESULT_ROLE_DTO>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public CommandCreateRoleHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<RESULT_ROLE_DTO> Handle(CommandCreateRole request, CancellationToken cancellationToken)
        {
            var data = request.Data;
            var currentUserId = _currentUser.USER_ID;

            await RoleHelper.ValidateAsync(_unitOfWork, data, excludeRoleId: null);

            var entity = new ROLE
            {
                ROLE_CODE = data.ROLE_CODE.Trim().ToUpperInvariant(),
                ROLE_NAME = data.ROLE_NAME.Trim(),
                DESCRIPTION = data.DESCRIPTION,
                IS_SYSTEM_ADMIN = data.IS_SYSTEM_ADMIN,
                IS_ACTIVE = data.IS_ACTIVE,
                IS_DELETE = false,
                CREATED_BY_ID = currentUserId,
                CREATED_DATE = DateTime.Now,
                LAST_UPDATE_ID = currentUserId,
                LAST_UPDATE_DATE = DateTime.Now,
                ROW_UN = Guid.NewGuid()
            };

            await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                await _unitOfWork.Role.AddAsync(entity);
                await _unitOfWork.SaveChangesAsync();

                await RoleHelper.SyncPermissionsAsync(_unitOfWork, entity.ROLE_ID, data.PERMISSION_CODES, currentUserId);
                await RoleHelper.SyncUsersAsync(_unitOfWork, entity.ROLE_ID, data.USER_IDS, currentUserId);
                await _unitOfWork.SaveChangesAsync();
            });

            return (await RoleHelper.GetResultAsync(_unitOfWork, entity.ROLE_ID))!;
        }
    }
}
