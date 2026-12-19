namespace PP_ERP.Application.Interfaces
{
    /// <summary>
    /// ลงสต็อกและคำนวณต้นทุนแบบ FIFO ทันที (real-time) เมื่ออนุมัติ / ยกเลิกเอกสาร
    /// <para>
    /// ทุกครั้งที่ลงหรือถอยรายการ ระบบคำนวณ FIFO ของสินค้านั้นใหม่ตั้งแต่วันที่ของเอกสาร
    /// (รองรับเอกสารย้อนวันที่) ถ้าคำนวณแล้วสต็อก ณ วันใดไม่พอให้ตัด จะโยน ConflictException (409)
    /// </para>
    /// ต้องเรียกภายใน <see cref="UnitOfWork.IUnitOfWork.ExecuteInTransactionAsync(Func{Task})"/>
    /// สินค้าที่ไม่ได้ติดตามสต็อก (PRODUCT.IS_STOCK_ITEM = false) จะถูกข้าม
    /// </summary>
    public interface IInventoryService
    {
        /// <summary>ลงสต็อกตามรายการของเอกสาร (เอกสารหนึ่งใบลงได้ครั้งเดียว จนกว่าจะถอย)</summary>
        Task PostAsync(StockPosting posting, CancellationToken cancellationToken = default);

        /// <summary>ถอยรายการสต็อกทั้งหมดของเอกสาร (เช่น ยกเลิกเอกสาร) แล้วคำนวณ FIFO ใหม่</summary>
        Task UnpostAsync(string documentType, int documentId, int userId, CancellationToken cancellationToken = default);
    }

    public sealed class StockPosting
    {
        public required string DocumentType { get; init; }
        public int DocumentId { get; init; }
        public string? DocumentNo { get; init; }
        public int CompanyId { get; init; }
        public int BranchId { get; init; }
        public DateTime DocumentDate { get; init; }
        public int UserId { get; init; }
        public IReadOnlyList<StockPostingLine> Lines { get; init; } = Array.Empty<StockPostingLine>();
    }

    public sealed class StockPostingLine
    {
        public int? DocumentLineId { get; init; }
        public int ProductId { get; init; }
        /// <summary>จำนวนรับเข้า (หน่วยนับของสินค้า)</summary>
        public decimal QtyIn { get; init; }
        /// <summary>จำนวนตัดออก ต้นทุนคิดจาก FIFO</summary>
        public decimal QtyOut { get; init; }
        /// <summary>มูลค่าต้นทุนรวมของรายการรับเข้า (ไม่รวม VAT หลังหักส่วนลด)</summary>
        public decimal CostAmount { get; init; }
        public string? Remark { get; init; }
    }
}
