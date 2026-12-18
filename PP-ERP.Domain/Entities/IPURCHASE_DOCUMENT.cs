namespace PP_ERP.Domain.Entities
{
    /// <summary>หัวเอกสารที่มีสถานะ (FLEX DOCUMENT_STATUS) ใช้ร่วมกันใน PR / PO / GR</summary>
    public interface IDOCUMENT_STATUS_ENTITY
    {
        int? DOCUMENT_STATUS_ID { get; set; }
        string? DOCUMENT_STATUS_CODE { get; set; }
        string? DOCUMENT_STATUS_NAME { get; set; }
        string? DOCUMENT_STATUS_REASON { get; set; }
        int? APPROVED_BY_ID { get; set; }
        DateTime? APPROVED_DATE { get; set; }
        int LAST_UPDATE_ID { get; set; }
        DateTime LAST_UPDATE_DATE { get; set; }
    }

    /// <summary>รายการสินค้าในเอกสารซื้อ (PR / PO / GR)</summary>
    public interface IPURCHASE_LINE_ENTITY
    {
        int LINE_NO { get; set; }
        int PRODUCT_ID { get; set; }
        string? PRODUCT_CODE { get; set; }
        string? PRODUCT_NAME { get; set; }
        int UOM_ID { get; set; }
        string? UOM_NAME { get; set; }
        decimal QTY { get; set; }
        decimal UNIT_PRICE { get; set; }
        decimal AMOUNT { get; set; }
        string? REMARK { get; set; }
        bool IS_ACTIVE { get; set; }
        bool IS_DELETE { get; set; }
        int CREATED_BY_ID { get; set; }
        DateTime CREATED_DATE { get; set; }
        int LAST_UPDATE_ID { get; set; }
        DateTime LAST_UPDATE_DATE { get; set; }
        Guid ROW_UN { get; set; }
    }
}
