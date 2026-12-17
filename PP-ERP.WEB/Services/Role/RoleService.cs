using PP_ERP.DTO.BaseDTO;
using PP_ERP.DTO.Permission;
using PP_ERP.DTO.Role;
using PP_ERP.WEB.Services.Base;

namespace PP_ERP.WEB.Services.Role
{
    public class RoleService : BaseService
    {
        public RoleService(RestCommon rest, IConfiguration configuration)
            : base(rest, configuration)
        {
        }

        public async Task<RESULT_REST_RESPONSE<List<RESULT_ROLE_DTO>>> GetAllRole()
        {
            return await Get<List<RESULT_ROLE_DTO>>("api/role");
        }

        public async Task<RESULT_REST_RESPONSE<RESULT_ROLE_DTO>> GetRoleById(int id)
        {
            return await Get<RESULT_ROLE_DTO>($"api/role/{id}");
        }

        public async Task<RESULT_REST_RESPONSE<RESULT_ROLE_DTO>> CreateRole(PARAM_ROLE_DTO data)
        {
            return await Post<RESULT_ROLE_DTO>("api/role", data);
        }

        public async Task<RESULT_REST_RESPONSE<RESULT_ROLE_DTO>> UpdateRole(int id, PARAM_ROLE_DTO data)
        {
            return await Put<RESULT_ROLE_DTO>($"api/role/{id}", data);
        }

        public async Task<RESULT_REST_RESPONSE<bool>> DeleteRole(int id)
        {
            return await Delete<bool>($"api/role/{id}");
        }

        /// <summary>รายการเมนูและสิทธิ์ทั้งหมด (ตารางกำหนดสิทธิ์)</summary>
        public async Task<RESULT_REST_RESPONSE<List<PERMISSION_MODULE_DTO>>> GetPermissionCatalog()
        {
            return await Get<List<PERMISSION_MODULE_DTO>>("api/permission");
        }

        /// <summary>สิทธิ์ทั้งหมดของผู้ใช้ (ใช้ซ่อน/แสดงเมนูและปุ่ม)</summary>
        public async Task<RESULT_REST_RESPONSE<RESULT_USER_PERMISSION_DTO>> GetUserPermission(int userId)
        {
            return await Get<RESULT_USER_PERMISSION_DTO>($"api/permission/user/{userId}");
        }
    }
}
