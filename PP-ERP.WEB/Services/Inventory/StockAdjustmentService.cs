using PP_ERP.DTO.BaseDTO;
using PP_ERP.DTO.Inventory;
using PP_ERP.DTO.Purchase;
using PP_ERP.WEB.Services.Base;

namespace PP_ERP.WEB.Services.Inventory
{
    public class StockAdjustmentService : BaseService
    {
        private const string Route = "api/stockadjustment";

        public StockAdjustmentService(RestCommon rest, IConfiguration configuration)
            : base(rest, configuration)
        {
        }

        public Task<RESULT_REST_RESPONSE<List<RESULT_STOCK_ADJUSTMENT_DTO>>> GetAll() => Get<List<RESULT_STOCK_ADJUSTMENT_DTO>>(Route);

        public Task<RESULT_REST_RESPONSE<RESULT_STOCK_ADJUSTMENT_DTO>> GetById(int id) => Get<RESULT_STOCK_ADJUSTMENT_DTO>($"{Route}/{id}");

        public Task<RESULT_REST_RESPONSE<RESULT_STOCK_ADJUSTMENT_DTO>> Create(PARAM_STOCK_ADJUSTMENT_DTO data) => Post<RESULT_STOCK_ADJUSTMENT_DTO>(Route, data);

        public Task<RESULT_REST_RESPONSE<RESULT_STOCK_ADJUSTMENT_DTO>> Update(int id, PARAM_STOCK_ADJUSTMENT_DTO data) => Put<RESULT_STOCK_ADJUSTMENT_DTO>($"{Route}/{id}", data);

        public Task<RESULT_REST_RESPONSE<bool>> Remove(int id) => Delete<bool>($"{Route}/{id}");

        public Task<RESULT_REST_RESPONSE<RESULT_STOCK_ADJUSTMENT_DTO>> Approve(int id) => Post<RESULT_STOCK_ADJUSTMENT_DTO>($"{Route}/{id}/approve", new { });

        public Task<RESULT_REST_RESPONSE<RESULT_STOCK_ADJUSTMENT_DTO>> Cancel(int id, string? reason)
            => Post<RESULT_STOCK_ADJUSTMENT_DTO>($"{Route}/{id}/cancel", new PARAM_DOCUMENT_ACTION_DTO { REASON = reason });
    }
}
