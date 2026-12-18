using MediatR;
using PP_ERP.DTO.PurchaseOrder;

namespace PP_ERP.Application.Organization.PurchaseOrder
{
    public class QueryGetPurchaseOrderById : IRequest<RESULT_PURCHASE_ORDER_DTO?>
    {
        public int PURCHASE_ORDER_ID { get; set; }
    }
}
