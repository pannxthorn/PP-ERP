using MediatR;
using Microsoft.AspNetCore.Mvc;
using PP_ERP.API.Authorization;
using PP_ERP.Application.Organization.PurchaseRequest;
using PP_ERP.DTO.Permission;
using PP_ERP.DTO.Purchase;
using PP_ERP.DTO.PurchaseRequest;

namespace PP_ERP.API.Controllers
{
    /// <summary>ใบขอซื้อ (PR) ของบริษัท/สาขาที่ทำงานอยู่ (header X-Company-Id / X-Branch-Id)</summary>
    [ApiController]
    [Route("api/[controller]")]
    public class PurchaseRequestController : PurchaseControllerBase
    {
        private readonly IMediator _mediator;

        public PurchaseRequestController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [RequirePermission(PermissionModules.PR, PermissionActions.VIEW)]
        public Task<ActionResult> GetAll([FromQuery] string? status = null)
            => Run(async () => Ok(await _mediator.Send(new QueryGetAllPurchaseRequest { STATUS = status })));

        /// <summary>อนุมัติแล้วและยังเปิดใบสั่งซื้อไม่ครบ (สำหรับดึงไปทำ PO)</summary>
        [HttpGet("pending")]
        [RequirePermission(PermissionModules.PO, PermissionActions.CREATE)]
        public Task<ActionResult> GetPending()
            => Run(async () => Ok(await _mediator.Send(new QueryGetPendingPurchaseRequest())));

        [HttpGet("{id:int}")]
        [RequirePermission(PermissionModules.PR, PermissionActions.VIEW)]
        public Task<ActionResult> GetById(int id)
            => Run(async () => OkOrNotFound(await _mediator.Send(new QueryGetPurchaseRequestById { PURCHASE_REQUEST_ID = id })));

        [HttpPost]
        [RequirePermission(PermissionModules.PR, PermissionActions.CREATE)]
        public Task<ActionResult> Create([FromBody] PARAM_PURCHASE_REQUEST_DTO data)
            => Run(async () =>
            {
                var result = await _mediator.Send(new CommandCreatePurchaseRequest { Data = data });
                return CreatedAtAction(nameof(GetById), new { id = result.PURCHASE_REQUEST_ID }, result);
            });

        [HttpPut("{id:int}")]
        [RequirePermission(PermissionModules.PR, PermissionActions.EDIT)]
        public Task<ActionResult> Update(int id, [FromBody] PARAM_PURCHASE_REQUEST_DTO data)
            => Run(async () => OkOrNotFound(await _mediator.Send(new CommandUpdatePurchaseRequest { PURCHASE_REQUEST_ID = id, Data = data })));

        [HttpDelete("{id:int}")]
        [RequirePermission(PermissionModules.PR, PermissionActions.DELETE)]
        public Task<ActionResult> Delete(int id)
            => Run(async () => await _mediator.Send(new CommandDeletePurchaseRequest { PURCHASE_REQUEST_ID = id }) ? NoContent() : NotFound());

        [HttpPost("{id:int}/approve")]
        [RequirePermission(PermissionModules.PR, PermissionActions.APPROVE)]
        public Task<ActionResult> Approve(int id)
            => Run(async () => OkOrNotFound(await _mediator.Send(new CommandApprovePurchaseRequest { PURCHASE_REQUEST_ID = id })));

        [HttpPost("{id:int}/cancel")]
        [RequirePermission(PermissionModules.PR, PermissionActions.CANCEL)]
        public Task<ActionResult> Cancel(int id, [FromBody] PARAM_DOCUMENT_ACTION_DTO? data)
            => Run(async () => OkOrNotFound(await _mediator.Send(new CommandCancelPurchaseRequest { PURCHASE_REQUEST_ID = id, REASON = data?.REASON })));

        [HttpPost("{id:int}/close")]
        [RequirePermission(PermissionModules.PR, PermissionActions.APPROVE)]
        public Task<ActionResult> Close(int id, [FromBody] PARAM_DOCUMENT_ACTION_DTO? data)
            => Run(async () => OkOrNotFound(await _mediator.Send(new CommandClosePurchaseRequest { PURCHASE_REQUEST_ID = id, REASON = data?.REASON })));
    }
}
