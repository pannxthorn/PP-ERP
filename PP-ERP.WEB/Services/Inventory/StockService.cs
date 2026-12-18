using PP_ERP.DTO.BaseDTO;
using PP_ERP.DTO.Inventory;
using PP_ERP.WEB.Services.Base;

namespace PP_ERP.WEB.Services.Inventory
{
    /// <summary>สต็อกคงเหลือและบัตรสต็อก (ต้นทุน FIFO) ของบริษัท/สาขาที่ทำงานอยู่</summary>
    public class StockService : BaseService
    {
        private const string Route = "api/stock";

        public StockService(RestCommon rest, IConfiguration configuration)
            : base(rest, configuration)
        {
        }

        public Task<RESULT_REST_RESPONSE<List<RESULT_STOCK_BALANCE_DTO>>> GetBalance(bool onlyInStock = false)
            => Get<List<RESULT_STOCK_BALANCE_DTO>>(onlyInStock ? $"{Route}?onlyInStock=true" : Route);

        public Task<RESULT_REST_RESPONSE<RESULT_STOCK_CARD_DTO>> GetCard(int productId, DateTime? from = null, DateTime? to = null)
        {
            var query = new List<string>();
            if (from != null) query.Add($"from={from:yyyy-MM-dd}");
            if (to != null) query.Add($"to={to:yyyy-MM-dd}");
            var url = $"{Route}/{productId}" + (query.Count > 0 ? "?" + string.Join("&", query) : string.Empty);
            return Get<RESULT_STOCK_CARD_DTO>(url);
        }
    }
}
