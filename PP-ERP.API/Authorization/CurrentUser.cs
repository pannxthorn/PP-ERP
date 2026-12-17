using System.Security.Claims;

namespace PP_ERP.API.Authorization
{
    public static class CurrentUser
    {
        /// <summary>
        /// claim ที่ใช้เก็บ USER_ID ใน token (ลองตามลำดับ)
        /// งาน login/JWT ควรใส่ USER_ID ไว้ใน ClaimTypes.NameIdentifier หรือ "sub"
        /// </summary>
        private static readonly string[] UserIdClaimTypes =
        {
            ClaimTypes.NameIdentifier,
            "sub",
            "USER_ID"
        };

        public static int? GetUserId(this ClaimsPrincipal? principal)
        {
            if (principal?.Identity?.IsAuthenticated != true) return null;

            foreach (var type in UserIdClaimTypes)
            {
                var value = principal.FindFirst(type)?.Value;
                if (int.TryParse(value, out var userId)) return userId;
            }

            return null;
        }
    }
}
