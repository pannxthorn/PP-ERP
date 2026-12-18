using MediatR;
using PP_ERP.DTO.PurchaseRequest;

namespace PP_ERP.Application.Organization.PurchaseRequest
{
    /// <summary>ปิดใบขอซื้อเอง (อนุมัติแล้ว → ปิดแล้ว) เมื่อไม่ต้องการสั่งซื้อส่วนที่เหลือ</summary>
    public class CommandClosePurchaseRequest : IRequest<RESULT_PURCHASE_REQUEST_DTO?>
    {
        public int PURCHASE_REQUEST_ID { get; set; }
        public string? REASON { get; set; }
    }
}
