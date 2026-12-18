using MediatR;
using PP_ERP.DTO.Inventory;

namespace PP_ERP.Application.Organization.StockAdjustment
{
    public class CommandCancelStockAdjustment : IRequest<RESULT_STOCK_ADJUSTMENT_DTO?>
    {
        public int STOCK_ADJUSTMENT_ID { get; set; }
        public string? REASON { get; set; }
    }
}
