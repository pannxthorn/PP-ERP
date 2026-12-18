using MediatR;
using PP_ERP.DTO.PurchaseOrder;

namespace PP_ERP.Application.Organization.PurchaseOrder
{
    /// <summary>อนุมัติใบสั่งซื้อ: ฉบับร่าง → อนุมัติแล้ว (จากนั้นดึงไปรับสินค้าได้)</summary>
    public class CommandApprovePurchaseOrder : IRequest<RESULT_PURCHASE_ORDER_DTO?>
    {
        public int PURCHASE_ORDER_ID { get; set; }
    }
}
