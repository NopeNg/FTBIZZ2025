using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Share.Constants;
using System.Security.Claims;

namespace Share.Permission
{
    public class PermissionRequirement : IAuthorizationRequirement
    {
        public string _keyName { get; }
        public string _keyValue { get; }
        public PermissionRequirement(string KeyName, string KeyValue)
        {
            _keyName = KeyName;
            _keyValue = KeyValue;
        }
    }
    public class PermissionHandler : AuthorizationHandler<PermissionRequirement>
    {
        private readonly IConfiguration _config;
        private readonly IPermissionCacheService _cacheService;
        public PermissionHandler(IConfiguration config, IPermissionCacheService cacheService)
        {
             _cacheService = cacheService;
            _config = config;
        }

        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
        {
            // Kiểm tra cờ cấu hình
            var isEnabled = _config.GetValue<bool>("SecuritySettings:EnablePermissionCheck");

            // Nếu tắt -> Cho qua luôn
            if (!isEnabled)
            {
                context.Succeed(requirement);
                return;
            }

            var httpContext = (context.Resource as HttpContext)
                      ?? (context.Resource as Microsoft.AspNetCore.Mvc.Filters.AuthorizationFilterContext)?.HttpContext;

            if (httpContext == null) return;

            // 2. Lấy PlatformApi từ Items (đã được set từ Middleware)
            PlatformApi? platformApi = (PlatformApi?)httpContext.Items["PlatformApi"];

            /* Cần sửa cho đúng hàm này */
            //var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userId = context.User.FindFirst("user_id")?.Value;
            if (userId != null && await _cacheService.HasPermission(userId, requirement._keyName, platformApi))
            {
                context.Succeed(requirement);
            }
            else
            {
                httpContext.Items["ApiPermissionError"] = $"Bạn không có quyền: {requirement._keyName}";
                context.Fail();
            }
        }
    }
}
