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
    public class PermissionController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PermissionController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>รายการเมนูและสิทธิ์ทั้งหมดในระบบ (ใช้สร้างตารางกำหนดสิทธิ์)</summary>
        [HttpGet]
        public ActionResult<IEnumerable<PERMISSION_MODULE_DTO>> GetCatalog()
        {
            return Ok(PermissionCatalog.Modules);
        }

        /// <summary>สิทธิ์ของผู้ใช้ที่ login อยู่</summary>
        [HttpGet("me")]
        public async Task<ActionResult<RESULT_USER_PERMISSION_DTO>> GetMine()
        {
            var userId = User.GetUserId();
            if (userId == null) return Unauthorized();

            try
            {
                var result = await _mediator.Send(new QueryGetUserPermission { USER_ID = userId.Value });
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        /// <summary>สิทธิ์ของผู้ใช้ตาม USER_ID</summary>
        [HttpGet("user/{userId}")]
        [RequirePermission(PermissionModules.ROLE, PermissionActions.VIEW)]
        public async Task<ActionResult<RESULT_USER_PERMISSION_DTO>> GetByUser(int userId)
        {
            try
            {
                var result = await _mediator.Send(new QueryGetUserPermission { USER_ID = userId });
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
