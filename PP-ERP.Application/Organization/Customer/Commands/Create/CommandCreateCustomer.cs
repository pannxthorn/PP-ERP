using MediatR;
using PP_ERP.DTO.Customer;

namespace PP_ERP.Application.Organization.Customer
{
    public class CommandCreateCustomer : IRequest<RESULT_CUSTOMER_DTO>
    {
        public required PARAM_CUSTOMER_DTO Data { get; set; }
    }
}
