using MediatR;
using Microsoft.AspNetCore.Mvc;
using PP_ERP.API.Authorization;
using PP_ERP.Application.Exceptions;
using PP_ERP.Application.Organization.Product;
using PP_ERP.DTO.Permission;
using PP_ERP.DTO.Product;

namespace PP_ERP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProductController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [RequirePermission(PermissionModules.PRODUCT, PermissionActions.VIEW)]
        public async Task<ActionResult<IEnumerable<RESULT_PRODUCT_DTO>>> GetAll([FromQuery] bool includeInactive = false)
        {
            try
            {
                var result = await _mediator.Send(new QueryGetAllProduct { INCLUDE_INACTIVE = includeInactive });
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{id}")]
        [RequirePermission(PermissionModules.PRODUCT, PermissionActions.VIEW)]
        public async Task<ActionResult<RESULT_PRODUCT_DTO>> GetById(int id)
        {
            try
            {
                var result = await _mediator.Send(new QueryGetProductById { PRODUCT_ID = id });
                if (result == null) return NotFound();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        [RequirePermission(PermissionModules.PRODUCT, PermissionActions.CREATE)]
        public async Task<ActionResult<RESULT_PRODUCT_DTO>> Create([FromBody] PARAM_PRODUCT_DTO data)
        {
            try
            {
                var result = await _mediator.Send(new CommandCreateProduct { Data = data });
                return CreatedAtAction(nameof(GetById), new { id = result.PRODUCT_ID }, result);
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (ConflictException ex)
            {
                return Conflict(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut("{id}")]
        [RequirePermission(PermissionModules.PRODUCT, PermissionActions.EDIT)]
        public async Task<ActionResult<RESULT_PRODUCT_DTO>> Update(int id, [FromBody] PARAM_PRODUCT_DTO data)
        {
            try
            {
                var result = await _mediator.Send(new CommandUpdateProduct { PRODUCT_ID = id, Data = data });
                if (result == null) return NotFound();
                return Ok(result);
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (ConflictException ex)
            {
                return Conflict(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("{id}")]
        [RequirePermission(PermissionModules.PRODUCT, PermissionActions.DELETE)]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var result = await _mediator.Send(new CommandDeleteProduct { PRODUCT_ID = id });
                if (!result) return NotFound();
                return NoContent();
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (ConflictException ex)
            {
                return Conflict(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
