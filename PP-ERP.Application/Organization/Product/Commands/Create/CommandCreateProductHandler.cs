using PP_ERP.Application.Common;
using MediatR;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.Domain.Entities;
using PP_ERP.DTO.Product;

namespace PP_ERP.Application.Organization.Product
{
    public class CommandCreateProductHandler : IRequestHandler<CommandCreateProduct, RESULT_PRODUCT_DTO>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;
        private readonly IDocumentNumberService _documentNumber;

        public CommandCreateProductHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser, IDocumentNumberService documentNumber)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
            _documentNumber = documentNumber;
        }

        public async Task<RESULT_PRODUCT_DTO> Handle(CommandCreateProduct request, CancellationToken cancellationToken)
        {
            var data = request.Data;
            var autoCode = await _documentNumber.IsAutoAsync(DocumentTypes.Product, _currentUser.BRANCH_ID);

            // เลขรันถูกจองใน transaction เดียวกับการบันทึก ถ้าบันทึกไม่ผ่าน เลขจะไม่ถูกใช้
            return await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                if (autoCode)
                {
                    data.PRODUCT_CODE = await AutoCode.NextAsync(_documentNumber, DocumentTypes.Product, _currentUser.BRANCH_ID, _currentUser.USER_ID,
                        code => _unitOfWork.Product.AnyAsync(x => x.PRODUCT_CODE == code && !x.IS_DELETE));
                }

                await ProductHelper.ValidateAsync(_unitOfWork, data, null);

                var now = DateTime.Now;
                var entity = new PRODUCT
                {
                    PRODUCT_CODE = string.Empty,
                    PRODUCT_NAME = string.Empty,
                    IS_DELETE = false,
                    CREATED_BY_ID = _currentUser.USER_ID,
                    CREATED_DATE = now,
                    LAST_UPDATE_ID = _currentUser.USER_ID,
                    LAST_UPDATE_DATE = now,
                    ROW_UN = Guid.NewGuid()
                };
                ProductHelper.Apply(entity, data);

                await _unitOfWork.Product.AddAsync(entity);
                await _unitOfWork.SaveChangesAsync();

                return (await ProductHelper.GetResultAsync(_unitOfWork, entity.PRODUCT_ID))!;
            });
        }
    }
}
