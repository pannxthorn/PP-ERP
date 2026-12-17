using MediatR;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.UnitOfWork;

namespace PP_ERP.Application.Organization.Uom
{
    public class CommandDeleteUomHandler : IRequestHandler<CommandDeleteUom, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public CommandDeleteUomHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<bool> Handle(CommandDeleteUom request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Uom.GetAsync(
                x => x.UOM_ID == request.UOM_ID && !x.IS_DELETE);

            if (entity == null) return false;

            await UomHelper.EnsureCanDeleteAsync(_unitOfWork, entity.UOM_ID);

            entity.IS_DELETE = true;
            entity.IS_ACTIVE = false;
            entity.LAST_UPDATE_ID = _currentUser.USER_ID;
            entity.LAST_UPDATE_DATE = DateTime.Now;

            _unitOfWork.Uom.Update(entity);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
