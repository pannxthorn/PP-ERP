using MediatR;
using PP_ERP.DTO.GoodsReceipt;

namespace PP_ERP.Application.Organization.GoodsReceipt
{
    public class CommandCreateGoodsReceipt : IRequest<RESULT_GOODS_RECEIPT_DTO>
    {
        public required PARAM_GOODS_RECEIPT_DTO Data { get; set; }
    }
}
