using MediatR;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.DTO.PaymentTerm;

namespace PP_ERP.Application.Organization.PaymentTerm
{
    public class QueryGetPaymentTermByIdHandler : IRequestHandler<QueryGetPaymentTermById, RESULT_PAYMENT_TERM_DTO?>
    {
        private readonly IUnitOfWork _unitOfWork;

        public QueryGetPaymentTermByIdHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public Task<RESULT_PAYMENT_TERM_DTO?> Handle(QueryGetPaymentTermById request, CancellationToken cancellationToken)
        {
            // ไม่กรอง IS_ACTIVE เพื่อให้เปิดดู/เปิดใช้งานรายการที่ปิดไว้ได้
            return PaymentTermHelper.GetResultAsync(_unitOfWork, request.PAYMENT_TERM_ID);
        }
    }
}
