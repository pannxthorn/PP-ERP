using MediatR;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.DTO.Role;

namespace PP_ERP.Application.Organization.Role
{
    public class QueryGetAllRoleHandler : IRequestHandler<QueryGetAllRole, IEnumerable<RESULT_ROLE_DTO>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public QueryGetAllRoleHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<RESULT_ROLE_DTO>> Handle(QueryGetAllRole request, CancellationToken cancellationToken)
        {
            try
            {
                var roles = await _unitOfWork.Role.GetManyAsync<RESULT_ROLE_DTO>(
                    x => x.IS_ACTIVE && !x.IS_DELETE,
                    x => new RESULT_ROLE_DTO
                    {
                        ROLE_ID = x.ROLE_ID,
                        ROLE_CODE = x.ROLE_CODE,
                        ROLE_NAME = x.ROLE_NAME,
                        DESCRIPTION = x.DESCRIPTION,
                        IS_SYSTEM_ADMIN = x.IS_SYSTEM_ADMIN,
                        IS_ACTIVE = x.IS_ACTIVE,
                        IS_DELETE = x.IS_DELETE,
                        CREATED_BY_ID = x.CREATED_BY_ID,
                        CREATED_DATE = x.CREATED_DATE,
                        LAST_UPDATE_ID = x.LAST_UPDATE_ID,
                        LAST_UPDATE_DATE = x.LAST_UPDATE_DATE,
                        ROW_UN = x.ROW_UN,
                        PERMISSION_COUNT = x.ROLE_PERMISSIONS.Count(p => p.IS_ACTIVE && !p.IS_DELETE),
                        USER_COUNT = x.USER_ROLES.Count(u => u.IS_ACTIVE && !u.IS_DELETE && u.USER.IS_ACTIVE && !u.USER.IS_DELETE)
                    });

                return roles;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error retrieving role data.", ex);
            }
        }
    }
}
