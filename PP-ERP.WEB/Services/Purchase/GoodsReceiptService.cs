using PP_ERP.DTO.BaseDTO;
using PP_ERP.DTO.Purchase;
using PP_ERP.DTO.GoodsReceipt;
using PP_ERP.WEB.Services.Base;

namespace PP_ERP.WEB.Services.Purchase
{
    public class GoodsReceiptService : BaseService
    {
        private const string Route = "api/goodsreceipt";

        public GoodsReceiptService(RestCommon rest, IConfiguration configuration)
            : base(rest, configuration)
        {
        }

        public Task<RESULT_REST_RESPONSE<List<RESULT_GOODS_RECEIPT_DTO>>> GetAll() => Get<List<RESULT_GOODS_RECEIPT_DTO>>(Route);

        public Task<RESULT_REST_RESPONSE<RESULT_GOODS_RECEIPT_DTO>> GetById(int id) => Get<RESULT_GOODS_RECEIPT_DTO>($"{Route}/{id}");

        public Task<RESULT_REST_RESPONSE<RESULT_GOODS_RECEIPT_DTO>> Create(PARAM_GOODS_RECEIPT_DTO data) => Post<RESULT_GOODS_RECEIPT_DTO>(Route, data);

        public Task<RESULT_REST_RESPONSE<RESULT_GOODS_RECEIPT_DTO>> Update(int id, PARAM_GOODS_RECEIPT_DTO data) => Put<RESULT_GOODS_RECEIPT_DTO>($"{Route}/{id}", data);

        public Task<RESULT_REST_RESPONSE<bool>> Remove(int id) => Delete<bool>($"{Route}/{id}");

        public Task<RESULT_REST_RESPONSE<RESULT_GOODS_RECEIPT_DTO>> Approve(int id) => Post<RESULT_GOODS_RECEIPT_DTO>($"{Route}/{id}/approve", new { });

        public Task<RESULT_REST_RESPONSE<RESULT_GOODS_RECEIPT_DTO>> Cancel(int id, string? reason)
            => Post<RESULT_GOODS_RECEIPT_DTO>($"{Route}/{id}/cancel", new PARAM_DOCUMENT_ACTION_DTO { REASON = reason });
    }
}
