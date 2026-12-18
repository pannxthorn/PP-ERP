using MediatR;
using PP_ERP.DTO.PurchaseRequest;

namespace PP_ERP.Application.Organization.PurchaseRequest
{
    /// <summary>ใบขอซื้อทั้งหมดของบริษัท/สาขาที่ทำงานอยู่ (ไม่รวมรายการสินค้า)</summary>
    public class QueryGetAllPurchaseRequest : IRequest<IEnumerable<RESULT_PURCHASE_REQUEST_DTO>>
    {
        /// <summary>กรองตามสถานะ (DRAFT / APPROVED / CLOSED / CANCELLED) null = ทั้งหมด</summary>
        public string? STATUS { get; set; }
    }
}
