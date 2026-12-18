using System.Diagnostics.CodeAnalysis;
using PP_ERP.DTO.Purchase;

namespace PP_ERP.DTO.PurchaseOrder
{
    public class PARAM_PURCHASE_ORDER_DTO
    {
        /// <summary>ใช้เฉพาะเมื่อไม่ได้ตั้งเลขที่อัตโนมัติ แก้ไขภายหลังไม่ได้</summary>
        public string? PURCHASE_ORDER_NO { get; set; }
        public DateTime PURCHASE_ORDER_DATE { get; set; } = DateTime.Today;
        public DateTime? DELIVERY_DATE { get; set; }
        public int VENDOR_ID { get; set; }
        public int? PURCHASE_REQUEST_ID { get; set; }
        public int? PAYMENT_TERM_ID { get; set; }
        public int CREDIT_DAYS { get; set; }
        public string? REFERENCE_NO { get; set; }
        public string VAT_TYPE { get; set; } = PurchaseVatTypes.Exclude;
        public decimal VAT_RATE { get; set; } = PurchaseVatTypes.DefaultRate;
        /// <summary>ส่วนลดท้ายบิล (จำนวนเงิน)</summary>
        public decimal DISCOUNT { get; set; }
        public string? REMARK { get; set; }
        public List<PARAM_PURCHASE_LINE_DTO> LINES { get; set; } = new();

        [SetsRequiredMembers]
        public PARAM_PURCHASE_ORDER_DTO() { }
    }
}
