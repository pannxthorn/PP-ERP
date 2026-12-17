using MediatR;
using PP_ERP.DTO.Vendor;

namespace PP_ERP.Application.Organization.Vendor
{
    public class CommandCreateVendor : IRequest<RESULT_VENDOR_DTO>
    {
        public required PARAM_VENDOR_DTO Data { get; set; }
    }
}
