using PP_ERP.Application.Common;
using MediatR;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.DTO.Uom;

namespace PP_ERP.Application.Organization.Uom
{
    public class CommandUpdateUomHandler : IRequestHandler<CommandUpdateUom, RESULT_UOM_DTO?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;
        private readonly IDocumentNumberService _documentNumber;

        public CommandUpdateUomHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser, IDocumentNumberService documentNumber)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
            _documentNumber = documentNumber;
        }

        public async Task<RESULT_UOM_DTO?> Handle(CommandUpdateUom request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Uom.GetAsync(
                x => x.UOM_ID == request.UOM_ID && !x.IS_DELETE);

            if (entity == null) return null;

            var data = request.Data;
            // ตั้งให้ออกรหัสอัตโนมัติ: รหัสแก้ไม่ได้ ใช้รหัสเดิมเสมอ
            if (await _documentNumber.IsAutoAsync(DocumentTypes.Uom, _currentUser.BRANCH_ID))
                data.UOM_CODE = entity.UOM_CODE;

            await UomHelper.ValidateAsync(_unitOfWork, data, request.UOM_ID);

            UomHelper.Apply(entity, data);
            entity.LAST_UPDATE_ID = _currentUser.USER_ID;
            entity.LAST_UPDATE_DATE = DateTime.Now;

            _unitOfWork.Uom.Update(entity);
            await _unitOfWork.SaveChangesAsync();

            return await UomHelper.GetResultAsync(_unitOfWork, entity.UOM_ID);
        }
    }
}
