using PP_ERP.Domain.Entities;

namespace PP_ERP.Application.Interfaces
{
    public interface IJwtTokenService
    {
        (string Token, DateTime ExpiresAt) CreateToken(SYS_USER user);
    }
}
