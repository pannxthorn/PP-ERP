using MediatR;
using Microsoft.AspNetCore.Mvc;
using PP_ERP.API.Authorization;
using PP_ERP.Application.Organization.GoodsReceipt;
using PP_ERP.DTO.Permission;
using PP_ERP.DTO.Purchase;
using PP_ERP.DTO.GoodsReceipt;

namespace PP_ERP.API.Controllers
{
    /// <summary>ใบรับสินค้า (GR) ของบริษัท/สาขาที่ทำงานอยู่ (header X-Company-Id / X-Branch-Id)</summary>
    [ApiController]
    [Route("api/[controller]")]
    public class GoodsReceiptController : PurchaseControllerBase
    {
        private readonly IMediator _mediator;

        public GoodsReceiptController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [RequirePermission(PermissionModules.GR, PermissionActions.VIEW)]
        public Task<ActionResult> GetAll([FromQuery] string? status = null)
            => Run(async () => Ok(await _mediator.Send(new QueryGetAllGoodsReceipt { STATUS = status })));


        [HttpGet("{id:int}")]
        [RequirePermission(PermissionModules.GR, PermissionActions.VIEW)]
        public Task<ActionResult> GetById(int id)
            => Run(async () => OkOrNotFound(await _mediator.Send(new QueryGetGoodsReceiptById { GOODS_RECEIPT_ID = id })));

        [HttpPost]
        [RequirePermission(PermissionModules.GR, PermissionActions.CREATE)]
        public Task<ActionResult> Create([FromBody] PARAM_GOODS_RECEIPT_DTO data)
            => Run(async () =>
            {
                var result = await _mediator.Send(new CommandCreateGoodsReceipt { Data = data });
                return CreatedAtAction(nameof(GetById), new { id = result.GOODS_RECEIPT_ID }, result);
            });

        [HttpPut("{id:int}")]
        [RequirePermission(PermissionModules.GR, PermissionActions.EDIT)]
        public Task<ActionResult> Update(int id, [FromBody] PARAM_GOODS_RECEIPT_DTO data)
            => Run(async () => OkOrNotFound(await _mediator.Send(new CommandUpdateGoodsReceipt { GOODS_RECEIPT_ID = id, Data = data })));

        [HttpDelete("{id:int}")]
        [RequirePermission(PermissionModules.GR, PermissionActions.DELETE)]
        public Task<ActionResult> Delete(int id)
            => Run(async () => await _mediator.Send(new CommandDeleteGoodsReceipt { GOODS_RECEIPT_ID = id }) ? NoContent() : NotFound());

        [HttpPost("{id:int}/approve")]
        [RequirePermission(PermissionModules.GR, PermissionActions.APPROVE)]
        public Task<ActionResult> Approve(int id)
            => Run(async () => OkOrNotFound(await _mediator.Send(new CommandApproveGoodsReceipt { GOODS_RECEIPT_ID = id })));

        [HttpPost("{id:int}/cancel")]
        [RequirePermission(PermissionModules.GR, PermissionActions.CANCEL)]
        public Task<ActionResult> Cancel(int id, [FromBody] PARAM_DOCUMENT_ACTION_DTO? data)
            => Run(async () => OkOrNotFound(await _mediator.Send(new CommandCancelGoodsReceipt { GOODS_RECEIPT_ID = id, REASON = data?.REASON })));

    }
}
