using MediatR;
using PP_ERP.DTO.Inventory;

namespace PP_ERP.Application.Organization.StockAdjustment
{
    public class CommandUpdateStockAdjustment : IRequest<RESULT_STOCK_ADJUSTMENT_DTO?>
    {
        public int STOCK_ADJUSTMENT_ID { get; set; }
        public required PARAM_STOCK_ADJUSTMENT_DTO Data { get; set; }
    }
}
