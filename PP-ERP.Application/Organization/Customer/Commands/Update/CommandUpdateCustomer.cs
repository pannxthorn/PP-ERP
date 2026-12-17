using MediatR;
using PP_ERP.DTO.Customer;

namespace PP_ERP.Application.Organization.Customer
{
    public class CommandUpdateCustomer : IRequest<RESULT_CUSTOMER_DTO?>
    {
        public int CUSTOMER_ID { get; set; }
        public required PARAM_CUSTOMER_DTO Data { get; set; }
    }
}
