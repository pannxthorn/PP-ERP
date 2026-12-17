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

        public int? COMPANY_ID => ReadContext(CompanyHeader, "company_id");

        public int? BRANCH_ID => ReadContext(BranchHeader, "branch_id");

        // header ที่ WEB ส่งมา (บริษัท/สาขาที่เลือก) ก่อน แล้วค่อยใช้ claim ใน JWT
        private int? ReadContext(string header, string claim)
        {
            if (!IS_AUTHENTICATED) return null;

            var headerValue = _httpContextAccessor.HttpContext?.Request.Headers[header].ToString();
            if (int.TryParse(headerValue, out var fromHeader) && fromHeader > 0) return fromHeader;

            return int.TryParse(Principal?.FindFirst(claim)?.Value, out var fromClaim) && fromClaim > 0 ? fromClaim : null;
        }
    }
}
