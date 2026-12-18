namespace PP_ERP.Domain.Entities
{
    /// <summary>
    /// ผลการตัดต้นทุน FIFO: แถวตัดออก (OUT) ใช้ของจากชั้นรับเข้า (IN) ใด จำนวนเท่าไร ต้นทุนเท่าไร
    /// เป็นข้อมูลคำนวณ ระบบลบแล้วสร้างใหม่ทุกครั้งที่คำนวณ FIFO ใหม่ (ไม่ใช้ soft delete)
    /// </summary>
    public class STOCK_COST_ALLOCATION
    {
        public int STOCK_COST_ALLOCATION_ID { get; set; }
        public int OUT_TRANSACTION_ID { get; set; }
        public int IN_TRANSACTION_ID { get; set; }
        public decimal QTY { get; set; }
        public decimal UNIT_COST { get; set; }
        public decimal COST_AMOUNT { get; set; }
        public DateTime CREATED_DATE { get; set; }

        public virtual STOCK_TRANSACTION OUT_TRANSACTION { get; set; }
        public virtual STOCK_TRANSACTION IN_TRANSACTION { get; set; }
    }
}
