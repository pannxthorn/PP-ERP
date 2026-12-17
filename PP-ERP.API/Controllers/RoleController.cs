using MediatR;
using Microsoft.AspNetCore.Mvc;
using PP_ERP.API.Authorization;
using PP_ERP.Application.Organization.Role;
using PP_ERP.DTO.Permission;
using PP_ERP.DTO.Role;

namespace PP_ERP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoleController : ControllerBase
    {
        private readonly IMediator _mediator;

        public RoleController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [RequirePermission(PermissionModules.ROLE, PermissionActions.VIEW)]
        public async Task<ActionResult<IEnumerable<RESULT_ROLE_DTO>>> GetAll()
        {
            try
            {
                var result = await _mediator.Send(new QueryGetAllRole());
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{id}")]
        [RequirePermission(PermissionModules.ROLE, PermissionActions.VIEW)]
        public async Task<ActionResult<RESULT_ROLE_DTO>> GetById(int id)
        {
            try
            {
                var result = await _mediator.Send(new QueryGetRoleById { ROLE_ID = id });
                if (result == null) return NotFound();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        [RequirePermission(PermissionModules.ROLE, PermissionActions.CREATE)]
        public async Task<ActionResult<RESULT_ROLE_DTO>> Create([FromBody] PARAM_ROLE_DTO data)
        {
            try
            {
                var result = await _mediator.Send(new CommandCreateRole { Data = data });
                return CreatedAtAction(nameof(GetById), new { id = result.ROLE_ID }, result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut("{id}")]
        [RequirePermission(PermissionModules.ROLE, PermissionActions.EDIT)]
        public async Task<ActionResult<RESULT_ROLE_DTO>> Update(int id, [FromBody] PARAM_ROLE_DTO data)
        {
            try
            {
                var result = await _mediator.Send(new CommandUpdateRole { ROLE_ID = id, Data = data });
                if (result == null) return NotFound();
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("{id}")]
        [RequirePermission(PermissionModules.ROLE, PermissionActions.DELETE)]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var result = await _mediator.Send(new CommandDeleteRole { ROLE_ID = id });
                if (!result) return NotFound();
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
