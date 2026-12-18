namespace PP_ERP.DTO.DocumentRunning
{
    /// <summary>
    /// ขอบเขตของเลขรัน: GLOBAL = รหัส master data ใช้ร่วมทั้งระบบ, BRANCH = เลขที่เอกสารแยกตามบริษัท/สาขา
    /// </summary>
    public static class DocumentRunningScopes
    {
        public const string Global = "GLOBAL";
        public const string Branch = "BRANCH";
    }

    /// <summary>
    /// รอบการรีเซ็ตเลขรัน
    /// </summary>
    public static class DocumentRunningResetTypes
    {
        public const string Monthly = "MONTHLY";
        public const string Yearly = "YEARLY";
        public const string Never = "NEVER";

        public static readonly IReadOnlyList<string> All = new[] { Monthly, Yearly, Never };

        public static string GetName(string resetType) => resetType switch
        {
            Monthly => "รายเดือน",
            Yearly => "รายปี",
            Never => "ไม่รีเซ็ต",
            _ => resetType
        };
    }

    /// <summary>
    /// ประเภทเอกสาร / master data ที่ตั้งค่าเลขรันได้ พร้อมค่า default
    /// ใช้ร่วมกันทั้ง API และ WEB (หน้าตั้งค่า + หน้า Info ที่ต้องปิดช่อง Code)
    /// </summary>
    public static class DocumentRunningCatalog
    {
        // Master Data
        public const string VENDOR = "VENDOR";
        public const string CUSTOMER = "CUSTOMER";
        public const string PRODUCT = "PRODUCT";
        public const string UOM = "UOM";
        public const string PAYMENT_TERM = "PAYMENT_TERM";

        // Documents (ตรงกับ Application.Common.DocumentTypes)
        public const string PR = "PR";
        public const string PO = "PO";
        public const string GR = "GR";
        public const string QT = "QT";
        public const string IV = "IV";
        public const string RC = "RC";
        public const string ADJ = "ADJ";

        public const string DefaultDocumentFormat = "{PREFIX}{YY}{MM}-{RUNNING}";
        public const string DefaultMasterFormat = "{PREFIX}{RUNNING}";

        public static readonly IReadOnlyList<DOCUMENT_RUNNING_TYPE_DTO> Types = new List<DOCUMENT_RUNNING_TYPE_DTO>
        {
            Master(VENDOR, "ผู้ขาย (Vendor)", "V"),
            Master(CUSTOMER, "ลูกค้า (Customer)", "C"),
            Master(PRODUCT, "สินค้า (Product)", "P"),
            Master(UOM, "หน่วยนับ (UOM)", "U"),
            Master(PAYMENT_TERM, "เงื่อนไขการชำระเงิน (Payment Term)", "PT"),

            Document(PR, "ใบขอซื้อ (PR)", "Purchase"),
            Document(PO, "ใบสั่งซื้อ (PO)", "Purchase"),
            Document(GR, "ใบรับสินค้า (GR)", "Purchase"),
            Document(QT, "ใบเสนอราคา (QT)", "Sales"),
            Document(IV, "ใบแจ้งหนี้ (IV)", "Sales"),
            Document(RC, "ใบเสร็จรับเงิน (RC)", "Sales"),
            Document(ADJ, "ใบปรับปรุงสต็อก (ADJ)", "Inventory"),
        };

        public static DOCUMENT_RUNNING_TYPE_DTO? Find(string? documentType) =>
            string.IsNullOrWhiteSpace(documentType)
                ? null
                : Types.FirstOrDefault(x => string.Equals(x.DOCUMENT_TYPE, documentType.Trim(), StringComparison.OrdinalIgnoreCase));

        // Master data: เดิมพิมพ์รหัสเอง จึงปิด auto ไว้ก่อน
        private static DOCUMENT_RUNNING_TYPE_DTO Master(string type, string name, string prefix) => new()
        {
            DOCUMENT_TYPE = type,
            DOCUMENT_NAME = name,
            GROUP_NAME = "Master Data",
            SCOPE = DocumentRunningScopes.Global,
            DEFAULT_IS_AUTO = false,
            DEFAULT_PREFIX = prefix,
            DEFAULT_FORMAT = DefaultMasterFormat,
            DEFAULT_RUNNING_LENGTH = 5,
            DEFAULT_RESET_TYPE = DocumentRunningResetTypes.Never
        };

        private static DOCUMENT_RUNNING_TYPE_DTO Document(string type, string name, string group) => new()
        {
            DOCUMENT_TYPE = type,
            DOCUMENT_NAME = name,
            GROUP_NAME = group,
            SCOPE = DocumentRunningScopes.Branch,
            DEFAULT_IS_AUTO = true,
            DEFAULT_PREFIX = type,
            DEFAULT_FORMAT = DefaultDocumentFormat,
            DEFAULT_RUNNING_LENGTH = 4,
            DEFAULT_RESET_TYPE = DocumentRunningResetTypes.Monthly
        };
    }

    public class DOCUMENT_RUNNING_TYPE_DTO
    {
        public string DOCUMENT_TYPE { get; set; } = string.Empty;
        public string DOCUMENT_NAME { get; set; } = string.Empty;
        public string GROUP_NAME { get; set; } = string.Empty;
        public string SCOPE { get; set; } = DocumentRunningScopes.Branch;
        public bool DEFAULT_IS_AUTO { get; set; }
        public string? DEFAULT_PREFIX { get; set; }
        public string DEFAULT_FORMAT { get; set; } = string.Empty;
        public int DEFAULT_RUNNING_LENGTH { get; set; }
        public string DEFAULT_RESET_TYPE { get; set; } = DocumentRunningResetTypes.Monthly;
    }
}
