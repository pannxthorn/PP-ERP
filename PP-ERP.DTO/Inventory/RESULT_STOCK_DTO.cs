namespace PP_ERP.DTO.Inventory
{
    /// <summary>สต็อกคงเหลือของสินค้า 1 รายการ (บริษัท/สาขาที่ทำงานอยู่)</summary>
    public class RESULT_STOCK_BALANCE_DTO
    {
        public int PRODUCT_ID { get; set; }
        public string? PRODUCT_CODE { get; set; }
        public string? PRODUCT_NAME { get; set; }
        public string? UOM_NAME { get; set; }
        public bool IS_ACTIVE { get; set; }
        public decimal QTY_ON_HAND { get; set; }
        /// <summary>มูลค่าคงเหลือตามต้นทุน FIFO (ผลรวมชั้นต้นทุนที่เหลือ)</summary>
        public decimal COST_AMOUNT { get; set; }
        /// <summary>ต้นทุนเฉลี่ยของของที่เหลือ = มูลค่า / จำนวน</summary>
        public decimal AVG_UNIT_COST { get; set; }
        public DateTime? LAST_TRANSACTION_DATE { get; set; }
    }

    /// <summary>ชั้นต้นทุน FIFO ที่ยังเหลือ (มาจากรายการรับเข้า)</summary>
    public class RESULT_STOCK_LAYER_DTO
    {
        public int STOCK_TRANSACTION_ID { get; set; }
        public DateTime TRANSACTION_DATE { get; set; }
        public string? DOCUMENT_TYPE { get; set; }
        public int DOCUMENT_ID { get; set; }
        public string? DOCUMENT_NO { get; set; }
        public decimal QTY_IN { get; set; }
        public decimal QTY_REMAINING { get; set; }
        public decimal UNIT_COST { get; set; }
        public decimal REMAINING_AMOUNT { get; set; }
    }

    /// <summary>รายการตัดออก 1 รายการใช้ของจากชั้นต้นทุนใด</summary>
    public class RESULT_STOCK_ALLOCATION_DTO
    {
        public int IN_TRANSACTION_ID { get; set; }
        public DateTime IN_DATE { get; set; }
        public string? IN_DOCUMENT_NO { get; set; }
        public decimal QTY { get; set; }
        public decimal UNIT_COST { get; set; }
        public decimal COST_AMOUNT { get; set; }
    }

    /// <summary>ความเคลื่อนไหว 1 แถวในบัตรสต็อก พร้อมยอดคงเหลือสะสม</summary>
    public class RESULT_STOCK_MOVEMENT_DTO
    {
        public int STOCK_TRANSACTION_ID { get; set; }
        public DateTime TRANSACTION_DATE { get; set; }
        public string? DOCUMENT_TYPE { get; set; }
        public int DOCUMENT_ID { get; set; }
        public string? DOCUMENT_NO { get; set; }
        public decimal QTY_IN { get; set; }
        public decimal QTY_OUT { get; set; }
        public decimal UNIT_COST { get; set; }
        public decimal COST_AMOUNT { get; set; }
        public decimal BALANCE_QTY { get; set; }
        public decimal BALANCE_AMOUNT { get; set; }
        public string? REMARK { get; set; }
        public List<RESULT_STOCK_ALLOCATION_DTO> ALLOCATIONS { get; set; } = new();
    }

    /// <summary>บัตรสต็อกของสินค้า: ยอดคงเหลือ ชั้นต้นทุน FIFO และความเคลื่อนไหวในช่วงวันที่</summary>
    public class RESULT_STOCK_CARD_DTO
    {
        public RESULT_STOCK_BALANCE_DTO BALANCE { get; set; } = new();
        public DateTime? DATE_FROM { get; set; }
        public DateTime? DATE_TO { get; set; }
        public decimal OPENING_QTY { get; set; }
        public decimal OPENING_AMOUNT { get; set; }
        public List<RESULT_STOCK_LAYER_DTO> LAYERS { get; set; } = new();
        public List<RESULT_STOCK_MOVEMENT_DTO> MOVEMENTS { get; set; } = new();
    }
}
