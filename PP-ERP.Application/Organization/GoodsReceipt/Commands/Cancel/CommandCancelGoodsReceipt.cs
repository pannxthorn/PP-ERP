using MediatR;
using PP_ERP.DTO.GoodsReceipt;

namespace PP_ERP.Application.Organization.GoodsReceipt
{
    /// <summary>ยกเลิกใบรับสินค้า (ฉบับร่าง/อนุมัติแล้ว) จำนวนที่รับแล้วในใบสั่งซื้อจะคืนกลับ</summary>
    public class CommandCancelGoodsReceipt : IRequest<RESULT_GOODS_RECEIPT_DTO?>
    {
        public int GOODS_RECEIPT_ID { get; set; }
        public string? REASON { get; set; }
    }
}
