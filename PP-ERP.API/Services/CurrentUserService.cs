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

        public const string CompanyHeader = "X-Company-Id";
        public const string BranchHeader = "X-Branch-Id";

        public int? COMPANY_ID => _readContext(CompanyHeader, "company_id");

        public int? BRANCH_ID => _readContext(BranchHeader, "branch_id");

        /// <summary>Header chosen in the WEB topbar wins; the login claim is the fallback (e.g. Swagger calls).</summary>
        private int? _readContext(string header, string claim)
        {
            if (!IS_AUTHENTICATED) return null;

            var headerValue = _httpContextAccessor.HttpContext?.Request.Headers[header].ToString();
            if (int.TryParse(headerValue, out var fromHeader) && fromHeader > 0) return fromHeader;

            return int.TryParse(Principal?.FindFirst(claim)?.Value, out var fromClaim) ? fromClaim : null;
        }
    }
}
