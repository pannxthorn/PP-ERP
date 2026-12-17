using MediatR;
using Microsoft.AspNetCore.Mvc;
using PP_ERP.API.Authorization;
using PP_ERP.Application.Exceptions;
using PP_ERP.Application.Organization.Vendor;
using PP_ERP.DTO.Permission;
using PP_ERP.DTO.Vendor;

namespace PP_ERP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VendorController : ControllerBase
    {
        private readonly IMediator _mediator;

        public VendorController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [RequirePermission(PermissionModules.VENDOR, PermissionActions.VIEW)]
        public async Task<ActionResult<IEnumerable<RESULT_VENDOR_DTO>>> GetAll([FromQuery] bool includeInactive = false)
        {
            try
            {
                var result = await _mediator.Send(new QueryGetAllVendor { INCLUDE_INACTIVE = includeInactive });
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{id}")]
        [RequirePermission(PermissionModules.VENDOR, PermissionActions.VIEW)]
        public async Task<ActionResult<RESULT_VENDOR_DTO>> GetById(int id)
        {
            try
            {
                var result = await _mediator.Send(new QueryGetVendorById { VENDOR_ID = id });
                if (result == null) return NotFound();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        [RequirePermission(PermissionModules.VENDOR, PermissionActions.CREATE)]
        public async Task<ActionResult<RESULT_VENDOR_DTO>> Create([FromBody] PARAM_VENDOR_DTO data)
        {
            try
            {
                var result = await _mediator.Send(new CommandCreateVendor { Data = data });
                return CreatedAtAction(nameof(GetById), new { id = result.VENDOR_ID }, result);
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
        [RequirePermission(PermissionModules.VENDOR, PermissionActions.EDIT)]
        public async Task<ActionResult<RESULT_VENDOR_DTO>> Update(int id, [FromBody] PARAM_VENDOR_DTO data)
        {
            try
            {
                var result = await _mediator.Send(new CommandUpdateVendor { VENDOR_ID = id, Data = data });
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
        [RequirePermission(PermissionModules.VENDOR, PermissionActions.DELETE)]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var result = await _mediator.Send(new CommandDeleteVendor { VENDOR_ID = id });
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
