using MediatR;
using PP_ERP.DTO.PurchaseRequest;

namespace PP_ERP.Application.Organization.PurchaseRequest
{
    /// <summary>อนุมัติใบขอซื้อ: ฉบับร่าง → อนุมัติแล้ว (จากนั้นดึงไปเปิดใบสั่งซื้อได้)</summary>
    public class CommandApprovePurchaseRequest : IRequest<RESULT_PURCHASE_REQUEST_DTO?>
    {
        public int PURCHASE_REQUEST_ID { get; set; }
    }
}
