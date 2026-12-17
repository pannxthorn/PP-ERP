namespace PP_ERP.Application.Common
{
    /// <summary>
    /// รหัสประเภทเอกสาร ใช้เป็น key ของ DOCUMENT_RUNNING
    /// </summary>
    public static class DocumentTypes
    {
        public const string PurchaseRequest = "PR";
        public const string PurchaseOrder = "PO";
        public const string GoodsReceipt = "GR";
        public const string Quotation = "QT";
        public const string Invoice = "IV";
        public const string Receipt = "RC";
    }

    /// <summary>
    /// รอบการรีเซ็ตเลขรัน
    /// </summary>
    public static class DocumentRunningResetTypes
    {
        public const string Monthly = "MONTHLY";
        public const string Yearly = "YEARLY";
        public const string Never = "NEVER";
    }

    /// <summary>
    /// FLEX_CODE / FLEX_ITEM_CODE ของสถานะเอกสาร (seed ไว้ใน migration AddDocumentRunning)
    /// </summary>
    public static class DocumentStatus
    {
        public const string FlexCode = "DOCUMENT_STATUS";

        public const string Draft = "DRAFT";
        public const string Approved = "APPROVED";
        public const string Closed = "CLOSED";
        public const string Cancelled = "CANCELLED";
    }
}
