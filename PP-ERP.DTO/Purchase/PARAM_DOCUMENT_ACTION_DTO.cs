using System.Diagnostics.CodeAnalysis;

namespace PP_ERP.DTO.Purchase
{
    /// <summary>เหตุผลประกอบการยกเลิก / ปิดเอกสาร</summary>
    public class PARAM_DOCUMENT_ACTION_DTO
    {
        public string? REASON { get; set; }

        [SetsRequiredMembers]
        public PARAM_DOCUMENT_ACTION_DTO() { }
    }
}
