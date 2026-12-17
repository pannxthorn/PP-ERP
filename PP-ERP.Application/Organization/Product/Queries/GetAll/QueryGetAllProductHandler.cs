using MediatR;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.DTO.Product;

namespace PP_ERP.Application.Organization.Product
{
    public class QueryGetAllProductHandler : IRequestHandler<QueryGetAllProduct, IEnumerable<RESULT_PRODUCT_DTO>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public QueryGetAllProductHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<RESULT_PRODUCT_DTO>> Handle(QueryGetAllProduct request, CancellationToken cancellationToken)
        {
            var includeInactive = request.INCLUDE_INACTIVE;
            var rows = await _unitOfWork.Product.GetManyAsync(
                x => !x.IS_DELETE && (includeInactive || x.IS_ACTIVE),
                ProductHelper.Projection);

            return rows.OrderBy(x => x.PRODUCT_CODE).ToList();
        }
    }
}
