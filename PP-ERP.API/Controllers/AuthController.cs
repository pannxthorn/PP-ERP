using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.Organization.Auth;
using PP_ERP.DTO.Auth;

namespace PP_ERP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ICurrentUserService _currentUser;

        public AuthController(IMediator mediator, ICurrentUserService currentUser)
        {
            _mediator = mediator;
            _currentUser = currentUser;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<ActionResult<RESULT_LOGIN_DTO>> Login([FromBody] PARAM_LOGIN_DTO data)
        {
            try
            {
                var result = await _mediator.Send(new CommandLogin { Data = data });
                if (result == null) return Unauthorized("ชื่อผู้ใช้หรือรหัสผ่านไม่ถูกต้อง");
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("me")]
        public ActionResult<object> Me()
        {
            return Ok(new { _currentUser.USER_ID, _currentUser.USERNAME });
        }
    }
}
