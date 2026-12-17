using MediatR;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.DTO.Product;

namespace PP_ERP.Application.Organization.Product
{
    public class CommandUpdateProductHandler : IRequestHandler<CommandUpdateProduct, RESULT_PRODUCT_DTO?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public CommandUpdateProductHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<RESULT_PRODUCT_DTO?> Handle(CommandUpdateProduct request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Product.GetAsync(
                x => x.PRODUCT_ID == request.PRODUCT_ID && !x.IS_DELETE);

            if (entity == null) return null;

            var data = request.Data;
            await ProductHelper.ValidateAsync(_unitOfWork, data, request.PRODUCT_ID);

            ProductHelper.Apply(entity, data);
            entity.LAST_UPDATE_ID = _currentUser.USER_ID;
            entity.LAST_UPDATE_DATE = DateTime.Now;

            _unitOfWork.Product.Update(entity);
            await _unitOfWork.SaveChangesAsync();

            return await ProductHelper.GetResultAsync(_unitOfWork, entity.PRODUCT_ID);
        }
    }
}
