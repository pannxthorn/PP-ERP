using MediatR;

namespace PP_ERP.Application.Organization.GoodsReceipt
{
    /// <summary>ลบใบรับสินค้า (soft delete เฉพาะฉบับร่าง) เอกสารที่อนุมัติแล้วให้ใช้ยกเลิกแทน</summary>
    public class CommandDeleteGoodsReceipt : IRequest<bool>
    {
        public int GOODS_RECEIPT_ID { get; set; }
    }
}
