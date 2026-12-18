using PP_ERP.DTO.BaseDTO;
using PP_ERP.DTO.Purchase;
using PP_ERP.DTO.PurchaseRequest;
using PP_ERP.WEB.Services.Base;

namespace PP_ERP.WEB.Services.Purchase
{
    public class PurchaseRequestService : BaseService
    {
        private const string Route = "api/purchaserequest";

        public PurchaseRequestService(RestCommon rest, IConfiguration configuration)
            : base(rest, configuration)
        {
        }

        public Task<RESULT_REST_RESPONSE<List<RESULT_PURCHASE_REQUEST_DTO>>> GetAll() => Get<List<RESULT_PURCHASE_REQUEST_DTO>>(Route);

        public Task<RESULT_REST_RESPONSE<RESULT_PURCHASE_REQUEST_DTO>> GetById(int id) => Get<RESULT_PURCHASE_REQUEST_DTO>($"{Route}/{id}");

        public Task<RESULT_REST_RESPONSE<RESULT_PURCHASE_REQUEST_DTO>> Create(PARAM_PURCHASE_REQUEST_DTO data) => Post<RESULT_PURCHASE_REQUEST_DTO>(Route, data);

        public Task<RESULT_REST_RESPONSE<RESULT_PURCHASE_REQUEST_DTO>> Update(int id, PARAM_PURCHASE_REQUEST_DTO data) => Put<RESULT_PURCHASE_REQUEST_DTO>($"{Route}/{id}", data);

        public Task<RESULT_REST_RESPONSE<bool>> Remove(int id) => Delete<bool>($"{Route}/{id}");

        public Task<RESULT_REST_RESPONSE<RESULT_PURCHASE_REQUEST_DTO>> Approve(int id) => Post<RESULT_PURCHASE_REQUEST_DTO>($"{Route}/{id}/approve", new { });

        public Task<RESULT_REST_RESPONSE<RESULT_PURCHASE_REQUEST_DTO>> Cancel(int id, string? reason)
            => Post<RESULT_PURCHASE_REQUEST_DTO>($"{Route}/{id}/cancel", new PARAM_DOCUMENT_ACTION_DTO { REASON = reason });

        public Task<RESULT_REST_RESPONSE<RESULT_PURCHASE_REQUEST_DTO>> Close(int id, string? reason)
            => Post<RESULT_PURCHASE_REQUEST_DTO>($"{Route}/{id}/close", new PARAM_DOCUMENT_ACTION_DTO { REASON = reason });

        /// <summary>อนุมัติแล้วและยังสั่งซื้อไม่ครบ (สำหรับดึงไปทำใบสั่งซื้อ)</summary>
        public Task<RESULT_REST_RESPONSE<List<RESULT_PURCHASE_REQUEST_DTO>>> GetPending() => Get<List<RESULT_PURCHASE_REQUEST_DTO>>($"{Route}/pending");
    }
}
