using MediatR;
using PP_ERP.DTO.Role;

namespace PP_ERP.Application.Organization.Role
{
    /// <summary>
    /// ดึงสิทธิ์ทั้งหมดของผู้ใช้ (รวมจากทุก role ที่ active) ใช้ตรวจสิทธิ์ใน API และซ่อน/แสดงเมนูใน WEB
    /// </summary>
    public class QueryGetUserPermission : IRequest<RESULT_USER_PERMISSION_DTO>
    {
        public int USER_ID { get; set; }
    }
}
