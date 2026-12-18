using MediatR;
using PP_ERP.DTO.Inventory;

namespace PP_ERP.Application.Organization.Inventory
{
    /// <summary>บัตรสต็อกของสินค้า: ยอดคงเหลือ ชั้นต้นทุน FIFO ที่เหลือ และความเคลื่อนไหวในช่วงวันที่ (พร้อมยอดยกมา)</summary>
    public class QueryGetStockCard : IRequest<RESULT_STOCK_CARD_DTO?>
    {
        public int PRODUCT_ID { get; set; }
        public DateTime? DATE_FROM { get; set; }
        public DateTime? DATE_TO { get; set; }
    }
}
