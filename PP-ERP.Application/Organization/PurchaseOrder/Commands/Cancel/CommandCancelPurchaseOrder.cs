using MediatR;
using PP_ERP.DTO.PurchaseOrder;

namespace PP_ERP.Application.Organization.PurchaseOrder
{
    /// <summary>ยกเลิกใบสั่งซื้อ (ฉบับร่าง/อนุมัติแล้ว) ทำไม่ได้ถ้ามีใบรับสินค้าที่ยังไม่ยกเลิกอ้างอิงอยู่ จำนวนในใบขอซื้อจะคืนกลับ</summary>
    public class CommandCancelPurchaseOrder : IRequest<RESULT_PURCHASE_ORDER_DTO?>
    {
        public int PURCHASE_ORDER_ID { get; set; }
        public string? REASON { get; set; }
    }
}
