using System.Diagnostics.CodeAnalysis;
using PP_ERP.DTO.Purchase;

namespace PP_ERP.DTO.PurchaseRequest
{
    public class PARAM_PURCHASE_REQUEST_DTO
    {
        /// <summary>ใช้เฉพาะเมื่อไม่ได้ตั้งเลขที่อัตโนมัติ แก้ไขภายหลังไม่ได้</summary>
        public string? PURCHASE_REQUEST_NO { get; set; }
        public DateTime PURCHASE_REQUEST_DATE { get; set; } = DateTime.Today;
        public DateTime? REQUIRED_DATE { get; set; }
        public string? REQUESTER_NAME { get; set; }
        public string? DEPARTMENT { get; set; }
        public string? REMARK { get; set; }
        public List<PARAM_PURCHASE_LINE_DTO> LINES { get; set; } = new();

        [SetsRequiredMembers]
        public PARAM_PURCHASE_REQUEST_DTO() { }
    }
}
