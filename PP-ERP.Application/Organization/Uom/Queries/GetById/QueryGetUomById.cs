using MediatR;
using PP_ERP.DTO.Uom;

namespace PP_ERP.Application.Organization.Uom
{
    public class QueryGetUomById : IRequest<RESULT_UOM_DTO?>
    {
        public int UOM_ID { get; set; }
    }
}
