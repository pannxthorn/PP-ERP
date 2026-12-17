using MediatR;

namespace PP_ERP.Application.Organization.Role
{
    public class CommandDeleteRole : IRequest<bool>
    {
        public int ROLE_ID { get; set; }
    }
}
