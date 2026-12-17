using MediatR;
using PP_ERP.DTO.Product;

namespace PP_ERP.Application.Organization.Product
{
    public class QueryGetProductById : IRequest<RESULT_PRODUCT_DTO?>
    {
        public int PRODUCT_ID { get; set; }
    }
}
