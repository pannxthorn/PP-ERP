using MediatR;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.DTO.Role;

namespace PP_ERP.Application.Organization.Role
{
    public class QueryGetRoleByIdHandler : IRequestHandler<QueryGetRoleById, RESULT_ROLE_DTO?>
    {
        private readonly IUnitOfWork _unitOfWork;

        public QueryGetRoleByIdHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<RESULT_ROLE_DTO?> Handle(QueryGetRoleById request, CancellationToken cancellationToken)
        {
            var role = await RoleHelper.GetResultAsync(_unitOfWork, request.ROLE_ID);
            return role != null && role.IS_ACTIVE ? role : null;
        }
    }
}
