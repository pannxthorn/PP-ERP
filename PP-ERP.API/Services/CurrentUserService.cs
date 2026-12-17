using Microsoft.IdentityModel.JsonWebTokens;
using PP_ERP.Application.Interfaces;

namespace PP_ERP.API.Services
{
    /// <summary>Reads the signed-in user from the JWT on the current HTTP request.</summary>
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private System.Security.Claims.ClaimsPrincipal? Principal => _httpContextAccessor.HttpContext?.User;

        public bool IS_AUTHENTICATED => Principal?.Identity?.IsAuthenticated ?? false;

        public int USER_ID =>
            int.TryParse(Principal?.FindFirst(JwtRegisteredClaimNames.Sub)?.Value, out var id) ? id : 0;

        public string? USERNAME => Principal?.FindFirst(JwtRegisteredClaimNames.UniqueName)?.Value;
    }
}
