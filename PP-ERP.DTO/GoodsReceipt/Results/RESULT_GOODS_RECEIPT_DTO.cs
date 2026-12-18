using PP_ERP.DTO.Purchase;

namespace PP_ERP.DTO.GoodsReceipt
{
    public class RESULT_GOODS_RECEIPT_DTO : RESULT_DOCUMENT_BASE_DTO
    {
        public int GOODS_RECEIPT_ID { get; set; }
        public string GOODS_RECEIPT_NO { get; set; } = string.Empty;
        public DateTime GOODS_RECEIPT_DATE { get; set; }
        public int VENDOR_ID { get; set; }
        public string? VENDOR_CODE { get; set; }
        public string? VENDOR_FULLNAME { get; set; }
        public int? PURCHASE_ORDER_ID { get; set; }
        public string? PURCHASE_ORDER_NO { get; set; }
        public string? VENDOR_INVOICE_NO { get; set; }
        public DateTime? VENDOR_INVOICE_DATE { get; set; }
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
