using MediatR;
using PP_ERP.DTO.GoodsReceipt;

namespace PP_ERP.Application.Organization.GoodsReceipt
{
    /// <summary>อนุมัติใบรับสินค้า: ฉบับร่าง → อนุมัติแล้ว (ถือว่ารับสินค้าเข้าแล้ว)</summary>
    public class CommandApproveGoodsReceipt : IRequest<RESULT_GOODS_RECEIPT_DTO?>
    {
        public int GOODS_RECEIPT_ID { get; set; }
    }
}
