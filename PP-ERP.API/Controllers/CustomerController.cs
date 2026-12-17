using MediatR;
using Microsoft.AspNetCore.Mvc;
using PP_ERP.API.Authorization;
using PP_ERP.Application.Exceptions;
using PP_ERP.Application.Organization.Customer;
using PP_ERP.DTO.Permission;
using PP_ERP.DTO.Customer;

namespace PP_ERP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CustomerController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [RequirePermission(PermissionModules.CUSTOMER, PermissionActions.VIEW)]
        public async Task<ActionResult<IEnumerable<RESULT_CUSTOMER_DTO>>> GetAll([FromQuery] bool includeInactive = false)
        {
            try
            {
                var result = await _mediator.Send(new QueryGetAllCustomer { INCLUDE_INACTIVE = includeInactive });
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{id}")]
        [RequirePermission(PermissionModules.CUSTOMER, PermissionActions.VIEW)]
        public async Task<ActionResult<RESULT_CUSTOMER_DTO>> GetById(int id)
        {
            try
            {
                var result = await _mediator.Send(new QueryGetCustomerById { CUSTOMER_ID = id });
                if (result == null) return NotFound();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        [RequirePermission(PermissionModules.CUSTOMER, PermissionActions.CREATE)]
        public async Task<ActionResult<RESULT_CUSTOMER_DTO>> Create([FromBody] PARAM_CUSTOMER_DTO data)
        {
            try
            {
                var result = await _mediator.Send(new CommandCreateCustomer { Data = data });
                return CreatedAtAction(nameof(GetById), new { id = result.CUSTOMER_ID }, result);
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
        [RequirePermission(PermissionModules.CUSTOMER, PermissionActions.EDIT)]
        public async Task<ActionResult<RESULT_CUSTOMER_DTO>> Update(int id, [FromBody] PARAM_CUSTOMER_DTO data)
        {
            try
            {
                var result = await _mediator.Send(new CommandUpdateCustomer { CUSTOMER_ID = id, Data = data });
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
        [RequirePermission(PermissionModules.CUSTOMER, PermissionActions.DELETE)]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var result = await _mediator.Send(new CommandDeleteCustomer { CUSTOMER_ID = id });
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
