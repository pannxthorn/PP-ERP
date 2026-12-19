using MediatR;
using PP_ERP.DTO.Inventory;

namespace PP_ERP.Application.Organization.StockAdjustment
{
    /// <summary>ใบปรับปรุงสต็อกของบริษัท/สาขาที่ทำงานอยู่ (ไม่รวมรายการ)</summary>
    public class QueryGetAllStockAdjustment : IRequest<IEnumerable<RESULT_STOCK_ADJUSTMENT_DTO>>
    {
        /// <summary>กรองตามสถานะ null = ทั้งหมด</summary>
        public string? STATUS { get; set; }
    }
}
