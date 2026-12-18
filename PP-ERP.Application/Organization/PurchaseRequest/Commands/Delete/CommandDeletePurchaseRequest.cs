using MediatR;

namespace PP_ERP.Application.Organization.PurchaseRequest
{
    /// <summary>ลบใบขอซื้อ (soft delete เฉพาะฉบับร่าง) เอกสารที่อนุมัติแล้วให้ใช้ยกเลิกแทน</summary>
    public class CommandDeletePurchaseRequest : IRequest<bool>
    {
        public int PURCHASE_REQUEST_ID { get; set; }
    }
}
