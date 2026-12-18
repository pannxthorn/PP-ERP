using MediatR;
using PP_ERP.DTO.PurchaseRequest;

namespace PP_ERP.Application.Organization.PurchaseRequest
{
    public class QueryGetPurchaseRequestById : IRequest<RESULT_PURCHASE_REQUEST_DTO?>
    {
        public int PURCHASE_REQUEST_ID { get; set; }
    }
}
