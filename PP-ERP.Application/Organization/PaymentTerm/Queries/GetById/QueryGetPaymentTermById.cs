using MediatR;
using PP_ERP.DTO.PaymentTerm;

namespace PP_ERP.Application.Organization.PaymentTerm
{
    public class QueryGetPaymentTermById : IRequest<RESULT_PAYMENT_TERM_DTO?>
    {
        public int PAYMENT_TERM_ID { get; set; }
    }
}
