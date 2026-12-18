using MediatR;
using PP_ERP.DTO.PurchaseRequest;

namespace PP_ERP.Application.Organization.PurchaseRequest
{
    /// <summary>แก้ไขใบขอซื้อ (เฉพาะฉบับร่าง) เลขที่เอกสารแก้ไม่ได้</summary>
    public class CommandUpdatePurchaseRequest : IRequest<RESULT_PURCHASE_REQUEST_DTO?>
    {
        public int PURCHASE_REQUEST_ID { get; set; }
        public required PARAM_PURCHASE_REQUEST_DTO Data { get; set; }
    }
}
