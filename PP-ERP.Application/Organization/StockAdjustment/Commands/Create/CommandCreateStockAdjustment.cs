using MediatR;
using PP_ERP.DTO.Inventory;

namespace PP_ERP.Application.Organization.StockAdjustment
{
    public class CommandCreateStockAdjustment : IRequest<RESULT_STOCK_ADJUSTMENT_DTO>
    {
        public required PARAM_STOCK_ADJUSTMENT_DTO Data { get; set; }
    }
}
