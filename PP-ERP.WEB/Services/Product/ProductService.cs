using PP_ERP.DTO.BaseDTO;
using PP_ERP.DTO.Product;
using PP_ERP.WEB.Services.Base;

namespace PP_ERP.WEB.Services.Product
{
    public class ProductService : BaseService
    {
        public ProductService(RestCommon rest, IConfiguration configuration)
            : base(rest, configuration)
        {
        }

        public async Task<RESULT_REST_RESPONSE<List<RESULT_PRODUCT_DTO>>> GetAllProduct(bool includeInactive = false)
        {
            return await Get<List<RESULT_PRODUCT_DTO>>($"api/product?includeInactive={includeInactive.ToString().ToLowerInvariant()}");
        }

        public async Task<RESULT_REST_RESPONSE<RESULT_PRODUCT_DTO>> GetProductById(int id)
        {
            return await Get<RESULT_PRODUCT_DTO>($"api/product/{id}");
        }

        public async Task<RESULT_REST_RESPONSE<RESULT_PRODUCT_DTO>> CreateProduct(PARAM_PRODUCT_DTO data)
        {
            return await Post<RESULT_PRODUCT_DTO>("api/product", data);
        }

        public async Task<RESULT_REST_RESPONSE<RESULT_PRODUCT_DTO>> UpdateProduct(int id, PARAM_PRODUCT_DTO data)
        {
            return await Put<RESULT_PRODUCT_DTO>($"api/product/{id}", data);
        }

        public async Task<RESULT_REST_RESPONSE<bool>> DeleteProduct(int id)
        {
            return await Delete<bool>($"api/product/{id}");
        }
    }
}
