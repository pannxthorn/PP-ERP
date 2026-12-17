using MediatR;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.DTO.Customer;

namespace PP_ERP.Application.Organization.Customer
{
    public class QueryGetCustomerByIdHandler : IRequestHandler<QueryGetCustomerById, RESULT_CUSTOMER_DTO?>
    {
        private readonly IUnitOfWork _unitOfWork;

        public QueryGetCustomerByIdHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public Task<RESULT_CUSTOMER_DTO?> Handle(QueryGetCustomerById request, CancellationToken cancellationToken)
        {
            // ไม่กรอง IS_ACTIVE เพื่อให้เปิดดู/เปิดใช้งานรายการที่ปิดไว้ได้
            return CustomerHelper.GetResultAsync(_unitOfWork, request.CUSTOMER_ID);
        }
    }
}
