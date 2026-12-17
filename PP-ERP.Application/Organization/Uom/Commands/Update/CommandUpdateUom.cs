using MediatR;
using PP_ERP.DTO.Uom;

namespace PP_ERP.Application.Organization.Uom
{
    public class CommandUpdateUom : IRequest<RESULT_UOM_DTO?>
    {
        public int UOM_ID { get; set; }
        public required PARAM_UOM_DTO Data { get; set; }
    }
}
