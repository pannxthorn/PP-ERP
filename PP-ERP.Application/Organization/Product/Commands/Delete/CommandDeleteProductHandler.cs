using MediatR;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.UnitOfWork;

namespace PP_ERP.Application.Organization.Product
{
    public class CommandDeleteProductHandler : IRequestHandler<CommandDeleteProduct, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public CommandDeleteProductHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<bool> Handle(CommandDeleteProduct request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Product.GetAsync(
                x => x.PRODUCT_ID == request.PRODUCT_ID && !x.IS_DELETE);

            if (entity == null) return false;

            await ProductHelper.EnsureCanDeleteAsync(_unitOfWork, entity.PRODUCT_ID);

            entity.IS_DELETE = true;
            entity.IS_ACTIVE = false;
            entity.LAST_UPDATE_ID = _currentUser.USER_ID;
            entity.LAST_UPDATE_DATE = DateTime.Now;

            _unitOfWork.Product.Update(entity);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
