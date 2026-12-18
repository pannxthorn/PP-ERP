using PP_ERP.DTO.DocumentRunning;

namespace PP_ERP.DTO.Inventory
{
    /// <summary>ประเภทเอกสารที่ลงสต็อก ใช้ร่วมกันทั้ง API และ WEB (ชื่อ, ลิงก์ไปหน้าเอกสาร)</summary>
    public static class StockDocumentTypes
    {
        public const string GoodsReceipt = DocumentRunningCatalog.GR;
        public const string StockAdjustment = DocumentRunningCatalog.ADJ;
        public const string Invoice = DocumentRunningCatalog.IV;

        public static string Name(string? type) => type switch
        {
            GoodsReceipt => "ใบรับสินค้า",
            StockAdjustment => "ใบปรับปรุงสต็อก",
            Invoice => "ใบแจ้งหนี้",
            _ => type ?? "-"
        };

        /// <summary>URL หน้าเอกสารบน WEB (null = ยังไม่มีหน้า)</summary>
        public static string? Url(string? type, int documentId) => type switch
        {
            GoodsReceipt => $"/goods-receipt/{documentId}",
            StockAdjustment => $"/stock-adjustment/{documentId}",
            _ => null
        };
    }

    /// <summary>ชนิดรายการในใบปรับปรุงสต็อก</summary>
    public static class StockAdjustTypes
    {
        public const string In = "IN";
        public const string Out = "OUT";

        public static bool IsValid(string? value) => value is In or Out;

        public static string Name(string? value) => value switch
        {
            In => "รับเข้า",
            Out => "ตัดออก",
            _ => value ?? "-"
        };
    }
}
