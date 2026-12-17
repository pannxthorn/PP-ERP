using PP_ERP.DTO.BaseDTO;
using PP_ERP.DTO.Uom;
using PP_ERP.WEB.Services.Base;

namespace PP_ERP.WEB.Services.Uom
{
    public class UomService : BaseService
    {
        public UomService(RestCommon rest, IConfiguration configuration)
            : base(rest, configuration)
        {
        }

        public async Task<RESULT_REST_RESPONSE<List<RESULT_UOM_DTO>>> GetAllUom(bool includeInactive = false)
        {
            return await Get<List<RESULT_UOM_DTO>>($"api/uom?includeInactive={includeInactive.ToString().ToLowerInvariant()}");
        }

        public async Task<RESULT_REST_RESPONSE<RESULT_UOM_DTO>> GetUomById(int id)
        {
            return await Get<RESULT_UOM_DTO>($"api/uom/{id}");
        }

        public async Task<RESULT_REST_RESPONSE<RESULT_UOM_DTO>> CreateUom(PARAM_UOM_DTO data)
        {
            return await Post<RESULT_UOM_DTO>("api/uom", data);
        }

        public async Task<RESULT_REST_RESPONSE<RESULT_UOM_DTO>> UpdateUom(int id, PARAM_UOM_DTO data)
        {
            return await Put<RESULT_UOM_DTO>($"api/uom/{id}", data);
        }

        public async Task<RESULT_REST_RESPONSE<bool>> DeleteUom(int id)
        {
            return await Delete<bool>($"api/uom/{id}");
        }
    }
}
