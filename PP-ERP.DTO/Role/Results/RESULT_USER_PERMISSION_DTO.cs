namespace PP_ERP.DTO.Role
{
    /// <summary>
    /// สิทธิ์ที่ผู้ใช้ได้รับจริง (รวมจากทุก role ที่ active)
    /// </summary>
    public class RESULT_USER_PERMISSION_DTO
    {
        public int USER_ID { get; set; }
        public bool IS_SYSTEM_ADMIN { get; set; }
        public List<string> ROLE_CODES { get; set; } = new();
        public List<string> PERMISSION_CODES { get; set; } = new();

        public bool Has(string permissionCode) =>
            IS_SYSTEM_ADMIN || PERMISSION_CODES.Contains(permissionCode, StringComparer.OrdinalIgnoreCase);

        public bool Has(string module, string action) => Has($"{module}.{action}");
    }
}
