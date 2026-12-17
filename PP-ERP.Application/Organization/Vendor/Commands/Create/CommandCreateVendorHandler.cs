using MediatR;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.Domain.Entities;
using PP_ERP.DTO.Vendor;

namespace PP_ERP.Application.Organization.Vendor
{
    public class CommandCreateVendorHandler : IRequestHandler<CommandCreateVendor, RESULT_VENDOR_DTO>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public CommandCreateVendorHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<RESULT_VENDOR_DTO> Handle(CommandCreateVendor request, CancellationToken cancellationToken)
        {
            var data = request.Data;
            await VendorHelper.ValidateAsync(_unitOfWork, data, null);

            var now = DateTime.Now;
            var entity = new VENDOR
            {
                IS_DELETE = false,
                CREATED_BY_ID = _currentUser.USER_ID,
                CREATED_DATE = now,
                LAST_UPDATE_ID = _currentUser.USER_ID,
                LAST_UPDATE_DATE = now,
                ROW_UN = Guid.NewGuid()
            };
            VendorHelper.Apply(entity, data);

            await _unitOfWork.Vendor.AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();

            return (await VendorHelper.GetResultAsync(_unitOfWork, entity.VENDOR_ID))!;
        }
    }
}
