namespace PP_ERP.DTO.DocumentRunning
{
    /// <summary>การตั้งค่าเลขรันของ 1 เมนู (ประเภทเอกสาร / master data) พร้อมรูปแบบทั้งหมด</summary>
    public class RESULT_DOCUMENT_RUNNING_SETTING_DTO
    {
        public string DOCUMENT_TYPE { get; set; } = string.Empty;
        public string DOCUMENT_NAME { get; set; } = string.Empty;
        public string GROUP_NAME { get; set; } = string.Empty;

        /// <summary>GLOBAL (master data) หรือ BRANCH (เอกสาร)</summary>
        public string SCOPE { get; set; } = string.Empty;

        /// <summary>true = มีรูปแบบที่เปิดใช้อย่างน้อย 1 รูปแบบ (สาขาในรูปแบบนั้นจะถูกปิดช่อง Code)</summary>
        public bool IS_AUTO { get; set; }

        public List<RESULT_DOCUMENT_RUNNING_RULE_DTO> RULES { get; set; } = new();

        /// <summary>false = ยังไม่เคยบันทึก ใช้ค่า default</summary>
        public bool IS_CONFIGURED { get; set; }
        public DateTime? LAST_UPDATE_DATE { get; set; }
    }

    /// <summary>1 รูปแบบเลขรัน และสาขาที่ใช้รูปแบบนี้</summary>
    public class RESULT_DOCUMENT_RUNNING_RULE_DTO
    {
        /// <summary>0 = ค่า default ที่ยังไม่ได้บันทึก</summary>
        public int RULE_ID { get; set; }
        public string? PREFIX { get; set; }
        public string FORMAT { get; set; } = string.Empty;
        public int RUNNING_LENGTH { get; set; }
        public string RESET_TYPE { get; set; } = string.Empty;

        /// <summary>true = ใช้กับทุกสาขาที่ไม่ได้อยู่ในรูปแบบอื่น</summary>
        public bool ALL_BRANCHES { get; set; }
        public List<int> BRANCH_IDS { get; set; } = new();

        /// <summary>ชื่อสาขาที่เลือก (คั่นด้วย , ) หรือ "สาขาอื่นทั้งหมด"</summary>
        public string? BRANCH_NAMES { get; set; }

        /// <summary>ตัวอย่างเลขที่ของวันนี้ (เลขรัน 1)</summary>
        public string? SAMPLE_NO { get; set; }
    }
}
