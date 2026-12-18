namespace PP_ERP.DTO.Purchase
{
    /// <summary>ฟิลด์ร่วมของหัวเอกสาร (บริษัท/สาขา สถานะ การอนุมัติ และ audit)</summary>
    public abstract class RESULT_DOCUMENT_BASE_DTO
    {
        public int COMPANY_ID { get; set; }
        public int BRANCH_ID { get; set; }
        public string? BRANCH_NAME { get; set; }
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

        public List<RESULT_PURCHASE_LINE_DTO> LINES { get; set; } = new();
    }
}
