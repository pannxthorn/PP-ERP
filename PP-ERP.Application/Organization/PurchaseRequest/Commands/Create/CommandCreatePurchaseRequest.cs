using MediatR;
using PP_ERP.DTO.PurchaseRequest;

namespace PP_ERP.Application.Organization.PurchaseRequest
{
    public class CommandCreatePurchaseRequest : IRequest<RESULT_PURCHASE_REQUEST_DTO>
    {
        public required PARAM_PURCHASE_REQUEST_DTO Data { get; set; }
    }
}
