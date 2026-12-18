using MediatR;
using PP_ERP.DTO.PurchaseOrder;

namespace PP_ERP.Application.Organization.PurchaseOrder
{
    /// <summary>ใบสั่งซื้อที่อนุมัติแล้วและยังรับสินค้าไม่ครบ (ใช้ตอนดึง PO มาทำ GR)</summary>
    public class QueryGetPendingPurchaseOrder : IRequest<IEnumerable<RESULT_PURCHASE_ORDER_DTO>>
    {
        /// <summary>กรองตามผู้ขาย null = ทั้งหมด</summary>
        public int? VENDOR_ID { get; set; }
    }
}
