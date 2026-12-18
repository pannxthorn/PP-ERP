namespace PP_ERP.DTO.Permission
{
    /// <summary>
    /// รหัสเมนู/โมดูลที่ใช้ประกอบเป็นรหัสสิทธิ์ {MODULE}.{ACTION}
    /// เพิ่มโมดูลใหม่ที่นี่ แล้วลงทะเบียนใน <see cref="PermissionCatalog"/>
    /// </summary>
    public static class PermissionModules
    {
        // Organization
        public const string COMPANY = "COMPANY";
        public const string BRANCH = "BRANCH";
        public const string USER = "USER";
        public const string ROLE = "ROLE";

        // Setting
        public const string DOCUMENT_RUNNING = "DOCUMENT_RUNNING";

        // Master Data
        public const string VENDOR = "VENDOR";
        public const string CUSTOMER = "CUSTOMER";
        public const string PRODUCT = "PRODUCT";
        public const string UOM = "UOM";
        public const string PAYMENT_TERM = "PAYMENT_TERM";

        // Purchase
        public const string PR = "PR";
        public const string PO = "PO";
        public const string GR = "GR";

        // Sales
        public const string QUOTATION = "QUOTATION";
        public const string INVOICE = "INVOICE";
        public const string RECEIPT = "RECEIPT";

        // Inventory & Report
        public const string INVENTORY = "INVENTORY";
        public const string STOCK_ADJUSTMENT = "STOCK_ADJUSTMENT";
        public const string REPORT = "REPORT";
    }
}
