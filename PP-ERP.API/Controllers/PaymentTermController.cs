using MediatR;
using Microsoft.AspNetCore.Mvc;
using PP_ERP.API.Authorization;
using PP_ERP.Application.Exceptions;
using PP_ERP.Application.Organization.PaymentTerm;
using PP_ERP.DTO.Permission;
using PP_ERP.DTO.PaymentTerm;

namespace PP_ERP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentTermController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PaymentTermController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [RequirePermission(PermissionModules.PAYMENT_TERM, PermissionActions.VIEW)]
        public async Task<ActionResult<IEnumerable<RESULT_PAYMENT_TERM_DTO>>> GetAll([FromQuery] bool includeInactive = false)
        {
            try
            {
                var result = await _mediator.Send(new QueryGetAllPaymentTerm { INCLUDE_INACTIVE = includeInactive });
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{id}")]
        [RequirePermission(PermissionModules.PAYMENT_TERM, PermissionActions.VIEW)]
        public async Task<ActionResult<RESULT_PAYMENT_TERM_DTO>> GetById(int id)
        {
            try
            {
                var result = await _mediator.Send(new QueryGetPaymentTermById { PAYMENT_TERM_ID = id });
                if (result == null) return NotFound();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        [RequirePermission(PermissionModules.PAYMENT_TERM, PermissionActions.CREATE)]
        public async Task<ActionResult<RESULT_PAYMENT_TERM_DTO>> Create([FromBody] PARAM_PAYMENT_TERM_DTO data)
        {
            try
            {
                var result = await _mediator.Send(new CommandCreatePaymentTerm { Data = data });
                return CreatedAtAction(nameof(GetById), new { id = result.PAYMENT_TERM_ID }, result);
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
        [RequirePermission(PermissionModules.PAYMENT_TERM, PermissionActions.EDIT)]
        public async Task<ActionResult<RESULT_PAYMENT_TERM_DTO>> Update(int id, [FromBody] PARAM_PAYMENT_TERM_DTO data)
        {
            try
            {
                var result = await _mediator.Send(new CommandUpdatePaymentTerm { PAYMENT_TERM_ID = id, Data = data });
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
        [RequirePermission(PermissionModules.PAYMENT_TERM, PermissionActions.DELETE)]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var result = await _mediator.Send(new CommandDeletePaymentTerm { PAYMENT_TERM_ID = id });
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
