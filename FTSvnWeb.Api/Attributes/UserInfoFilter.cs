using FTSvn.Bussiness.Cache;
using FTSvn.Data.Entities.Auth;
using Google.Api.Gax;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Filters;
using Share.Constants;
using Share.Permission;
using Share.Utilities;
using System.Security.Claims;

namespace FTSvnWeb.Api.Attributes
{
    public class UserInfoFilter : IAsyncActionFilter
    {
        // ASP.NET Core tự động inject IPermissionCacheService vào đây thông qua DI
        public UserInfoFilter() {}
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            string langId = "VN";
            if (context.HttpContext.Request.Headers.TryGetValue("X-Language-ID", out var lang))
            {
                langId = lang.ToString();
            }
            PlatformApi platform = PlatformApi.None;
            if (context.HttpContext.Items["PlatformApi"] is PlatformApi parsedPlatform)
            {
                platform = parsedPlatform;
            }
            string? clientIp = context.HttpContext.Connection.RemoteIpAddress?.ToString();
            // 1. Lấy user_id từ Token (Claims)
            string? userId = context.HttpContext.User.FindFirstValue("user_id");
            if (!string.IsNullOrWhiteSpace(userId))
            {
                context.HttpContext.Items["user_id"] = userId;
                // 2. Lấy employeeId từ cache service
                UserEmployeeMapping? employee = await PermissionCache.GetUserEmployee(userId);
                var userState = new UserContext.UserState
                {
                    LanguageId = langId,
                    Platform = platform,
                    UserId = userId,
                    EmployeeId = employee?.EMPLOYEE_ID ?? string.Empty,
                    EmployeeName = employee?.EMPLOYEE_NAME ?? string.Empty,
                    OrgId = employee?.ORGANIZATION_ID ?? string.Empty,
                    ParentOrgID = employee?.PARENT_ORGANIZATION_ID ?? string.Empty,
                    PrOrgId = employee?.PR_ORGANIZATION_ID ?? string.Empty,
                    ListPrOrgID = employee?.PR_ORGANIZATION_LIST ?? string.Empty,
                    UserGroupId = (employee?.USER_GROUP_ID ?? string.Empty),
                    ListUserGroup = (employee?.LIST_USER_GROUP ?? string.Empty).Replace(":", ","),
                    ModuleList = (employee?.MODULE_LIST ?? string.Empty),
                    MappingEmployee = employee,
                    ClientIp = clientIp ?? string.Empty
                };
                userState = await PermissionCache.GetUserState(userState);
                // 3. Lưu vào HttpContext.Items để dùng xuyên suốt request này
                //context.HttpContext.Items["employee_id"] = employee?.EMPLOYEE_ID ?? string.Empty;
                //context.HttpContext.Items["employee_name"] = employee?.EMPLOYEE_NAME ?? string.Empty;
                //context.HttpContext.Items["org_id"] = employee?.ORGANIZATION_ID ?? string.Empty;
                //context.HttpContext.Items["pr_org_id"] = employee?.PR_ORGANIZATION_ID ?? string.Empty;

                UserContext.Initialize(userState);
            }
            // 4. Cho phép request chạy tiếp vào Controller, đồng thời hứng luôn việc Clear context khi kết thúc
            try
            {
                await next(); // Chờ action thực thi xong
            }
            finally
            {
                UserContext.Clear(); // Tương đương với OnActionExecuted cũ
            }
        }

    }
}
