using MediatR;
using Microsoft.AspNetCore.Mvc;
using PP_ERP.API.Authorization;
using PP_ERP.Application.Organization.Inventory;
using PP_ERP.DTO.Permission;

namespace PP_ERP.API.Controllers
{
    /// <summary>สต็อกคงเหลือและบัตรสต็อก (ต้นทุน FIFO) ของบริษัท/สาขาที่ทำงานอยู่</summary>
    [ApiController]
    [Route("api/[controller]")]
    public class StockController : PurchaseControllerBase
    {
        private readonly IMediator _mediator;

        public StockController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [RequirePermission(PermissionModules.INVENTORY, PermissionActions.VIEW)]
        public Task<ActionResult> GetBalance([FromQuery] bool onlyInStock = false)
            => Run(async () => Ok(await _mediator.Send(new QueryGetStockBalance { ONLY_IN_STOCK = onlyInStock })));

        [HttpGet("{productId:int}")]
        [RequirePermission(PermissionModules.INVENTORY, PermissionActions.VIEW)]
        public Task<ActionResult> GetCard(int productId, [FromQuery] DateTime? from = null, [FromQuery] DateTime? to = null)
            => Run(async () => OkOrNotFound(await _mediator.Send(new QueryGetStockCard { PRODUCT_ID = productId, DATE_FROM = from, DATE_TO = to })));
    }
}
