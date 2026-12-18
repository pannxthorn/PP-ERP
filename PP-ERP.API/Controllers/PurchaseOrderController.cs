using MediatR;
using Microsoft.AspNetCore.Mvc;
using PP_ERP.API.Authorization;
using PP_ERP.Application.Organization.PurchaseOrder;
using PP_ERP.DTO.Permission;
using PP_ERP.DTO.Purchase;
using PP_ERP.DTO.PurchaseOrder;

namespace PP_ERP.API.Controllers
{
    /// <summary>ใบสั่งซื้อ (PO) ของบริษัท/สาขาที่ทำงานอยู่ (header X-Company-Id / X-Branch-Id)</summary>
    [ApiController]
    [Route("api/[controller]")]
    public class PurchaseOrderController : PurchaseControllerBase
    {
        private readonly IMediator _mediator;

        public PurchaseOrderController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [RequirePermission(PermissionModules.PO, PermissionActions.VIEW)]
        public Task<ActionResult> GetAll([FromQuery] string? status = null)
            => Run(async () => Ok(await _mediator.Send(new QueryGetAllPurchaseOrder { STATUS = status })));

        /// <summary>อนุมัติแล้วและยังรับสินค้าไม่ครบ (สำหรับดึงไปทำ GR)</summary>
        [HttpGet("pending")]
        [RequirePermission(PermissionModules.GR, PermissionActions.CREATE)]
        public Task<ActionResult> GetPending([FromQuery] int? vendorId = null)
            => Run(async () => Ok(await _mediator.Send(new QueryGetPendingPurchaseOrder { VENDOR_ID = vendorId })));

        [HttpGet("{id:int}")]
        [RequirePermission(PermissionModules.PO, PermissionActions.VIEW)]
        public Task<ActionResult> GetById(int id)
            => Run(async () => OkOrNotFound(await _mediator.Send(new QueryGetPurchaseOrderById { PURCHASE_ORDER_ID = id })));

        [HttpPost]
        [RequirePermission(PermissionModules.PO, PermissionActions.CREATE)]
        public Task<ActionResult> Create([FromBody] PARAM_PURCHASE_ORDER_DTO data)
            => Run(async () =>
            {
                var result = await _mediator.Send(new CommandCreatePurchaseOrder { Data = data });
                return CreatedAtAction(nameof(GetById), new { id = result.PURCHASE_ORDER_ID }, result);
            });

        [HttpPut("{id:int}")]
        [RequirePermission(PermissionModules.PO, PermissionActions.EDIT)]
        public Task<ActionResult> Update(int id, [FromBody] PARAM_PURCHASE_ORDER_DTO data)
            => Run(async () => OkOrNotFound(await _mediator.Send(new CommandUpdatePurchaseOrder { PURCHASE_ORDER_ID = id, Data = data })));

        [HttpDelete("{id:int}")]
        [RequirePermission(PermissionModules.PO, PermissionActions.DELETE)]
        public Task<ActionResult> Delete(int id)
            => Run(async () => await _mediator.Send(new CommandDeletePurchaseOrder { PURCHASE_ORDER_ID = id }) ? NoContent() : NotFound());

        [HttpPost("{id:int}/approve")]
        [RequirePermission(PermissionModules.PO, PermissionActions.APPROVE)]
        public Task<ActionResult> Approve(int id)
            => Run(async () => OkOrNotFound(await _mediator.Send(new CommandApprovePurchaseOrder { PURCHASE_ORDER_ID = id })));

        [HttpPost("{id:int}/cancel")]
        [RequirePermission(PermissionModules.PO, PermissionActions.CANCEL)]
        public Task<ActionResult> Cancel(int id, [FromBody] PARAM_DOCUMENT_ACTION_DTO? data)
            => Run(async () => OkOrNotFound(await _mediator.Send(new CommandCancelPurchaseOrder { PURCHASE_ORDER_ID = id, REASON = data?.REASON })));

        [HttpPost("{id:int}/close")]
        [RequirePermission(PermissionModules.PO, PermissionActions.APPROVE)]
        public Task<ActionResult> Close(int id, [FromBody] PARAM_DOCUMENT_ACTION_DTO? data)
            => Run(async () => OkOrNotFound(await _mediator.Send(new CommandClosePurchaseOrder { PURCHASE_ORDER_ID = id, REASON = data?.REASON })));
    }
}
