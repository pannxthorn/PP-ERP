using MediatR;

namespace PP_ERP.Application.Organization.Uom
{
    public class CommandDeleteUom : IRequest<bool>
    {
        public int UOM_ID { get; set; }
    }
}
