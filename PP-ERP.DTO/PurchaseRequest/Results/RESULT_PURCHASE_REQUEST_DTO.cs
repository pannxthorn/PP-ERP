using PP_ERP.DTO.Purchase;

namespace PP_ERP.DTO.PurchaseRequest
{
    public class RESULT_PURCHASE_REQUEST_DTO : RESULT_DOCUMENT_BASE_DTO
    {
        public int PURCHASE_REQUEST_ID { get; set; }
        public string PURCHASE_REQUEST_NO { get; set; } = string.Empty;
        public DateTime PURCHASE_REQUEST_DATE { get; set; }
        public DateTime? REQUIRED_DATE { get; set; }
        public string? REQUESTER_NAME { get; set; }
        public string? DEPARTMENT { get; set; }
        public decimal TOTAL_AMOUNT { get; set; }
    }
}
