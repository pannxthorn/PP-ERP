namespace PP_ERP.Domain.Entities
{
    public class ROLE
    {
        public int ROLE_ID { get; set; }
        public required string ROLE_CODE { get; set; }
        public required string ROLE_NAME { get; set; }
        public string? DESCRIPTION { get; set; }

        /// <summary>
        /// Role ที่มีสิทธิ์ทุกอย่างโดยไม่ต้องกำหนด permission ทีละรายการ
        /// </summary>
        public bool IS_SYSTEM_ADMIN { get; set; }

        public bool IS_ACTIVE { get; set; }
        public bool IS_DELETE { get; set; }
        public int CREATED_BY_ID { get; set; }
        public DateTime CREATED_DATE { get; set; }
        public int LAST_UPDATE_ID { get; set; }
        public DateTime LAST_UPDATE_DATE { get; set; }
        public System.Guid ROW_UN { get; set; }

        public virtual ICollection<ROLE_PERMISSION> ROLE_PERMISSIONS { get; set; } = new List<ROLE_PERMISSION>();
        public virtual ICollection<USER_ROLE> USER_ROLES { get; set; } = new List<USER_ROLE>();
    }
}
