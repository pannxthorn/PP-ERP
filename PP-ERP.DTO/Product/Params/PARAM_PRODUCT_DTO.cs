using System.Diagnostics.CodeAnalysis;

namespace PP_ERP.DTO.Product
{
    public class PARAM_PRODUCT_DTO
    {
        public int PRODUCT_ID { get; set; }
        public required string PRODUCT_CODE { get; set; } = string.Empty;
        public required string PRODUCT_NAME { get; set; } = string.Empty;
        public string? PRODUCT_NAME_ENG { get; set; }
        public string? BARCODE { get; set; }
        public int UOM_ID { get; set; }
        public bool IS_STOCK_ITEM { get; set; }
        public decimal PURCHASE_PRICE { get; set; }
        public decimal SALE_PRICE { get; set; }
        public string? COMMENTS { get; set; }
        public bool IS_ACTIVE { get; set; } = true;

        [SetsRequiredMembers]
        public PARAM_PRODUCT_DTO() { }
    }
}
