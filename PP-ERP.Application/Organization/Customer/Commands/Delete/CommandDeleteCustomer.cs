using MediatR;

namespace PP_ERP.Application.Organization.Customer
{
    public class CommandDeleteCustomer : IRequest<bool>
    {
        public int CUSTOMER_ID { get; set; }
    }
}
