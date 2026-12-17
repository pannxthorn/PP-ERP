namespace PP_ERP.API.Authorization
{
    public class PermissionOptions
    {
        public const string SectionName = "Permission";

        /// <summary>
        /// false = ข้ามการตรวจสิทธิ์ทั้งหมด (ใช้ระหว่างที่ยังไม่มีระบบ login/JWT)
        /// true  = endpoint ที่มี [RequirePermission] ต้อง login และมีสิทธิ์ตามที่กำหนด
        /// </summary>
        public bool Enforce { get; set; } = false;
    }
}
