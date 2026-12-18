using MediatR;

namespace PP_ERP.Application.Organization.PurchaseOrder
{
    /// <summary>ลบใบสั่งซื้อ (soft delete เฉพาะฉบับร่าง) เอกสารที่อนุมัติแล้วให้ใช้ยกเลิกแทน</summary>
    public class CommandDeletePurchaseOrder : IRequest<bool>
    {
        public int PURCHASE_ORDER_ID { get; set; }
    }
}
