using MediatR;
using PP_ERP.DTO.PaymentTerm;

namespace PP_ERP.Application.Organization.PaymentTerm
{
    public class QueryGetAllPaymentTerm : IRequest<IEnumerable<RESULT_PAYMENT_TERM_DTO>>
    {
        /// <summary>true = แสดงรายการที่ปิดใช้งาน (IS_ACTIVE = false) ด้วย</summary>
        public bool INCLUDE_INACTIVE { get; set; }
    }
}
