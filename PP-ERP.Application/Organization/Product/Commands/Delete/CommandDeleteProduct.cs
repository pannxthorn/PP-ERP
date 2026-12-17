using MediatR;

namespace PP_ERP.Application.Organization.Product
{
    public class CommandDeleteProduct : IRequest<bool>
    {
        public int PRODUCT_ID { get; set; }
    }
}
