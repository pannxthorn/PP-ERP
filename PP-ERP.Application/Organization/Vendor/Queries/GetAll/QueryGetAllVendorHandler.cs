using MediatR;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.DTO.Vendor;

namespace PP_ERP.Application.Organization.Vendor
{
    public class QueryGetAllVendorHandler : IRequestHandler<QueryGetAllVendor, IEnumerable<RESULT_VENDOR_DTO>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public QueryGetAllVendorHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<RESULT_VENDOR_DTO>> Handle(QueryGetAllVendor request, CancellationToken cancellationToken)
        {
            var includeInactive = request.INCLUDE_INACTIVE;
            var rows = await _unitOfWork.Vendor.GetManyAsync(
                x => !x.IS_DELETE && (includeInactive || x.IS_ACTIVE),
                VendorHelper.Projection);

            return rows.OrderBy(x => x.VENDOR_CODE).ToList();
        }
    }
}
