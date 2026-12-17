using MediatR;
using PP_ERP.DTO.Customer;

namespace PP_ERP.Application.Organization.Customer
{
    public class QueryGetAllCustomer : IRequest<IEnumerable<RESULT_CUSTOMER_DTO>>
    {
        /// <summary>true = แสดงรายการที่ปิดใช้งาน (IS_ACTIVE = false) ด้วย</summary>
        public bool INCLUDE_INACTIVE { get; set; }
    }
}
