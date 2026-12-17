using System.Diagnostics.CodeAnalysis;

namespace PP_ERP.DTO.Role
{
    public class PARAM_ROLE_DTO
    {
        public int ROLE_ID { get; set; }
        public required string ROLE_CODE { get; set; }
        public required string ROLE_NAME { get; set; }
        public string? DESCRIPTION { get; set; }
        public bool IS_SYSTEM_ADMIN { get; set; }
        public bool IS_ACTIVE { get; set; }
        public bool IS_DELETE { get; set; }

        /// <summary>รหัสสิทธิ์ที่ role นี้ได้รับ เช่น "PO.VIEW", "PO.APPROVE"</summary>
        public List<string> PERMISSION_CODES { get; set; } = new();

        /// <summary>USER_ID ของผู้ใช้ที่อยู่ใน role นี้</summary>
        public List<int> USER_IDS { get; set; } = new();

        [SetsRequiredMembers]
        public PARAM_ROLE_DTO()
        {
            ROLE_CODE = string.Empty;
            ROLE_NAME = string.Empty;
        }
    }
}
