using MediatR;
using Microsoft.EntityFrameworkCore;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.DTO.Role;

namespace PP_ERP.Application.Organization.Role
{
    public class QueryGetUserPermissionHandler : IRequestHandler<QueryGetUserPermission, RESULT_USER_PERMISSION_DTO>
    {
        private readonly IUnitOfWork _unitOfWork;

        public QueryGetUserPermissionHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<RESULT_USER_PERMISSION_DTO> Handle(QueryGetUserPermission request, CancellationToken cancellationToken)
        {
            var result = new RESULT_USER_PERMISSION_DTO { USER_ID = request.USER_ID };

            var userActive = await _unitOfWork.User.AnyAsync(
                x => x.USER_ID == request.USER_ID && x.IS_ACTIVE && !x.IS_DELETE);
            if (!userActive) return result;

            var roles = await _unitOfWork.UserRole
                .GetQueryable(x => x.USER_ID == request.USER_ID
                                   && x.IS_ACTIVE && !x.IS_DELETE
                                   && x.ROLE.IS_ACTIVE && !x.ROLE.IS_DELETE)
                .Select(x => new
                {
                    x.ROLE.ROLE_CODE,
                    x.ROLE.IS_SYSTEM_ADMIN,
                    PERMISSIONS = x.ROLE.ROLE_PERMISSIONS
                        .Where(p => p.IS_ACTIVE && !p.IS_DELETE)
                        .Select(p => p.PERMISSION_CODE)
                        .ToList()
                })
                .ToListAsync(cancellationToken);

            result.ROLE_CODES = roles.Select(r => r.ROLE_CODE).OrderBy(c => c).ToList();
            result.IS_SYSTEM_ADMIN = roles.Any(r => r.IS_SYSTEM_ADMIN);
            result.PERMISSION_CODES = roles
                .SelectMany(r => r.PERMISSIONS)
                .Select(c => c.ToUpperInvariant())
                .Distinct()
                .OrderBy(c => c)
                .ToList();

            return result;
        }
    }
}
