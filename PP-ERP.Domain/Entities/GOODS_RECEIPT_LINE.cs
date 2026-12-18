namespace PP_ERP.Domain.Entities
{
    /// <summary>รายการสินค้าในใบรับสินค้า</summary>
    public class GOODS_RECEIPT_LINE : IPURCHASE_LINE_ENTITY
    {
        public int GOODS_RECEIPT_LINE_ID { get; set; }
        public int GOODS_RECEIPT_ID { get; set; }
        public int LINE_NO { get; set; }
        /// <summary>รายการใบสั่งซื้อที่ดึงมา (null = เพิ่มเอง)</summary>
        public int? PURCHASE_ORDER_LINE_ID { get; set; }
        public int PRODUCT_ID { get; set; }
        public string? PRODUCT_CODE { get; set; }
        public string? PRODUCT_NAME { get; set; }
        public int UOM_ID { get; set; }
        public string? UOM_NAME { get; set; }
        public decimal QTY { get; set; }
        public decimal UNIT_PRICE { get; set; }
        public decimal DISCOUNT { get; set; }
        public decimal AMOUNT { get; set; }
        public string? REMARK { get; set; }
        public bool IS_ACTIVE { get; set; }
        public bool IS_DELETE { get; set; }
        public int CREATED_BY_ID { get; set; }
        public DateTime CREATED_DATE { get; set; }
        public int LAST_UPDATE_ID { get; set; }
        public DateTime LAST_UPDATE_DATE { get; set; }
        public Guid ROW_UN { get; set; }

        public virtual GOODS_RECEIPT GOODS_RECEIPT { get; set; }
        public virtual PURCHASE_ORDER_LINE? PURCHASE_ORDER_LINE { get; set; }
        public virtual PRODUCT PRODUCT { get; set; }
        public virtual UOM UOM { get; set; }
    }
}
