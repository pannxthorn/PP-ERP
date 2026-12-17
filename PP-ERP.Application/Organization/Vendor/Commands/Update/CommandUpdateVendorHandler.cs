using PP_ERP.Application.Common;
using MediatR;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.DTO.Vendor;

namespace PP_ERP.Application.Organization.Vendor
{
    public class CommandUpdateVendorHandler : IRequestHandler<CommandUpdateVendor, RESULT_VENDOR_DTO?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;
        private readonly IDocumentNumberService _documentNumber;

        public CommandUpdateVendorHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser, IDocumentNumberService documentNumber)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
            _documentNumber = documentNumber;
        }

        public async Task<RESULT_VENDOR_DTO?> Handle(CommandUpdateVendor request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Vendor.GetAsync(
                x => x.VENDOR_ID == request.VENDOR_ID && !x.IS_DELETE);

            if (entity == null) return null;

            var data = request.Data;
            // ตั้งให้ออกรหัสอัตโนมัติ: รหัสแก้ไม่ได้ ใช้รหัสเดิมเสมอ
            if (await _documentNumber.IsAutoAsync(DocumentTypes.Vendor, _currentUser.BRANCH_ID))
                data.VENDOR_CODE = entity.VENDOR_CODE;

            await VendorHelper.ValidateAsync(_unitOfWork, data, request.VENDOR_ID);

            VendorHelper.Apply(entity, data);
            entity.LAST_UPDATE_ID = _currentUser.USER_ID;
            entity.LAST_UPDATE_DATE = DateTime.Now;

            _unitOfWork.Vendor.Update(entity);
            await _unitOfWork.SaveChangesAsync();

            return await VendorHelper.GetResultAsync(_unitOfWork, entity.VENDOR_ID);
        }
    }
}
