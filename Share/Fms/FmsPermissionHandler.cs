using FTSvnWeb.Api.Attributes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Share.Permission;
using System;
using System.Collections.Generic;
using System.Text;

namespace Share.Fms
{
    public class FmsPermissionRequirement : IAuthorizationRequirement
    {
        public string _keyName { get; }
        public string _keyValue { get; }
        public FmsPermissionRequirement(string KeyName, string KeyValue) 
        {
            _keyName = KeyName;
            _keyValue = KeyValue;
        }
    }
    public class FmsPermissionHandler : AuthorizationHandler<FmsPermissionRequirement>
    {
        private readonly IHttpContextAccessor _accessor;

        public FmsPermissionHandler(IHttpContextAccessor accessor)
        {
            _accessor = accessor;
        }

        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, FmsPermissionRequirement requirement)
        {
            var httpContext = _accessor.HttpContext;
            if (httpContext == null) return Task.CompletedTask;

            // 1. Lấy Module từ URL (ví dụ: payslip)
            var module = httpContext.Request.RouteValues["module"]?.ToString();
            // 2. Nếu không có module trên URL, lấy từ Claim
            if (string.IsNullOrWhiteSpace(module))
            {
                module = context.User.FindFirst("module")?.Value;
            }
            if (string.IsNullOrWhiteSpace(module))
            {
                httpContext.Items["ApiPermissionError"] = $"{module}: null";
                context.Fail();
                return Task.CompletedTask;
            }
            // 2. Lấy danh sách Claims từ Token (context.User đã chứa thông tin đã được giải mã từ JWT)
            // Chúng ta tìm tất cả các claim có Type trùng với module
            var userClaims = context.User.FindAll(module);

            // 3. Kiểm tra: Có claim nào có Value trùng với _keyName hoặc _keyValue không? => đều cho phép
            // Trong token có claim: new Claim("payslip", "api/Fms/upload") hoặc new Claim("payslip", "Fms.Upload")
            if (userClaims.Any(c => c.Value.Equals(requirement._keyName, StringComparison.OrdinalIgnoreCase) || c.Value.Equals(requirement._keyValue, StringComparison.OrdinalIgnoreCase)))
            {
                context.Succeed(requirement);
            }
            else
            {
                httpContext.Items["ApiPermissionError"] = $"Bạn không có quyền: {requirement._keyName} trên module: {module}";
                context.Fail();
            }

            return Task.CompletedTask;
        }
    }
}
