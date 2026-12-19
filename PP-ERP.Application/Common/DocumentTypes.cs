using PP_ERP.DTO.DocumentRunning;

namespace PP_ERP.Application.Common
{
    /// <summary>
    /// รหัสประเภทเอกสาร / master data ใช้เป็น key ของ DOCUMENT_RUNNING และ DOCUMENT_RUNNING_SETTING
    /// รายชื่อและค่า default อยู่ที่ <see cref="DocumentRunningCatalog"/>
    /// </summary>
    public static class DocumentTypes
    {
        public const string PurchaseRequest = DocumentRunningCatalog.PR;
        public const string PurchaseOrder = DocumentRunningCatalog.PO;
        public const string GoodsReceipt = DocumentRunningCatalog.GR;
        public const string Quotation = DocumentRunningCatalog.QT;
        public const string Invoice = DocumentRunningCatalog.IV;
        public const string Receipt = DocumentRunningCatalog.RC;
        public const string StockAdjustment = DocumentRunningCatalog.ADJ;

        // Master data codes
        public const string Vendor = DocumentRunningCatalog.VENDOR;
        public const string Customer = DocumentRunningCatalog.CUSTOMER;
        public const string Product = DocumentRunningCatalog.PRODUCT;
        public const string Uom = DocumentRunningCatalog.UOM;
        public const string PaymentTerm = DocumentRunningCatalog.PAYMENT_TERM;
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
