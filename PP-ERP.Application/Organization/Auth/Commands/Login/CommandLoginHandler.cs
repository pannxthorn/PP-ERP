using MediatR;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.DTO.Auth;

namespace PP_ERP.Application.Organization.Auth
{
    public class CommandLoginHandler : IRequestHandler<CommandLogin, RESULT_LOGIN_DTO?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtTokenService _jwtTokenService;

        public CommandLoginHandler(IUnitOfWork unitOfWork, IPasswordHasher passwordHasher, IJwtTokenService jwtTokenService)
        {
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
            _jwtTokenService = jwtTokenService;
        }

        public async Task<RESULT_LOGIN_DTO?> Handle(CommandLogin request, CancellationToken cancellationToken)
        {
            var username = request.Data.USERNAME?.Trim();
            var password = request.Data.PASSWORD;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password)) return null;

            var entity = await _unitOfWork.User.GetAsync(
                x => x.USERNAME == username && x.IS_ACTIVE && !x.IS_DELETE);

            if (entity == null) return null;

            if (!_passwordHasher.Verify(entity.PASSWORD, password, out var needsRehash)) return null;

            // Upgrade legacy plain-text passwords (or old hash parameters) on successful login
            if (needsRehash)
            {
                entity.PASSWORD = _passwordHasher.Hash(password);
                entity.LAST_UPDATE_ID = entity.USER_ID;
                entity.LAST_UPDATE_DATE = DateTime.Now;
                _unitOfWork.User.Update(entity);
                await _unitOfWork.SaveChangesAsync();
            }

            var (token, expiresAt) = _jwtTokenService.CreateToken(entity);

            return new RESULT_LOGIN_DTO
            {
                ACCESS_TOKEN = token,
                EXPIRES_AT = expiresAt,
                USER_ID = entity.USER_ID,
                USERNAME = entity.USERNAME,
                COMPANY_ID = entity.COMPANY_ID,
                BRANCH_ID = entity.BRANCH_ID
            };
        }
    }
}
