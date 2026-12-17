using MediatR;
using PP_ERP.DTO.Uom;

namespace PP_ERP.Application.Organization.Uom
{
    public class CommandCreateUom : IRequest<RESULT_UOM_DTO>
    {
        public required PARAM_UOM_DTO Data { get; set; }
    }
}
