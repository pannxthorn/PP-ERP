namespace PP_ERP.Domain.Entities
{
    /// <summary>รายการในใบปรับปรุงสต็อก</summary>
    public class STOCK_ADJUSTMENT_LINE
    {
        public int STOCK_ADJUSTMENT_LINE_ID { get; set; }
        public int STOCK_ADJUSTMENT_ID { get; set; }
        public int LINE_NO { get; set; }
        /// <summary>IN = รับเข้า, OUT = ตัดออก</summary>
        public required string ADJUST_TYPE { get; set; }
        public int PRODUCT_ID { get; set; }
        public string? PRODUCT_CODE { get; set; }
        public string? PRODUCT_NAME { get; set; }
        public int UOM_ID { get; set; }
        public string? UOM_NAME { get; set; }
        public decimal QTY { get; set; }
        /// <summary>รับเข้า = ต้นทุนที่ผู้ใช้กรอก, ตัดออก = ต้นทุน FIFO หลังอนุมัติ</summary>
        public decimal UNIT_COST { get; set; }
        public decimal AMOUNT { get; set; }
        public string? REMARK { get; set; }
        public bool IS_ACTIVE { get; set; }
        public bool IS_DELETE { get; set; }
        public int CREATED_BY_ID { get; set; }
        public DateTime CREATED_DATE { get; set; }
        public int LAST_UPDATE_ID { get; set; }
        public DateTime LAST_UPDATE_DATE { get; set; }
        public Guid ROW_UN { get; set; }

        public virtual STOCK_ADJUSTMENT STOCK_ADJUSTMENT { get; set; }
        public virtual PRODUCT PRODUCT { get; set; }
        public virtual UOM UOM { get; set; }
    }
}
