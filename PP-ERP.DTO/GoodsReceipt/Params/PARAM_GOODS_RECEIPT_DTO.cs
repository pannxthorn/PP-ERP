using System.Diagnostics.CodeAnalysis;
using PP_ERP.DTO.Purchase;

namespace PP_ERP.DTO.GoodsReceipt
{
    public class PARAM_GOODS_RECEIPT_DTO
    {
        /// <summary>ใช้เฉพาะเมื่อไม่ได้ตั้งเลขที่อัตโนมัติ แก้ไขภายหลังไม่ได้</summary>
        public string? GOODS_RECEIPT_NO { get; set; }
        public DateTime GOODS_RECEIPT_DATE { get; set; } = DateTime.Today;
        public int VENDOR_ID { get; set; }
        public int? PURCHASE_ORDER_ID { get; set; }
        public string? VENDOR_INVOICE_NO { get; set; }
        public DateTime? VENDOR_INVOICE_DATE { get; set; }
        public string VAT_TYPE { get; set; } = PurchaseVatTypes.Exclude;
        public decimal VAT_RATE { get; set; } = PurchaseVatTypes.DefaultRate;
        public decimal DISCOUNT { get; set; }
        public string? REMARK { get; set; }
        public List<PARAM_PURCHASE_LINE_DTO> LINES { get; set; } = new();

        [SetsRequiredMembers]
        public PARAM_GOODS_RECEIPT_DTO() { }
    }
}
