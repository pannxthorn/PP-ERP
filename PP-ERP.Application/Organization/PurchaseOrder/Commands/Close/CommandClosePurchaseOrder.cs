using MediatR;
using PP_ERP.DTO.PurchaseOrder;

namespace PP_ERP.Application.Organization.PurchaseOrder
{
    /// <summary>ปิดใบสั่งซื้อเอง (อนุมัติแล้ว → ปิดแล้ว) เมื่อไม่ต้องรับสินค้าส่วนที่เหลือ</summary>
    public class CommandClosePurchaseOrder : IRequest<RESULT_PURCHASE_ORDER_DTO?>
    {
        public int PURCHASE_ORDER_ID { get; set; }
        public string? REASON { get; set; }
    }
}
