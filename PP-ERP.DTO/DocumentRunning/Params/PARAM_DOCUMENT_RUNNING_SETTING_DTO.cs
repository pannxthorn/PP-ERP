using System.Diagnostics.CodeAnalysis;

namespace PP_ERP.DTO.DocumentRunning
{
    /// <summary>บันทึกการตั้งค่าของ 1 เมนู: แทนที่รายการรูปแบบทั้งหมดด้วย RULES</summary>
    public class PARAM_DOCUMENT_RUNNING_SETTING_DTO
    {
        /// <summary>false = ปิดเลขอัตโนมัติทั้งเมนู (เก็บรูปแบบไว้ เปิดกลับได้)</summary>
        public bool IS_AUTO { get; set; }
        public List<PARAM_DOCUMENT_RUNNING_RULE_DTO> RULES { get; set; } = new();
    }

    public class PARAM_DOCUMENT_RUNNING_RULE_DTO
    {
        /// <summary>0 = รูปแบบใหม่</summary>
        public int RULE_ID { get; set; }
        public string? PREFIX { get; set; }
        public required string FORMAT { get; set; } = string.Empty;
        public int RUNNING_LENGTH { get; set; } = 4;
        public required string RESET_TYPE { get; set; } = DocumentRunningResetTypes.Monthly;
        public bool ALL_BRANCHES { get; set; }
        public List<int> BRANCH_IDS { get; set; } = new();

        [SetsRequiredMembers]
        public PARAM_DOCUMENT_RUNNING_RULE_DTO() { }
    }
}
