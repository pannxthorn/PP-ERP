using MediatR;
using PP_ERP.DTO.Role;

namespace PP_ERP.Application.Organization.Role
{
    public class QueryGetRoleById : IRequest<RESULT_ROLE_DTO?>
    {
        public int ROLE_ID { get; set; }
    }
}
