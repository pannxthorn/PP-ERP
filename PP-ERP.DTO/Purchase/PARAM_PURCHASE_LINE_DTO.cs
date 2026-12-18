namespace PP_ERP.DTO.Purchase
{
    /// <summary>
    /// รายการสินค้าที่ส่งมาบันทึก ใช้ร่วมกันใน PR / PO / GR
    /// REF_LINE_ID = รายการต้นทางที่ดึงมา (PO: รายการใบขอซื้อ, GR: รายการใบสั่งซื้อ)
    /// </summary>
    public class PARAM_PURCHASE_LINE_DTO
    {
        /// <summary>0 = รายการใหม่</summary>
        public int LINE_ID { get; set; }
        public int? REF_LINE_ID { get; set; }
        public int PRODUCT_ID { get; set; }
        public decimal QTY { get; set; }
        public decimal UNIT_PRICE { get; set; }
        public decimal DISCOUNT { get; set; }
        public string? REMARK { get; set; }

        // ใช้แสดงผลบนหน้าจอเท่านั้น API ไม่อ่านค่าเหล่านี้ (ดึงจากสินค้า / เอกสารต้นทางเอง)
        public string? PRODUCT_CODE { get; set; }
        public string? PRODUCT_NAME { get; set; }
        public string? UOM_NAME { get; set; }
        /// <summary>จำนวนคงเหลือของรายการต้นทางที่ยังดึงได้ (รวมจำนวนของเอกสารนี้แล้ว)</summary>
        public decimal? REF_REMAINING_QTY { get; set; }
    }
}
