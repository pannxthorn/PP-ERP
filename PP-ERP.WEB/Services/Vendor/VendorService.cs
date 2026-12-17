using PP_ERP.DTO.BaseDTO;
using PP_ERP.DTO.Vendor;
using PP_ERP.WEB.Services.Base;

namespace PP_ERP.WEB.Services.Vendor
{
    public class VendorService : BaseService
    {
        public VendorService(RestCommon rest, IConfiguration configuration)
            : base(rest, configuration)
        {
        }

        public async Task<RESULT_REST_RESPONSE<List<RESULT_VENDOR_DTO>>> GetAllVendor(bool includeInactive = false)
        {
            return await Get<List<RESULT_VENDOR_DTO>>($"api/vendor?includeInactive={includeInactive.ToString().ToLowerInvariant()}");
        }

        public async Task<RESULT_REST_RESPONSE<RESULT_VENDOR_DTO>> GetVendorById(int id)
        {
            return await Get<RESULT_VENDOR_DTO>($"api/vendor/{id}");
        }

        public async Task<RESULT_REST_RESPONSE<RESULT_VENDOR_DTO>> CreateVendor(PARAM_VENDOR_DTO data)
        {
            return await Post<RESULT_VENDOR_DTO>("api/vendor", data);
        }

        public async Task<RESULT_REST_RESPONSE<RESULT_VENDOR_DTO>> UpdateVendor(int id, PARAM_VENDOR_DTO data)
        {
            return await Put<RESULT_VENDOR_DTO>($"api/vendor/{id}", data);
        }

        public async Task<RESULT_REST_RESPONSE<bool>> DeleteVendor(int id)
        {
            return await Delete<bool>($"api/vendor/{id}");
        }
    }
}
