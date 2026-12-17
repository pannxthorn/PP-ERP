using MediatR;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.DTO.Uom;

namespace PP_ERP.Application.Organization.Uom
{
    public class QueryGetAllUomHandler : IRequestHandler<QueryGetAllUom, IEnumerable<RESULT_UOM_DTO>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public QueryGetAllUomHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<RESULT_UOM_DTO>> Handle(QueryGetAllUom request, CancellationToken cancellationToken)
        {
            var includeInactive = request.INCLUDE_INACTIVE;
            var rows = await _unitOfWork.Uom.GetManyAsync(
                x => !x.IS_DELETE && (includeInactive || x.IS_ACTIVE),
                UomHelper.Projection);

            return rows.OrderBy(x => x.UOM_CODE).ToList();
        }
    }
}
