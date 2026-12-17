using MediatR;
using PP_ERP.DTO.Vendor;

namespace PP_ERP.Application.Organization.Vendor
{
    public class QueryGetAllVendor : IRequest<IEnumerable<RESULT_VENDOR_DTO>>
    {
        /// <summary>true = แสดงรายการที่ปิดใช้งาน (IS_ACTIVE = false) ด้วย</summary>
        public bool INCLUDE_INACTIVE { get; set; }
    }
}
