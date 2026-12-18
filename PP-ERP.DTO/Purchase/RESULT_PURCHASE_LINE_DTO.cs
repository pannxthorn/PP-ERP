namespace PP_ERP.DTO.Purchase
{
    /// <summary>รายการสินค้าของเอกสาร PR / PO / GR</summary>
    public class RESULT_PURCHASE_LINE_DTO
    {
        public int LINE_ID { get; set; }
        public int LINE_NO { get; set; }
        public int? REF_LINE_ID { get; set; }
        public int PRODUCT_ID { get; set; }
        public string? PRODUCT_CODE { get; set; }
        public string? PRODUCT_NAME { get; set; }
        public int UOM_ID { get; set; }
        public string? UOM_NAME { get; set; }
        public decimal QTY { get; set; }
        public decimal UNIT_PRICE { get; set; }
        public decimal DISCOUNT { get; set; }
        public decimal AMOUNT { get; set; }
        /// <summary>จำนวนที่ถูกดึงไปเอกสารถัดไปแล้ว (PR: สั่งซื้อแล้ว, PO: รับแล้ว, GR: 0)</summary>
        public decimal PROCESSED_QTY { get; set; }
        public decimal REMAINING_QTY => QTY > PROCESSED_QTY ? QTY - PROCESSED_QTY : 0;
        public string? REMARK { get; set; }
    }
}
