using MediatR;
using Microsoft.AspNetCore.Mvc;
using PP_ERP.API.Authorization;
using PP_ERP.Application.Exceptions;
using PP_ERP.Application.Organization.Uom;
using PP_ERP.DTO.Permission;
using PP_ERP.DTO.Uom;

namespace PP_ERP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UomController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UomController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [RequirePermission(PermissionModules.UOM, PermissionActions.VIEW)]
        public async Task<ActionResult<IEnumerable<RESULT_UOM_DTO>>> GetAll([FromQuery] bool includeInactive = false)
        {
            try
            {
                var result = await _mediator.Send(new QueryGetAllUom { INCLUDE_INACTIVE = includeInactive });
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{id}")]
        [RequirePermission(PermissionModules.UOM, PermissionActions.VIEW)]
        public async Task<ActionResult<RESULT_UOM_DTO>> GetById(int id)
        {
            try
            {
                var result = await _mediator.Send(new QueryGetUomById { UOM_ID = id });
                if (result == null) return NotFound();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        [RequirePermission(PermissionModules.UOM, PermissionActions.CREATE)]
        public async Task<ActionResult<RESULT_UOM_DTO>> Create([FromBody] PARAM_UOM_DTO data)
        {
            try
            {
                var result = await _mediator.Send(new CommandCreateUom { Data = data });
                return CreatedAtAction(nameof(GetById), new { id = result.UOM_ID }, result);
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
        [RequirePermission(PermissionModules.UOM, PermissionActions.EDIT)]
        public async Task<ActionResult<RESULT_UOM_DTO>> Update(int id, [FromBody] PARAM_UOM_DTO data)
        {
            try
            {
                var result = await _mediator.Send(new CommandUpdateUom { UOM_ID = id, Data = data });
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
        [RequirePermission(PermissionModules.UOM, PermissionActions.DELETE)]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var result = await _mediator.Send(new CommandDeleteUom { UOM_ID = id });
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
