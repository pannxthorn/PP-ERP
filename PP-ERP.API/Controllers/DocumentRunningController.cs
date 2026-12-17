using MediatR;
using Microsoft.AspNetCore.Mvc;
using PP_ERP.API.Authorization;
using PP_ERP.Application.Exceptions;
using PP_ERP.Application.Interfaces;
using PP_ERP.Application.Organization.DocumentRunning;
using PP_ERP.DTO.DocumentRunning;
using PP_ERP.DTO.Permission;

namespace PP_ERP.API.Controllers
{
    /// <summary>
    /// ตั้งค่าเลขที่เอกสาร / รหัส master data อัตโนมัติ (1 รายการต่อประเภท ไม่มีเพิ่ม/ลบ)
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentRunningController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IDocumentNumberService _documentNumber;
        private readonly ICurrentUserService _currentUser;

        public DocumentRunningController(IMediator mediator, IDocumentNumberService documentNumber, ICurrentUserService currentUser)
        {
            _mediator = mediator;
            _documentNumber = documentNumber;
            _currentUser = currentUser;
        }

        [HttpGet]
        [RequirePermission(PermissionModules.DOCUMENT_RUNNING, PermissionActions.VIEW)]
        public async Task<ActionResult<IEnumerable<RESULT_DOCUMENT_RUNNING_SETTING_DTO>>> GetAll()
        {
            try
            {
                var result = await _mediator.Send(new QueryGetAllDocumentRunningSetting());
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{type}")]
        [RequirePermission(PermissionModules.DOCUMENT_RUNNING, PermissionActions.VIEW)]
        public async Task<ActionResult<RESULT_DOCUMENT_RUNNING_SETTING_DTO>> GetByType(string type)
        {
            try
            {
                var result = await _mediator.Send(new QueryGetDocumentRunningSettingByType { DOCUMENT_TYPE = type });
                if (result == null) return NotFound();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        /// <summary>
        /// หน้า Info ของแต่ละโมดูลใช้ถามว่าต้องปิดช่อง Code หรือไม่ สำหรับสาขาปัจจุบัน (ต้อง login แต่ไม่ต้องมีสิทธิ์หน้าตั้งค่า)
        /// </summary>
        [HttpGet("{type}/auto")]
        public async Task<ActionResult<bool>> IsAuto(string type, [FromQuery] int? branchId = null)
        {
            try
            {
                if (DocumentRunningCatalog.Find(type) == null) return NotFound();
                return Ok(await _documentNumber.IsAutoAsync(type, branchId ?? _currentUser.BRANCH_ID));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut("{type}")]
        [RequirePermission(PermissionModules.DOCUMENT_RUNNING, PermissionActions.EDIT)]
        public async Task<ActionResult<RESULT_DOCUMENT_RUNNING_SETTING_DTO>> Update(string type, [FromBody] PARAM_DOCUMENT_RUNNING_SETTING_DTO data)
        {
            try
            {
                var result = await _mediator.Send(new CommandUpdateDocumentRunningSetting { DOCUMENT_TYPE = type, Data = data });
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
    }
}
