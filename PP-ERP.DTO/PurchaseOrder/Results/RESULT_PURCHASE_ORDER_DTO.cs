using PP_ERP.DTO.Purchase;

namespace PP_ERP.DTO.PurchaseOrder
{
    public class RESULT_PURCHASE_ORDER_DTO : RESULT_DOCUMENT_BASE_DTO
    {
        public int PURCHASE_ORDER_ID { get; set; }
        public string PURCHASE_ORDER_NO { get; set; } = string.Empty;
        public DateTime PURCHASE_ORDER_DATE { get; set; }
        public DateTime? DELIVERY_DATE { get; set; }
        public int VENDOR_ID { get; set; }
        public string? VENDOR_CODE { get; set; }
        public string? VENDOR_FULLNAME { get; set; }
        public int? PURCHASE_REQUEST_ID { get; set; }
        public string? PURCHASE_REQUEST_NO { get; set; }
        public int? PAYMENT_TERM_ID { get; set; }
        public string? PAYMENT_TERM_NAME { get; set; }
        public int CREDIT_DAYS { get; set; }
        public string? REFERENCE_NO { get; set; }
        public string VAT_TYPE { get; set; } = PurchaseVatTypes.Exclude;
        public decimal VAT_RATE { get; set; }
        public decimal SUB_TOTAL { get; set; }
        public decimal DISCOUNT { get; set; }
        public decimal PRICE_AFTER_DISCOUNT { get; set; }
        public decimal PRICE_BEFORE_VAT { get; set; }
        public decimal VAT { get; set; }
        public decimal PRICE_AFTER_VAT { get; set; }
        public decimal GRAND_TOTAL { get; set; }
    }
}
