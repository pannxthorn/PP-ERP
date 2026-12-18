using MediatR;
using PP_ERP.DTO.PurchaseRequest;

namespace PP_ERP.Application.Organization.PurchaseRequest
{
    /// <summary>ใบขอซื้อที่อนุมัติแล้วและยังมีจำนวนคงเหลือให้เปิดใบสั่งซื้อ (ใช้ตอนดึง PR มาทำ PO)</summary>
    public class QueryGetPendingPurchaseRequest : IRequest<IEnumerable<RESULT_PURCHASE_REQUEST_DTO>>
    {
    }
}
