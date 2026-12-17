using MediatR;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.DTO.Vendor;

namespace PP_ERP.Application.Organization.Vendor
{
    public class QueryGetVendorByIdHandler : IRequestHandler<QueryGetVendorById, RESULT_VENDOR_DTO?>
    {
        private readonly IUnitOfWork _unitOfWork;

        public QueryGetVendorByIdHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public Task<RESULT_VENDOR_DTO?> Handle(QueryGetVendorById request, CancellationToken cancellationToken)
        {
            // ไม่กรอง IS_ACTIVE เพื่อให้เปิดดู/เปิดใช้งานรายการที่ปิดไว้ได้
            return VendorHelper.GetResultAsync(_unitOfWork, request.VENDOR_ID);
        }
    }
}
