using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using PP_ERP.Application.Interfaces;
using PP_ERP.Domain.Entities;
using PP_ERP.Infrastructure.Options;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace PP_ERP.Infrastructure.Services
{
    public class JwtTokenService : IJwtTokenService
    {
        private readonly JwtOptions _options;

        public JwtTokenService(IOptions<JwtOptions> options)
        {
            _options = options.Value;
        }

        public (string Token, DateTime ExpiresAt) CreateToken(SYS_USER user)
        {
            var expiresAt = DateTime.UtcNow.AddMinutes(_options.ExpireMinutes);

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.USER_ID.ToString()),
                new(JwtRegisteredClaimNames.UniqueName, user.USERNAME),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            };

            if (user.COMPANY_ID.HasValue) claims.Add(new Claim("company_id", user.COMPANY_ID.Value.ToString()));
            if (user.BRANCH_ID.HasValue) claims.Add(new Claim("branch_id", user.BRANCH_ID.Value.ToString()));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Key));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _options.Issuer,
                audience: _options.Audience,
                claims: claims,
                expires: expiresAt,
                signingCredentials: credentials);

            return (new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
        }
    }
}
