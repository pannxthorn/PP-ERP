namespace PP_ERP.DTO.Role
{
    public class RESULT_ROLE_DTO
    {
        public int ROLE_ID { get; set; }
        public required string ROLE_CODE { get; set; }
        public required string ROLE_NAME { get; set; }
        public string? DESCRIPTION { get; set; }
        public bool IS_SYSTEM_ADMIN { get; set; }
        public bool IS_ACTIVE { get; set; }
        public bool IS_DELETE { get; set; }
        public int CREATED_BY_ID { get; set; }
        public DateTime CREATED_DATE { get; set; }
        public int LAST_UPDATE_ID { get; set; }
        public DateTime LAST_UPDATE_DATE { get; set; }
        public System.Guid ROW_UN { get; set; }

        public int PERMISSION_COUNT { get; set; }
        public int USER_COUNT { get; set; }

        public List<string> PERMISSION_CODES { get; set; } = new();
        public List<int> USER_IDS { get; set; } = new();
    }
}
