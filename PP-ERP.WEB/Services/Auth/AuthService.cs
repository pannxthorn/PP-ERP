using PP_ERP.DTO.Auth;
using PP_ERP.DTO.BaseDTO;
using PP_ERP.WEB.Services.Base;

namespace PP_ERP.WEB.Services.Auth
{
    public class AuthService : BaseService
    {
        public AuthService(RestCommon rest, IConfiguration configuration)
            : base(rest, configuration)
        {
        }

        public async Task<RESULT_REST_RESPONSE<RESULT_LOGIN_DTO>> Login(PARAM_LOGIN_DTO data)
        {
            return await Post<RESULT_LOGIN_DTO>("api/auth/login", data);
        }
    }
}
