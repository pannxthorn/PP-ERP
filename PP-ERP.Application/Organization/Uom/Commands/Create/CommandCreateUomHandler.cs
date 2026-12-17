using PP_ERP.Application.Common;
using MediatR;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.Domain.Entities;
using PP_ERP.DTO.Uom;

namespace PP_ERP.Application.Organization.Uom
{
    public class CommandCreateUomHandler : IRequestHandler<CommandCreateUom, RESULT_UOM_DTO>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;
        private readonly IDocumentNumberService _documentNumber;

        public CommandCreateUomHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser, IDocumentNumberService documentNumber)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
            _documentNumber = documentNumber;
        }

        public async Task<RESULT_UOM_DTO> Handle(CommandCreateUom request, CancellationToken cancellationToken)
        {
            var data = request.Data;
            var autoCode = await _documentNumber.IsAutoAsync(DocumentTypes.Uom, _currentUser.BRANCH_ID);

            // เลขรันถูกจองใน transaction เดียวกับการบันทึก ถ้าบันทึกไม่ผ่าน เลขจะไม่ถูกใช้
            return await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                if (autoCode)
                {
                    data.UOM_CODE = await AutoCode.NextAsync(_documentNumber, DocumentTypes.Uom, _currentUser.BRANCH_ID, _currentUser.USER_ID,
                        code => _unitOfWork.Uom.AnyAsync(x => x.UOM_CODE == code && !x.IS_DELETE));
                }

                await UomHelper.ValidateAsync(_unitOfWork, data, null);

                var now = DateTime.Now;
                var entity = new UOM
                {
                    UOM_CODE = string.Empty,
                    UOM_NAME = string.Empty,
                    IS_DELETE = false,
                    CREATED_BY_ID = _currentUser.USER_ID,
                    CREATED_DATE = now,
                    LAST_UPDATE_ID = _currentUser.USER_ID,
                    LAST_UPDATE_DATE = now,
                    ROW_UN = Guid.NewGuid()
                };
                UomHelper.Apply(entity, data);

                await _unitOfWork.Uom.AddAsync(entity);
                await _unitOfWork.SaveChangesAsync();

                return (await UomHelper.GetResultAsync(_unitOfWork, entity.UOM_ID))!;
            });
        }
    }
}
