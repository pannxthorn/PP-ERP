using MediatR;
using PP_ERP.DTO.Product;

namespace PP_ERP.Application.Organization.Product
{
    public class QueryGetAllProduct : IRequest<IEnumerable<RESULT_PRODUCT_DTO>>
    {
        /// <summary>true = แสดงรายการที่ปิดใช้งาน (IS_ACTIVE = false) ด้วย</summary>
        public bool INCLUDE_INACTIVE { get; set; }
    }
}
