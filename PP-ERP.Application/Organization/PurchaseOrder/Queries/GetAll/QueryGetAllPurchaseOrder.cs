using MediatR;
using PP_ERP.DTO.PurchaseOrder;

namespace PP_ERP.Application.Organization.PurchaseOrder
{
    /// <summary>ใบสั่งซื้อทั้งหมดของบริษัท/สาขาที่ทำงานอยู่ (ไม่รวมรายการสินค้า)</summary>
    public class QueryGetAllPurchaseOrder : IRequest<IEnumerable<RESULT_PURCHASE_ORDER_DTO>>
    {
        /// <summary>กรองตามสถานะ (DRAFT / APPROVED / CLOSED / CANCELLED) null = ทั้งหมด</summary>
        public string? STATUS { get; set; }
    }
}
