using Microsoft.EntityFrameworkCore;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.Domain.Entities;
using PP_ERP.DTO.Permission;
using PP_ERP.DTO.Role;

namespace PP_ERP.Application.Organization.Role
{
    /// <summary>
    /// งานที่ใช้ร่วมกันระหว่าง handler ของ Role: ตรวจข้อมูล, sync สิทธิ์/ผู้ใช้ (soft delete), และ map เป็น DTO
    /// </summary>
    internal static class RoleHelper
    {
        public static async Task ValidateAsync(IUnitOfWork unitOfWork, PARAM_ROLE_DTO data, int? excludeRoleId)
        {
            if (string.IsNullOrWhiteSpace(data.ROLE_CODE))
                throw new InvalidOperationException("กรุณาระบุ Role Code");

            if (string.IsNullOrWhiteSpace(data.ROLE_NAME))
                throw new InvalidOperationException("กรุณาระบุ Role Name");

            var code = data.ROLE_CODE.Trim();
            var duplicated = await unitOfWork.Role.AnyAsync(x =>
                x.ROLE_CODE == code && !x.IS_DELETE && (excludeRoleId == null || x.ROLE_ID != excludeRoleId));
            if (duplicated)
                throw new InvalidOperationException($"Role Code '{code}' มีอยู่แล้ว");

            var invalidCodes = (data.PERMISSION_CODES ?? new List<string>())
                .Where(c => !PermissionCatalog.IsValid(c))
                .ToList();
            if (invalidCodes.Count > 0)
                throw new InvalidOperationException($"ไม่พบรหัสสิทธิ์: {string.Join(", ", invalidCodes)}");
        }

        public static async Task SyncPermissionsAsync(IUnitOfWork unitOfWork, int roleId, IEnumerable<string>? permissionCodes, int userId)
        {
            var wanted = (permissionCodes ?? Enumerable.Empty<string>())
                .Select(c => c.Trim().ToUpperInvariant())
                .ToHashSet();

            // tracked query เพื่ออัปเดตแถวเดิม
            var existing = (await unitOfWork.RolePermission.GetManyAsync(x => x.ROLE_ID == roleId)).ToList();
            var now = DateTime.Now;

            foreach (var row in existing)
            {
                var keep = wanted.Contains(row.PERMISSION_CODE.ToUpperInvariant());
                var isOn = row.IS_ACTIVE && !row.IS_DELETE;
                if (keep == isOn) continue;

                row.IS_ACTIVE = keep;
                row.IS_DELETE = !keep;
                row.LAST_UPDATE_ID = userId;
                row.LAST_UPDATE_DATE = now;
            }

            var existingCodes = existing.Select(x => x.PERMISSION_CODE.ToUpperInvariant()).ToHashSet();
            foreach (var code in wanted.Where(c => !existingCodes.Contains(c)))
            {
                await unitOfWork.RolePermission.AddAsync(new ROLE_PERMISSION
                {
                    ROLE_ID = roleId,
                    PERMISSION_CODE = code,
                    IS_ACTIVE = true,
                    IS_DELETE = false,
                    CREATED_BY_ID = userId,
                    CREATED_DATE = now,
                    LAST_UPDATE_ID = userId,
                    LAST_UPDATE_DATE = now,
                    ROW_UN = Guid.NewGuid()
                });
            }
        }

        public static async Task SyncUsersAsync(IUnitOfWork unitOfWork, int roleId, IEnumerable<int>? userIds, int userId)
        {
            var requested = (userIds ?? Enumerable.Empty<int>()).Distinct().ToList();

            // รับเฉพาะผู้ใช้ที่ยังใช้งานอยู่
            var wanted = (await unitOfWork.User.GetManyAsync<int>(
                    x => requested.Contains(x.USER_ID) && x.IS_ACTIVE && !x.IS_DELETE,
                    x => x.USER_ID))
                .ToHashSet();

            var existing = (await unitOfWork.UserRole.GetManyAsync(x => x.ROLE_ID == roleId)).ToList();
            var now = DateTime.Now;

            foreach (var row in existing)
            {
                var keep = wanted.Contains(row.USER_ID);
                var isOn = row.IS_ACTIVE && !row.IS_DELETE;
                if (keep == isOn) continue;

                row.IS_ACTIVE = keep;
                row.IS_DELETE = !keep;
                row.LAST_UPDATE_ID = userId;
                row.LAST_UPDATE_DATE = now;
            }

            var existingUsers = existing.Select(x => x.USER_ID).ToHashSet();
            foreach (var id in wanted.Where(u => !existingUsers.Contains(u)))
            {
                await unitOfWork.UserRole.AddAsync(new USER_ROLE
                {
                    USER_ID = id,
                    ROLE_ID = roleId,
                    IS_ACTIVE = true,
                    IS_DELETE = false,
                    CREATED_BY_ID = userId,
                    CREATED_DATE = now,
                    LAST_UPDATE_ID = userId,
                    LAST_UPDATE_DATE = now,
                    ROW_UN = Guid.NewGuid()
                });
            }
        }

        public static async Task<RESULT_ROLE_DTO?> GetResultAsync(IUnitOfWork unitOfWork, int roleId)
        {
            var role = await unitOfWork.Role.GetQueryable(x => x.ROLE_ID == roleId && !x.IS_DELETE)
                .Select(x => new RESULT_ROLE_DTO
                {
                    ROLE_ID = x.ROLE_ID,
                    ROLE_CODE = x.ROLE_CODE,
                    ROLE_NAME = x.ROLE_NAME,
                    DESCRIPTION = x.DESCRIPTION,
                    IS_SYSTEM_ADMIN = x.IS_SYSTEM_ADMIN,
                    IS_ACTIVE = x.IS_ACTIVE,
                    IS_DELETE = x.IS_DELETE,
                    CREATED_BY_ID = x.CREATED_BY_ID,
                    CREATED_DATE = x.CREATED_DATE,
                    LAST_UPDATE_ID = x.LAST_UPDATE_ID,
                    LAST_UPDATE_DATE = x.LAST_UPDATE_DATE,
                    ROW_UN = x.ROW_UN,
                    PERMISSION_CODES = x.ROLE_PERMISSIONS
                        .Where(p => p.IS_ACTIVE && !p.IS_DELETE)
                        .Select(p => p.PERMISSION_CODE)
                        .ToList(),
                    USER_IDS = x.USER_ROLES
                        .Where(u => u.IS_ACTIVE && !u.IS_DELETE && u.USER.IS_ACTIVE && !u.USER.IS_DELETE)
                        .Select(u => u.USER_ID)
                        .ToList()
                })
                .FirstOrDefaultAsync();

            if (role == null) return null;

            role.PERMISSION_COUNT = role.PERMISSION_CODES.Count;
            role.USER_COUNT = role.USER_IDS.Count;
            return role;
        }
    }
}
