namespace PP_ERP.DTO.Purchase
{
    /// <summary>วิธีคิด VAT ของเอกสาร</summary>
    public static class PurchaseVatTypes
    {
        /// <summary>ราคาสินค้ายังไม่รวม VAT (บวก VAT เพิ่ม)</summary>
        public const string Exclude = "EXCLUDE";
        /// <summary>ราคาสินค้ารวม VAT แล้ว (ถอด VAT ออก)</summary>
        public const string Include = "INCLUDE";
        /// <summary>ไม่มี VAT</summary>
        public const string None = "NONE";

        public const decimal DefaultRate = 7m;

        public static readonly IReadOnlyList<string> All = new[] { Exclude, Include, None };

        public static string GetName(string? vatType) => vatType switch
        {
            Exclude => "แยก VAT",
            Include => "รวม VAT",
            None => "ไม่มี VAT",
            _ => vatType ?? "-"
        };

        public static bool IsValid(string? vatType) => vatType != null && All.Contains(vatType);
    }
}
