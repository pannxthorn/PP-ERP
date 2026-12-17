using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Options;
using PP_ERP.Application.Organization.Role;
using PP_ERP.DTO.Permission;
using PP_ERP.DTO.Role;

namespace PP_ERP.API.Authorization
{
    /// <summary>
    /// ตรวจสิทธิ์ก่อนเข้า action ตัวอย่าง:
    /// <code>[RequirePermission(PermissionModules.PO, PermissionActions.APPROVE)]</code>
    /// ไม่ได้ login => 401, login แล้วไม่มีสิทธิ์ => 403
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class RequirePermissionAttribute : TypeFilterAttribute
    {
        public RequirePermissionAttribute(string module, string action)
            : base(typeof(RequirePermissionFilter))
        {
            Arguments = new object[] { PermissionCatalog.Code(module, action) };
        }
    }

    public class RequirePermissionFilter : IAsyncAuthorizationFilter
    {
        private const string CacheKey = "__PP_ERP_USER_PERMISSION";

        private readonly string _permissionCode;
        private readonly ISender _sender;
        private readonly PermissionOptions _options;

        public RequirePermissionFilter(string permissionCode, ISender sender, IOptions<PermissionOptions> options)
        {
            _permissionCode = permissionCode;
            _sender = sender;
            _options = options.Value;
        }

        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            if (!_options.Enforce) return;

            var userId = context.HttpContext.User.GetUserId();
            if (userId == null)
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            // cache ต่อ request เผื่อมีหลาย attribute บน action เดียวกัน
            if (context.HttpContext.Items[CacheKey] is not RESULT_USER_PERMISSION_DTO permission)
            {
                permission = await _sender.Send(new QueryGetUserPermission { USER_ID = userId.Value });
                context.HttpContext.Items[CacheKey] = permission;
            }

            if (!permission.Has(_permissionCode))
            {
                context.Result = new ObjectResult($"ไม่มีสิทธิ์ {_permissionCode}") { StatusCode = StatusCodes.Status403Forbidden };
            }
        }
    }
}
