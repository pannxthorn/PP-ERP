namespace PP_ERP.Infrastructure.Options
{
    public class JwtOptions
    {
        public const string SectionName = "Jwt";

        public string Issuer { get; set; } = "PP-ERP";
        public string Audience { get; set; } = "PP-ERP";

        /// <summary>HMAC-SHA256 signing key. Must be at least 32 characters.</summary>
        public string Key { get; set; } = string.Empty;

        public int ExpireMinutes { get; set; } = 480;
    }
}
