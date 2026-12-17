using MediatR;

namespace PP_ERP.Application.Organization.PaymentTerm
{
    public class CommandDeletePaymentTerm : IRequest<bool>
    {
        public int PAYMENT_TERM_ID { get; set; }
    }
}
