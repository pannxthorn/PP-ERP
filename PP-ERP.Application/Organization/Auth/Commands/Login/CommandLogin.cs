using MediatR;
using PP_ERP.DTO.Auth;

namespace PP_ERP.Application.Organization.Auth
{
    /// <summary>Returns null when the username or password is wrong.</summary>
    public class CommandLogin : IRequest<RESULT_LOGIN_DTO?>
    {
        public required PARAM_LOGIN_DTO Data { get; set; }
    }
}
