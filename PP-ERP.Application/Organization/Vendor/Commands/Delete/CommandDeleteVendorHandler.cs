using MediatR;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.UnitOfWork;

namespace PP_ERP.Application.Organization.Vendor
{
    public class CommandDeleteVendorHandler : IRequestHandler<CommandDeleteVendor, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public CommandDeleteVendorHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<bool> Handle(CommandDeleteVendor request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Vendor.GetAsync(
                x => x.VENDOR_ID == request.VENDOR_ID && !x.IS_DELETE);

            if (entity == null) return false;

            await VendorHelper.EnsureCanDeleteAsync(_unitOfWork, entity.VENDOR_ID);

            entity.IS_DELETE = true;
            entity.IS_ACTIVE = false;
            entity.LAST_UPDATE_ID = _currentUser.USER_ID;
            entity.LAST_UPDATE_DATE = DateTime.Now;

            _unitOfWork.Vendor.Update(entity);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
