using MediatR;
using PP_ERP.DTO.Inventory;

namespace PP_ERP.Application.Organization.Inventory
{
    /// <summary>สต็อกคงเหลือ + มูลค่าตามต้นทุน FIFO ของสินค้าที่ติดตามสต็อก (บริษัท/สาขาที่ทำงานอยู่)</summary>
    public class QueryGetStockBalance : IRequest<IEnumerable<RESULT_STOCK_BALANCE_DTO>>
    {
        /// <summary>true = เฉพาะสินค้าที่มีของคงเหลือ</summary>
        public bool ONLY_IN_STOCK { get; set; }
    }
}
