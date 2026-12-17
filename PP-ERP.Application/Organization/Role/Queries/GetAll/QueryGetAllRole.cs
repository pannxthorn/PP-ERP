using MediatR;
using PP_ERP.DTO.Role;

namespace PP_ERP.Application.Organization.Role
{
    public class QueryGetAllRole : IRequest<IEnumerable<RESULT_ROLE_DTO>>
    {
    }
}
