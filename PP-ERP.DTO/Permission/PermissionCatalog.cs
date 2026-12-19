namespace PP_ERP.DTO.Permission
{
    /// <summary>
    /// รายการสิทธิ์ทั้งหมดในระบบ ใช้ร่วมกันทั้ง API (ตรวจสิทธิ์) และ WEB (หน้าจอกำหนดสิทธิ์)
    /// </summary>
    public static class PermissionCatalog
    {
        public static readonly IReadOnlyList<PERMISSION_MODULE_DTO> Modules = new List<PERMISSION_MODULE_DTO>
        {
            new(PermissionModules.COMPANY, "บริษัท", "องค์กร", PermissionActions.CRUD),
            new(PermissionModules.BRANCH, "สาขา", "องค์กร", PermissionActions.CRUD),
            new(PermissionModules.USER, "ผู้ใช้งาน", "องค์กร", PermissionActions.CRUD),
            new(PermissionModules.ROLE, "บทบาทและสิทธิ์", "องค์กร", PermissionActions.CRUD),

            new(PermissionModules.DOCUMENT_RUNNING, "เลขที่เอกสารอัตโนมัติ", "ตั้งค่า", PermissionActions.VIEW_EDIT),

            new(PermissionModules.VENDOR, "ผู้ขาย", "ข้อมูลหลัก", PermissionActions.CRUD),
            new(PermissionModules.CUSTOMER, "ลูกค้า", "ข้อมูลหลัก", PermissionActions.CRUD),
            new(PermissionModules.PRODUCT, "สินค้า", "ข้อมูลหลัก", PermissionActions.CRUD),
            new(PermissionModules.UOM, "หน่วยนับ", "ข้อมูลหลัก", PermissionActions.CRUD),
            new(PermissionModules.PAYMENT_TERM, "เงื่อนไขการชำระเงิน", "ข้อมูลหลัก", PermissionActions.CRUD),

            new(PermissionModules.PR, "ใบขอซื้อ (PR)", "จัดซื้อ", PermissionActions.DOCUMENT),
            new(PermissionModules.PO, "ใบสั่งซื้อ (PO)", "จัดซื้อ", PermissionActions.DOCUMENT),
            new(PermissionModules.GR, "ใบรับสินค้า (GR)", "จัดซื้อ", PermissionActions.DOCUMENT),

            new(PermissionModules.QUOTATION, "ใบเสนอราคา", "ขาย", PermissionActions.DOCUMENT),
            new(PermissionModules.INVOICE, "ใบแจ้งหนี้", "ขาย", PermissionActions.DOCUMENT),
            new(PermissionModules.RECEIPT, "ใบเสร็จรับเงิน", "ขาย", PermissionActions.DOCUMENT),

            new(PermissionModules.INVENTORY, "สต็อกสินค้า", "คลังสินค้า", PermissionActions.VIEW_ONLY),
            new(PermissionModules.STOCK_ADJUSTMENT, "ใบปรับปรุงสต็อก", "คลังสินค้า", PermissionActions.DOCUMENT),
            new(PermissionModules.REPORT, "รายงาน", "รายงาน", PermissionActions.VIEW_ONLY),
        };

        /// <summary>รวมเป็นรหัสสิทธิ์ เช่น Code("PO", "APPROVE") => "PO.APPROVE"</summary>
        public static string Code(string module, string action) => $"{module}.{action}";

        /// <summary>รหัสสิทธิ์ทั้งหมดที่ถูกต้องในระบบ</summary>
        public static readonly IReadOnlySet<string> AllCodes = Modules
            .SelectMany(m => m.ACTIONS.Select(a => Code(m.MODULE_CODE, a)))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        public static bool IsValid(string code) => AllCodes.Contains(code);
    }
}
