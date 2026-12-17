namespace PP_ERP.DTO.Permission
{
    /// <summary>
    /// การกระทำมาตรฐานที่ใช้ประกอบเป็นรหัสสิทธิ์ {MODULE}.{ACTION}
    /// </summary>
    public static class PermissionActions
    {
        public const string VIEW = "VIEW";
        public const string CREATE = "CREATE";
        public const string EDIT = "EDIT";
        public const string DELETE = "DELETE";
        public const string APPROVE = "APPROVE";
        public const string CANCEL = "CANCEL";

        public static readonly IReadOnlyList<string> CRUD = new[] { VIEW, CREATE, EDIT, DELETE };
        public static readonly IReadOnlyList<string> DOCUMENT = new[] { VIEW, CREATE, EDIT, DELETE, APPROVE, CANCEL };
        public static readonly IReadOnlyList<string> VIEW_ONLY = new[] { VIEW };
        public static readonly IReadOnlyList<string> VIEW_EDIT = new[] { VIEW, EDIT };

        public static string GetName(string action) => action switch
        {
            VIEW => "ดู",
            CREATE => "เพิ่ม",
            EDIT => "แก้ไข",
            DELETE => "ลบ",
            APPROVE => "อนุมัติ",
            CANCEL => "ยกเลิก",
            _ => action
        };
    }
}
