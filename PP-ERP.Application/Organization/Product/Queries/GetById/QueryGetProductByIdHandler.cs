using MediatR;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.DTO.Product;

namespace PP_ERP.Application.Organization.Product
{
    public class QueryGetProductByIdHandler : IRequestHandler<QueryGetProductById, RESULT_PRODUCT_DTO?>
    {
        private readonly IUnitOfWork _unitOfWork;

        public QueryGetProductByIdHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public Task<RESULT_PRODUCT_DTO?> Handle(QueryGetProductById request, CancellationToken cancellationToken)
        {
            // ไม่กรอง IS_ACTIVE เพื่อให้เปิดดู/เปิดใช้งานรายการที่ปิดไว้ได้
            return ProductHelper.GetResultAsync(_unitOfWork, request.PRODUCT_ID);
        }
    }
}
