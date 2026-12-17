using MediatR;

namespace PP_ERP.Application.Organization.Vendor
{
    public class CommandDeleteVendor : IRequest<bool>
    {
        public int VENDOR_ID { get; set; }
    }
}
