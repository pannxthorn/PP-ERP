using System.Diagnostics.CodeAnalysis;

namespace PP_ERP.DTO.Vendor
{
    public class PARAM_VENDOR_DTO
    {
        public int VENDOR_ID { get; set; }
        public string? VENDOR_CODE { get; set; }
        public string? VENDOR_NAME { get; set; }
        public string? VENDOR_NAME_ENG { get; set; }
        public string? VENDOR_FULLNAME { get; set; }
        public string? VENDOR_FULLNAME_ENG { get; set; }
        public int? TITLE_ID { get; set; }
        public string? TAX_NO { get; set; }
        public string? TAX_BRANCH_NO { get; set; }
        public string? CONTACT_NAME { get; set; }
        public string? PHONE { get; set; }
        public string? EMAIL { get; set; }
        public string? ADDRESS { get; set; }
        public int? PAYMENT_TERM_ID { get; set; }
        public string? COMMENTS { get; set; }
        public bool IS_ACTIVE { get; set; } = true;

        [SetsRequiredMembers]
        public PARAM_VENDOR_DTO() { }
    }
}
