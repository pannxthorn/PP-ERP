using PP_ERP.DTO.BaseDTO;
using PP_ERP.DTO.Customer;
using PP_ERP.WEB.Services.Base;

namespace PP_ERP.WEB.Services.Customer
{
    public class CustomerService : BaseService
    {
        public CustomerService(RestCommon rest, IConfiguration configuration)
            : base(rest, configuration)
        {
        }

        public async Task<RESULT_REST_RESPONSE<List<RESULT_CUSTOMER_DTO>>> GetAllCustomer(bool includeInactive = false)
        {
            return await Get<List<RESULT_CUSTOMER_DTO>>($"api/customer?includeInactive={includeInactive.ToString().ToLowerInvariant()}");
        }

        public async Task<RESULT_REST_RESPONSE<RESULT_CUSTOMER_DTO>> GetCustomerById(int id)
        {
            return await Get<RESULT_CUSTOMER_DTO>($"api/customer/{id}");
        }

        public async Task<RESULT_REST_RESPONSE<RESULT_CUSTOMER_DTO>> CreateCustomer(PARAM_CUSTOMER_DTO data)
        {
            return await Post<RESULT_CUSTOMER_DTO>("api/customer", data);
        }

        public async Task<RESULT_REST_RESPONSE<RESULT_CUSTOMER_DTO>> UpdateCustomer(int id, PARAM_CUSTOMER_DTO data)
        {
            return await Put<RESULT_CUSTOMER_DTO>($"api/customer/{id}", data);
        }

        public async Task<RESULT_REST_RESPONSE<bool>> DeleteCustomer(int id)
        {
            return await Delete<bool>($"api/customer/{id}");
        }
    }
}
