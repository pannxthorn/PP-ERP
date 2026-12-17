using System.Diagnostics.CodeAnalysis;

namespace PP_ERP.DTO.DocumentRunning
{
    public class PARAM_DOCUMENT_RUNNING_SETTING_DTO
    {
        public bool IS_AUTO { get; set; }
        public bool ALL_BRANCHES { get; set; } = true;
        public List<int> BRANCH_IDS { get; set; } = new();
        public string? PREFIX { get; set; }
        public required string FORMAT { get; set; } = string.Empty;
        public int RUNNING_LENGTH { get; set; } = 4;
        public required string RESET_TYPE { get; set; } = DocumentRunningResetTypes.Monthly;

        [SetsRequiredMembers]
        public PARAM_DOCUMENT_RUNNING_SETTING_DTO() { }
    }
}
