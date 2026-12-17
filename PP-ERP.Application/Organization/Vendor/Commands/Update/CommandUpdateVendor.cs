using MediatR;
using PP_ERP.DTO.Vendor;

namespace PP_ERP.Application.Organization.Vendor
{
    public class CommandUpdateVendor : IRequest<RESULT_VENDOR_DTO?>
    {
        public int VENDOR_ID { get; set; }
        public required PARAM_VENDOR_DTO Data { get; set; }
    }
}
