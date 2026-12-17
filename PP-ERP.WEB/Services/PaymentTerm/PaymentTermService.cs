using PP_ERP.DTO.BaseDTO;
using PP_ERP.DTO.PaymentTerm;
using PP_ERP.WEB.Services.Base;

namespace PP_ERP.WEB.Services.PaymentTerm
{
    public class PaymentTermService : BaseService
    {
        public PaymentTermService(RestCommon rest, IConfiguration configuration)
            : base(rest, configuration)
        {
        }

        public async Task<RESULT_REST_RESPONSE<List<RESULT_PAYMENT_TERM_DTO>>> GetAllPaymentTerm(bool includeInactive = false)
        {
            return await Get<List<RESULT_PAYMENT_TERM_DTO>>($"api/paymentterm?includeInactive={includeInactive.ToString().ToLowerInvariant()}");
        }

        public async Task<RESULT_REST_RESPONSE<RESULT_PAYMENT_TERM_DTO>> GetPaymentTermById(int id)
        {
            return await Get<RESULT_PAYMENT_TERM_DTO>($"api/paymentterm/{id}");
        }

        public async Task<RESULT_REST_RESPONSE<RESULT_PAYMENT_TERM_DTO>> CreatePaymentTerm(PARAM_PAYMENT_TERM_DTO data)
        {
            return await Post<RESULT_PAYMENT_TERM_DTO>("api/paymentterm", data);
        }

        public async Task<RESULT_REST_RESPONSE<RESULT_PAYMENT_TERM_DTO>> UpdatePaymentTerm(int id, PARAM_PAYMENT_TERM_DTO data)
        {
            return await Put<RESULT_PAYMENT_TERM_DTO>($"api/paymentterm/{id}", data);
        }

        public async Task<RESULT_REST_RESPONSE<bool>> DeletePaymentTerm(int id)
        {
            return await Delete<bool>($"api/paymentterm/{id}");
        }
    }
}
