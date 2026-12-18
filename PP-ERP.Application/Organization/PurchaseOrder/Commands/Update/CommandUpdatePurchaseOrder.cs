using MediatR;
using PP_ERP.DTO.PurchaseOrder;

namespace PP_ERP.Application.Organization.PurchaseOrder
{
    /// <summary>แก้ไขใบสั่งซื้อ (เฉพาะฉบับร่าง) เลขที่เอกสารแก้ไม่ได้</summary>
    public class CommandUpdatePurchaseOrder : IRequest<RESULT_PURCHASE_ORDER_DTO?>
    {
        public int PURCHASE_ORDER_ID { get; set; }
        public required PARAM_PURCHASE_ORDER_DTO Data { get; set; }
    }
}
