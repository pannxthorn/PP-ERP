using MediatR;
using PP_ERP.DTO.GoodsReceipt;

namespace PP_ERP.Application.Organization.GoodsReceipt
{
    /// <summary>ใบรับสินค้าทั้งหมดของบริษัท/สาขาที่ทำงานอยู่ (ไม่รวมรายการสินค้า)</summary>
    public class QueryGetAllGoodsReceipt : IRequest<IEnumerable<RESULT_GOODS_RECEIPT_DTO>>
    {
        /// <summary>กรองตามสถานะ (DRAFT / APPROVED / CLOSED / CANCELLED) null = ทั้งหมด</summary>
        public string? STATUS { get; set; }
    }
}
