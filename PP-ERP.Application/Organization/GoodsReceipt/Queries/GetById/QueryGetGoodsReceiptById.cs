using MediatR;
using PP_ERP.DTO.GoodsReceipt;

namespace PP_ERP.Application.Organization.GoodsReceipt
{
    public class QueryGetGoodsReceiptById : IRequest<RESULT_GOODS_RECEIPT_DTO?>
    {
        public int GOODS_RECEIPT_ID { get; set; }
    }
}
