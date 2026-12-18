using MediatR;
using PP_ERP.DTO.PurchaseRequest;

namespace PP_ERP.Application.Organization.PurchaseRequest
{
    /// <summary>ยกเลิกใบขอซื้อ (ฉบับร่าง/อนุมัติแล้ว) ทำไม่ได้ถ้ามีใบสั่งซื้อที่ยังไม่ยกเลิกอ้างอิงอยู่</summary>
    public class CommandCancelPurchaseRequest : IRequest<RESULT_PURCHASE_REQUEST_DTO?>
    {
        public int PURCHASE_REQUEST_ID { get; set; }
        public string? REASON { get; set; }
    }
}
