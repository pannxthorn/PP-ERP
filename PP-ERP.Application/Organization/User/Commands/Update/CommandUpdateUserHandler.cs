using PP_ERP.Application.Exceptions;
using PP_ERP.Application.Interfaces;
using MediatR;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.DTO.User;

namespace PP_ERP.Application.Organization.User
{
    public class CommandUpdateUserHandler : IRequestHandler<CommandUpdateUser, RESULT_USER_DTO?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;
        private readonly IPasswordHasher _passwordHasher;

        public CommandUpdateUserHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser, IPasswordHasher passwordHasher)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
            _passwordHasher = passwordHasher;
        }

        public async Task<RESULT_USER_DTO?> Handle(CommandUpdateUser request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.User.GetAsync(
                x => x.USER_ID == request.USER_ID && !x.IS_DELETE);

            if (entity == null) return null;

            var data = request.Data;
            var username = data.USERNAME?.Trim();

            if (string.IsNullOrEmpty(username))
                throw new ValidationException("USERNAME is required.");

            if (await _unitOfWork.User.AnyAsync(x => x.USERNAME == username && !x.IS_DELETE && x.USER_ID != request.USER_ID))
                throw new ConflictException($"Username '{username}' is already in use.");

            entity.COMPANY_ID = data.COMPANY_ID;
            entity.BRANCH_ID = data.BRANCH_ID;
            entity.USERNAME = username;
            entity.COMMENT = data.COMMENT;
            entity.IS_ACTIVE = data.IS_ACTIVE;
            entity.LAST_UPDATE_ID = _currentUser.USER_ID;
            entity.LAST_UPDATE_DATE = DateTime.Now;

            if (!string.IsNullOrEmpty(data.PASSWORD))
            {
                entity.PASSWORD = _passwordHasher.Hash(data.PASSWORD);
            }

            _unitOfWork.User.Update(entity);
            await _unitOfWork.SaveChangesAsync();

            return new RESULT_USER_DTO
            {
                USER_ID = entity.USER_ID,
                COMPANY_ID = entity.COMPANY_ID,
                BRANCH_ID = entity.BRANCH_ID,
                USERNAME = entity.USERNAME,
                COMMENT = entity.COMMENT,
                IS_ACTIVE = entity.IS_ACTIVE,
                IS_DELETE = entity.IS_DELETE,
                CREATED_BY_ID = entity.CREATED_BY_ID,
                CREATED_DATE = entity.CREATED_DATE,
                LAST_UPDATE_ID = entity.LAST_UPDATE_ID,
                LAST_UPDATE_DATE = entity.LAST_UPDATE_DATE,
                ROW_UN = entity.ROW_UN
            };
        }
    }
}
