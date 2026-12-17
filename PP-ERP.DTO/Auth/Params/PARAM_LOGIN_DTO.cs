using System.Diagnostics.CodeAnalysis;

namespace PP_ERP.DTO.Auth
{
    public class PARAM_LOGIN_DTO
    {
        public required string USERNAME { get; set; }
        public required string PASSWORD { get; set; }

        [SetsRequiredMembers]
        public PARAM_LOGIN_DTO()
        {
            USERNAME = string.Empty;
            PASSWORD = string.Empty;
        }
    }
}
