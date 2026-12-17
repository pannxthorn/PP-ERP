using System.Diagnostics.CodeAnalysis;

namespace PP_ERP.DTO.PaymentTerm
{
    public class PARAM_PAYMENT_TERM_DTO
    {
        public int PAYMENT_TERM_ID { get; set; }
        public required string PAYMENT_TERM_CODE { get; set; } = string.Empty;
        public required string PAYMENT_TERM_NAME { get; set; } = string.Empty;
        public int CREDIT_DAYS { get; set; }
        public string? COMMENTS { get; set; }
        public bool IS_ACTIVE { get; set; } = true;

        [SetsRequiredMembers]
        public PARAM_PAYMENT_TERM_DTO() { }
    }
}
