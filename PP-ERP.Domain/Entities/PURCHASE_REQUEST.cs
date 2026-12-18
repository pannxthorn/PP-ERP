namespace PP_ERP.Domain.Entities
{
    /// <summary>ใบขอซื้อ (PR) หัวเอกสาร</summary>
    public class PURCHASE_REQUEST : IDOCUMENT_STATUS_ENTITY
    {
        public int PURCHASE_REQUEST_ID { get; set; }
        public int COMPANY_ID { get; set; }
        public int BRANCH_ID { get; set; }
        public required string PURCHASE_REQUEST_NO { get; set; }
        public DateTime PURCHASE_REQUEST_DATE { get; set; }
        public DateTime? REQUIRED_DATE { get; set; }
        public string? REQUESTER_NAME { get; set; }
        public string? DEPARTMENT { get; set; }
        public decimal TOTAL_AMOUNT { get; set; }
        public string? REMARK { get; set; }
        public int? DOCUMENT_STATUS_ID { get; set; }
        public string? DOCUMENT_STATUS_CODE { get; set; }
        public string? DOCUMENT_STATUS_NAME { get; set; }
        public string? DOCUMENT_STATUS_REASON { get; set; }
        /// <summary>true = ผู้ใช้กดปิดเอง ระบบจะไม่เปิดกลับอัตโนมัติเมื่อ PO ถูกยกเลิก</summary>
        public bool IS_CLOSED_MANUALLY { get; set; }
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
        public virtual FLEX_ITEM DOCUMENT_STATUS { get; set; }
        public virtual ICollection<PURCHASE_REQUEST_LINE> LINES { get; set; } = new List<PURCHASE_REQUEST_LINE>();
    }
}
