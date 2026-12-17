namespace PP_ERP.DTO.DocumentRunning
{
    public class RESULT_DOCUMENT_RUNNING_SETTING_DTO
    {
        public string DOCUMENT_TYPE { get; set; } = string.Empty;
        public string DOCUMENT_NAME { get; set; } = string.Empty;
        public string GROUP_NAME { get; set; } = string.Empty;

        /// <summary>GLOBAL (master data) หรือ BRANCH (เอกสาร)</summary>
        public string SCOPE { get; set; } = string.Empty;

        /// <summary>true = ระบบสร้างรหัส/เลขที่ให้ และปิดช่อง Code ในหน้าจอ</summary>
        public bool IS_AUTO { get; set; }

        /// <summary>true = ใช้เลขอัตโนมัติทุกสาขา, false = เฉพาะ BRANCH_IDS</summary>
        public bool ALL_BRANCHES { get; set; } = true;
        public List<int> BRANCH_IDS { get; set; } = new();

        /// <summary>ชื่อสาขาที่เลือก (คั่นด้วย , ) สำหรับแสดงในตาราง</summary>
        public string? BRANCH_NAMES { get; set; }
        public string? PREFIX { get; set; }
        public string FORMAT { get; set; } = string.Empty;
        public int RUNNING_LENGTH { get; set; }
        public string RESET_TYPE { get; set; } = string.Empty;

        /// <summary>ตัวอย่างเลขที่ของวันนี้ (เลขรัน 1)</summary>
        public string? SAMPLE_NO { get; set; }

        /// <summary>false = ยังไม่เคยบันทึก ใช้ค่า default</summary>
        public bool IS_CONFIGURED { get; set; }
        public DateTime? LAST_UPDATE_DATE { get; set; }
    }
}
