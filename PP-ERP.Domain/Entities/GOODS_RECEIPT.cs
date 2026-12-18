namespace PP_ERP.Domain.Entities
{
    /// <summary>ใบรับสินค้า (GR) หัวเอกสาร</summary>
    public class GOODS_RECEIPT : IDOCUMENT_STATUS_ENTITY
    {
        public int GOODS_RECEIPT_ID { get; set; }
        public int COMPANY_ID { get; set; }
        public int BRANCH_ID { get; set; }
        public required string GOODS_RECEIPT_NO { get; set; }
        public DateTime GOODS_RECEIPT_DATE { get; set; }
        public int VENDOR_ID { get; set; }
        public string? VENDOR_CODE { get; set; }
        public string? VENDOR_FULLNAME { get; set; }
        /// <summary>ใบสั่งซื้อที่ดึงมา (null = รับสินค้าโดยไม่มี PO)</summary>
        public int? PURCHASE_ORDER_ID { get; set; }
        public string? PURCHASE_ORDER_NO { get; set; }
        public string? VENDOR_INVOICE_NO { get; set; }
        public DateTime? VENDOR_INVOICE_DATE { get; set; }
        public string VAT_TYPE { get; set; } = "EXCLUDE";
        public decimal VAT_RATE { get; set; }
        public decimal SUB_TOTAL { get; set; }
        public decimal DISCOUNT { get; set; }
        public decimal PRICE_AFTER_DISCOUNT { get; set; }
        public decimal PRICE_BEFORE_VAT { get; set; }
        public decimal VAT { get; set; }
        public decimal PRICE_AFTER_VAT { get; set; }
        public decimal GRAND_TOTAL { get; set; }
        public string? REMARK { get; set; }
        public int? DOCUMENT_STATUS_ID { get; set; }
        public string? DOCUMENT_STATUS_CODE { get; set; }
        public string? DOCUMENT_STATUS_NAME { get; set; }
        public string? DOCUMENT_STATUS_REASON { get; set; }
        public int? APPROVED_BY_ID { get; set; }
        public DateTime? APPROVED_DATE { get; set; }
        public bool IS_ACTIVE { get; set; }
        public bool IS_DELETE { get; set; }
        public int CREATED_BY_ID { get; set; }
        public DateTime CREATED_DATE { get; set; }
        public int LAST_UPDATE_ID { get; set; }
        public DateTime LAST_UPDATE_DATE { get; set; }
        public Guid ROW_UN { get; set; }

        public virtual COMPANY COMPANY { get; set; }
        public virtual BRANCH BRANCH { get; set; }
        public virtual VENDOR VENDOR { get; set; }
        public virtual PURCHASE_ORDER? PURCHASE_ORDER { get; set; }
        public virtual FLEX_ITEM DOCUMENT_STATUS { get; set; }
        public virtual ICollection<GOODS_RECEIPT_LINE> LINES { get; set; } = new List<GOODS_RECEIPT_LINE>();
    }
}
