using MediatR;
using PP_ERP.DTO.Product;

namespace PP_ERP.Application.Organization.Product
{
    public class CommandCreateProduct : IRequest<RESULT_PRODUCT_DTO>
    {
        public required PARAM_PRODUCT_DTO Data { get; set; }
    }
}
