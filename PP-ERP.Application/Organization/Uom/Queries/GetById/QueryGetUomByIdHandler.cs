using MediatR;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.DTO.Uom;

namespace PP_ERP.Application.Organization.Uom
{
    public class QueryGetUomByIdHandler : IRequestHandler<QueryGetUomById, RESULT_UOM_DTO?>
    {
        private readonly IUnitOfWork _unitOfWork;

        public QueryGetUomByIdHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public Task<RESULT_UOM_DTO?> Handle(QueryGetUomById request, CancellationToken cancellationToken)
        {
            // ไม่กรอง IS_ACTIVE เพื่อให้เปิดดู/เปิดใช้งานรายการที่ปิดไว้ได้
            return UomHelper.GetResultAsync(_unitOfWork, request.UOM_ID);
        }
    }
}
