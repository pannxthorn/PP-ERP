using MediatR;
using PP_ERP.DTO.GoodsReceipt;

namespace PP_ERP.Application.Organization.GoodsReceipt
{
    /// <summary>แก้ไขใบรับสินค้า (เฉพาะฉบับร่าง) เลขที่เอกสารแก้ไม่ได้</summary>
    public class CommandUpdateGoodsReceipt : IRequest<RESULT_GOODS_RECEIPT_DTO?>
    {
        public int GOODS_RECEIPT_ID { get; set; }
        public required PARAM_GOODS_RECEIPT_DTO Data { get; set; }
    }
}
