using MediatR;
using PP_ERP.Application.UnitOfWork;

namespace PP_ERP.Application.Organization.Role
{
    public class CommandDeleteRoleHandler : IRequestHandler<CommandDeleteRole, bool>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CommandDeleteRoleHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(CommandDeleteRole request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Role.GetAsync(
                x => x.ROLE_ID == request.ROLE_ID && !x.IS_DELETE);

            if (entity == null) return false;

            if (entity.IS_SYSTEM_ADMIN)
                throw new InvalidOperationException("ไม่สามารถลบ Role ผู้ดูแลระบบได้");

            // soft delete: role ที่ถูกลบจะไม่ให้สิทธิ์ใดๆ อีก (query สิทธิ์กรอง IS_DELETE ของ role อยู่แล้ว)
            entity.IS_DELETE = true;
            entity.IS_ACTIVE = false;
            entity.LAST_UPDATE_ID = 1; // TODO: replace with actual user id
            entity.LAST_UPDATE_DATE = DateTime.Now;

            _unitOfWork.Role.Update(entity);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
