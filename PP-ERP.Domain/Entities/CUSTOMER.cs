namespace PP_ERP.Domain.Entities
{
    public class CUSTOMER
    {
        public int CUSTOMER_ID { get; set; }
        public string? CUSTOMER_CODE { get; set; }
        public string? CUSTOMER_NAME { get; set; }
        public string? CUSTOMER_NAME_ENG { get; set; }
        public string? CUSTOMER_FULLNAME { get; set; }
        public string? CUSTOMER_FULLNAME_ENG { get; set; }
        public int? TITLE_ID { get; set; }
        public string? TAX_NO { get; set; }
        public string? TAX_BRANCH_NO { get; set; }
        public string? CONTACT_NAME { get; set; }
        public string? PHONE { get; set; }
        public string? EMAIL { get; set; }
        public string? ADDRESS { get; set; }
        public int? PAYMENT_TERM_ID { get; set; }
        public decimal CREDIT_LIMIT { get; set; }
        public string? COMMENTS { get; set; }
        public bool IS_ACTIVE { get; set; }
        public bool IS_DELETE { get; set; }
        public int CREATED_BY_ID { get; set; }
        public DateTime CREATED_DATE { get; set; }
        public int LAST_UPDATE_ID { get; set; }
        public DateTime LAST_UPDATE_DATE { get; set; }
        public Guid ROW_UN { get; set; }

        public virtual FLEX_ITEM TITLE { get; set; }
        public virtual PAYMENT_TERM PAYMENT_TERM { get; set; }
    }
}
