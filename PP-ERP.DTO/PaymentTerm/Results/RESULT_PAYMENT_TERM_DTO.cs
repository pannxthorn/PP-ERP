namespace PP_ERP.DTO.PaymentTerm
{
    public class RESULT_PAYMENT_TERM_DTO
    {
        public int PAYMENT_TERM_ID { get; set; }
        public required string PAYMENT_TERM_CODE { get; set; }
        public required string PAYMENT_TERM_NAME { get; set; }
        public int CREDIT_DAYS { get; set; }
        public string? COMMENTS { get; set; }
        public bool IS_ACTIVE { get; set; }
        public bool IS_DELETE { get; set; }
        public int CREATED_BY_ID { get; set; }
        public DateTime CREATED_DATE { get; set; }
        public int LAST_UPDATE_ID { get; set; }
        public DateTime LAST_UPDATE_DATE { get; set; }
        public Guid ROW_UN { get; set; }
    }
}
