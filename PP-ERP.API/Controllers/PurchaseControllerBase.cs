using Microsoft.AspNetCore.Mvc;
using PP_ERP.Application.Exceptions;

namespace PP_ERP.API.Controllers
{
    /// <summary>แปลง exception ของ handler เป็น HTTP status (400 / 409 / 500) ใช้ร่วมกันในเอกสารฝั่งซื้อ</summary>
    public abstract class PurchaseControllerBase : ControllerBase
    {
        protected async Task<ActionResult> Run(Func<Task<ActionResult>> action)
        {
            try
            {
                return await action();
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

        protected ActionResult OkOrNotFound(object? result) => result == null ? NotFound() : Ok(result);
    }
}
