namespace PP_ERP.Domain.Entities
{
    /// <summary>ใบปรับปรุงสต็อก (ADJ): รับเข้า (เช่น ยอดยกมา) / ตัดออก (เช่น ของเสีย ของหาย) อนุมัติแล้วลงสต็อก</summary>
    public class STOCK_ADJUSTMENT : IDOCUMENT_STATUS_ENTITY
    {
        public int STOCK_ADJUSTMENT_ID { get; set; }
        public int COMPANY_ID { get; set; }
        public int BRANCH_ID { get; set; }
        public required string STOCK_ADJUSTMENT_NO { get; set; }
        public DateTime STOCK_ADJUSTMENT_DATE { get; set; }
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
        public virtual FLEX_ITEM DOCUMENT_STATUS { get; set; }
        public virtual ICollection<STOCK_ADJUSTMENT_LINE> LINES { get; set; } = new List<STOCK_ADJUSTMENT_LINE>();
    }
}
