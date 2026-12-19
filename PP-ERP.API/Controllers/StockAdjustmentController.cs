using MediatR;
using Microsoft.AspNetCore.Mvc;
using PP_ERP.API.Authorization;
using PP_ERP.Application.Organization.StockAdjustment;
using PP_ERP.DTO.Inventory;
using PP_ERP.DTO.Permission;
using PP_ERP.DTO.Purchase;

namespace PP_ERP.API.Controllers
{
    /// <summary>ใบปรับปรุงสต็อก (ADJ) ของบริษัท/สาขาที่ทำงานอยู่ อนุมัติแล้วลงสต็อก ยกเลิกแล้วถอยสต็อก</summary>
    [ApiController]
    [Route("api/[controller]")]
    public class StockAdjustmentController : PurchaseControllerBase
    {
        private readonly IMediator _mediator;

        public StockAdjustmentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [RequirePermission(PermissionModules.STOCK_ADJUSTMENT, PermissionActions.VIEW)]
        public Task<ActionResult> GetAll([FromQuery] string? status = null)
            => Run(async () => Ok(await _mediator.Send(new QueryGetAllStockAdjustment { STATUS = status })));

        [HttpGet("{id:int}")]
        [RequirePermission(PermissionModules.STOCK_ADJUSTMENT, PermissionActions.VIEW)]
        public Task<ActionResult> GetById(int id)
            => Run(async () => OkOrNotFound(await _mediator.Send(new QueryGetStockAdjustmentById { STOCK_ADJUSTMENT_ID = id })));

        [HttpPost]
        [RequirePermission(PermissionModules.STOCK_ADJUSTMENT, PermissionActions.CREATE)]
        public Task<ActionResult> Create([FromBody] PARAM_STOCK_ADJUSTMENT_DTO data)
            => Run(async () =>
            {
                var result = await _mediator.Send(new CommandCreateStockAdjustment { Data = data });
                return CreatedAtAction(nameof(GetById), new { id = result.STOCK_ADJUSTMENT_ID }, result);
            });

        [HttpPut("{id:int}")]
        [RequirePermission(PermissionModules.STOCK_ADJUSTMENT, PermissionActions.EDIT)]
        public Task<ActionResult> Update(int id, [FromBody] PARAM_STOCK_ADJUSTMENT_DTO data)
            => Run(async () => OkOrNotFound(await _mediator.Send(new CommandUpdateStockAdjustment { STOCK_ADJUSTMENT_ID = id, Data = data })));

        [HttpDelete("{id:int}")]
        [RequirePermission(PermissionModules.STOCK_ADJUSTMENT, PermissionActions.DELETE)]
        public Task<ActionResult> Delete(int id)
            => Run(async () => await _mediator.Send(new CommandDeleteStockAdjustment { STOCK_ADJUSTMENT_ID = id }) ? NoContent() : NotFound());

        [HttpPost("{id:int}/approve")]
        [RequirePermission(PermissionModules.STOCK_ADJUSTMENT, PermissionActions.APPROVE)]
        public Task<ActionResult> Approve(int id)
            => Run(async () => OkOrNotFound(await _mediator.Send(new CommandApproveStockAdjustment { STOCK_ADJUSTMENT_ID = id })));

        [HttpPost("{id:int}/cancel")]
        [RequirePermission(PermissionModules.STOCK_ADJUSTMENT, PermissionActions.CANCEL)]
        public Task<ActionResult> Cancel(int id, [FromBody] PARAM_DOCUMENT_ACTION_DTO? data)
            => Run(async () => OkOrNotFound(await _mediator.Send(new CommandCancelStockAdjustment { STOCK_ADJUSTMENT_ID = id, REASON = data?.REASON })));
    }
}
