using MediatR;
using PP_ERP.DTO.Product;

namespace PP_ERP.Application.Organization.Product
{
    public class CommandUpdateProduct : IRequest<RESULT_PRODUCT_DTO?>
    {
        public int PRODUCT_ID { get; set; }
        public required PARAM_PRODUCT_DTO Data { get; set; }
    }
}
