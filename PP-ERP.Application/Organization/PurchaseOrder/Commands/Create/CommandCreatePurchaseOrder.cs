using MediatR;
using PP_ERP.DTO.PurchaseOrder;

namespace PP_ERP.Application.Organization.PurchaseOrder
{
    public class CommandCreatePurchaseOrder : IRequest<RESULT_PURCHASE_ORDER_DTO>
    {
        public required PARAM_PURCHASE_ORDER_DTO Data { get; set; }
    }
}
