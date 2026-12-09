using Microsoft.AspNetCore.Authorization;
using Share.Constants;
using Share.Fms;
using Share.Permission;
namespace FTSvnWeb.Api.Attributes
{
    public class PermissionAttribute : AuthorizeAttribute, IAuthorizationRequirementData
    {
        private readonly string _route;
        private readonly string? _policy;

        public PermissionAttribute(string route, string policy = null!)
        {
            _route = route;
            _policy = policy;
            Policy = policy;
        }

        public IEnumerable<IAuthorizationRequirement> GetRequirements()
        {
            // Tra cứu Key ngay tại đây khi hệ thống cần
            var key = PermissionScanner.GetKeyFromRoute(_route);
            if (key == null)
            {
                yield return new DenyAllRequirement();
                yield break;
            }
            if (_policy == ApiPolicy.APIFMS)
            {
                yield return new FmsPermissionRequirement(key, _route);
            }
            else
            {
                // Không truyền policy (ví dụ MobileMenu.Read) -> dùng PermissionRequirement
                yield return new PermissionRequirement(key, _route);
               
            }
        }
    }
    public class DenyAllRequirement : IAuthorizationRequirement
    {
        // Class này chỉ dùng để đánh dấu, không cần nội dung gì bên trong
    }
}
