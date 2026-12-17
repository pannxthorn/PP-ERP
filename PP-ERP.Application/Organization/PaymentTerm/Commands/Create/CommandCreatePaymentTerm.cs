using MediatR;
using PP_ERP.DTO.PaymentTerm;

namespace PP_ERP.Application.Organization.PaymentTerm
{
    public class CommandCreatePaymentTerm : IRequest<RESULT_PAYMENT_TERM_DTO>
    {
        public required PARAM_PAYMENT_TERM_DTO Data { get; set; }
    }
}
