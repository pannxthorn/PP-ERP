using System.Diagnostics.CodeAnalysis;

namespace PP_ERP.DTO.Inventory
{
    public class PARAM_STOCK_ADJUSTMENT_DTO
    {
        /// <summary>ใช้เฉพาะเมื่อไม่ได้ตั้งเลขที่อัตโนมัติ แก้ไขภายหลังไม่ได้</summary>
        public string? STOCK_ADJUSTMENT_NO { get; set; }
        public DateTime STOCK_ADJUSTMENT_DATE { get; set; } = DateTime.Today;
        public string? REMARK { get; set; }
        public List<PARAM_STOCK_ADJUSTMENT_LINE_DTO> LINES { get; set; } = new();

        [SetsRequiredMembers]
        public PARAM_STOCK_ADJUSTMENT_DTO() { }
    }

    public class PARAM_STOCK_ADJUSTMENT_LINE_DTO
    {
        /// <summary>0 = รายการใหม่</summary>
        public int LINE_ID { get; set; }
        /// <summary>IN = รับเข้า, OUT = ตัดออก (<see cref="StockAdjustTypes"/>)</summary>
        public string ADJUST_TYPE { get; set; } = StockAdjustTypes.In;
        public int PRODUCT_ID { get; set; }
        public decimal QTY { get; set; }
        /// <summary>ต้นทุนต่อหน่วย ใช้เฉพาะรายการรับเข้า (ตัดออกคิดจาก FIFO)</summary>
        public decimal UNIT_COST { get; set; }
        public string? REMARK { get; set; }

        // ใช้แสดงผลบนหน้าจอเท่านั้น
        public string? PRODUCT_CODE { get; set; }
        public string? PRODUCT_NAME { get; set; }
        public string? UOM_NAME { get; set; }
        public decimal? QTY_ON_HAND { get; set; }
    }

    public class RESULT_STOCK_ADJUSTMENT_DTO
    {
        public int STOCK_ADJUSTMENT_ID { get; set; }
        public string STOCK_ADJUSTMENT_NO { get; set; } = string.Empty;
        public DateTime STOCK_ADJUSTMENT_DATE { get; set; }
        public int COMPANY_ID { get; set; }
        public int BRANCH_ID { get; set; }
        public string? BRANCH_NAME { get; set; }
        public string? REMARK { get; set; }
        public int? DOCUMENT_STATUS_ID { get; set; }
        public string? DOCUMENT_STATUS_CODE { get; set; }
        public string? DOCUMENT_STATUS_NAME { get; set; }
        public string? DOCUMENT_STATUS_REASON { get; set; }
        public int? APPROVED_BY_ID { get; set; }
        public DateTime? APPROVED_DATE { get; set; }
        public decimal TOTAL_IN_AMOUNT { get; set; }
        public decimal TOTAL_OUT_AMOUNT { get; set; }
        public int LINE_COUNT { get; set; }
        public bool IS_ACTIVE { get; set; }
        public bool IS_DELETE { get; set; }
        public int CREATED_BY_ID { get; set; }
        public DateTime CREATED_DATE { get; set; }
        public int LAST_UPDATE_ID { get; set; }
        public DateTime LAST_UPDATE_DATE { get; set; }
        public Guid ROW_UN { get; set; }
        public List<RESULT_STOCK_ADJUSTMENT_LINE_DTO> LINES { get; set; } = new();
    }

    public class RESULT_STOCK_ADJUSTMENT_LINE_DTO
    {
        public int LINE_ID { get; set; }
        public int LINE_NO { get; set; }
        public string ADJUST_TYPE { get; set; } = StockAdjustTypes.In;
        public int PRODUCT_ID { get; set; }
        public string? PRODUCT_CODE { get; set; }
        public string? PRODUCT_NAME { get; set; }
        public int UOM_ID { get; set; }
        public string? UOM_NAME { get; set; }
        public decimal QTY { get; set; }
        /// <summary>รับเข้า = ต้นทุนที่กรอก, ตัดออก = ต้นทุน FIFO จริงหลังอนุมัติ (ก่อนอนุมัติ = 0)</summary>
        public decimal UNIT_COST { get; set; }
        public decimal AMOUNT { get; set; }
        public string? REMARK { get; set; }
    }
}
