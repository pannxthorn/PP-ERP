using MediatR;
using PP_ERP.DTO.Role;

namespace PP_ERP.Application.Organization.Role
{
    public class CommandUpdateRole : IRequest<RESULT_ROLE_DTO?>
    {
        public int ROLE_ID { get; set; }
        public required PARAM_ROLE_DTO Data { get; set; }
    }
}
