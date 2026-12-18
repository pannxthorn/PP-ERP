namespace PP_ERP.Domain.Entities
{
    /// <summary>
    /// ความเคลื่อนไหวสต็อก 1 แถวต่อ 1 รายการเอกสาร (รับเข้า QTY_IN หรือ ตัดออก QTY_OUT) แยกตามบริษัท/สาขา/สินค้า
    /// <para>แถวรับเข้าเป็น "ชั้นต้นทุน FIFO" ด้วย: QTY_REMAINING = จำนวนที่ยังไม่ถูกตัดออก</para>
    /// <para>แถวตัดออก: UNIT_COST / COST_AMOUNT คำนวณจาก STOCK_COST_ALLOCATION (ตัดชั้นเก่าสุดก่อน)</para>
    /// เอกสารถูกยกเลิก = soft delete แถวของเอกสารนั้นแล้วคำนวณ FIFO ใหม่
    /// </summary>
    public class STOCK_TRANSACTION
    {
        public int STOCK_TRANSACTION_ID { get; set; }
        public int COMPANY_ID { get; set; }
        public int BRANCH_ID { get; set; }
        public int PRODUCT_ID { get; set; }
        public DateTime TRANSACTION_DATE { get; set; }
        /// <summary>ประเภทเอกสาร (GR, ADJ, IV ...) ตาม DocumentTypes</summary>
        public required string DOCUMENT_TYPE { get; set; }
        public int DOCUMENT_ID { get; set; }
        public int? DOCUMENT_LINE_ID { get; set; }
        public string? DOCUMENT_NO { get; set; }
        public decimal QTY_IN { get; set; }
        public decimal QTY_OUT { get; set; }
        /// <summary>จำนวนรับเข้าที่ยังเหลือในชั้นต้นทุนนี้ (แถวตัดออก = 0)</summary>
        public decimal QTY_REMAINING { get; set; }
        public decimal UNIT_COST { get; set; }
        public decimal COST_AMOUNT { get; set; }
        public string? REMARK { get; set; }
        public bool IS_ACTIVE { get; set; }
        public bool IS_DELETE { get; set; }
        public int CREATED_BY_ID { get; set; }
        public DateTime CREATED_DATE { get; set; }
        public int LAST_UPDATE_ID { get; set; }
        public DateTime LAST_UPDATE_DATE { get; set; }
        public Guid ROW_UN { get; set; }

        public virtual COMPANY COMPANY { get; set; }
        public virtual BRANCH BRANCH { get; set; }
        public virtual PRODUCT PRODUCT { get; set; }
    }
}
