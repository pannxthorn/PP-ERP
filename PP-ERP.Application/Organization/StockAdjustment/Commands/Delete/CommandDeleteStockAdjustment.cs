using MediatR;
using PP_ERP.DTO.Inventory;

namespace PP_ERP.Application.Organization.StockAdjustment
{
    public class CommandDeleteStockAdjustment : IRequest<bool>
    {
        public int STOCK_ADJUSTMENT_ID { get; set; }
    }
}
