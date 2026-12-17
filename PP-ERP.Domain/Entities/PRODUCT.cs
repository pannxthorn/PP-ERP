namespace PP_ERP.Domain.Entities
{
    public class PRODUCT
    {
        public int PRODUCT_ID { get; set; }
        public required string PRODUCT_CODE { get; set; }
        public required string PRODUCT_NAME { get; set; }
        public string? PRODUCT_NAME_ENG { get; set; }
        public string? BARCODE { get; set; }
        public int UOM_ID { get; set; }
        public bool IS_STOCK_ITEM { get; set; }
        public decimal PURCHASE_PRICE { get; set; }
        public decimal SALE_PRICE { get; set; }
        public string? COMMENTS { get; set; }
        public bool IS_ACTIVE { get; set; }
        public bool IS_DELETE { get; set; }
        public int CREATED_BY_ID { get; set; }
        public DateTime CREATED_DATE { get; set; }
        public int LAST_UPDATE_ID { get; set; }
        public DateTime LAST_UPDATE_DATE { get; set; }
        public Guid ROW_UN { get; set; }

        public virtual UOM UOM { get; set; }
    }
}
