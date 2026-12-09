using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
namespace Share.Permission
{
    public class PermissionPolicyProvider : DefaultAuthorizationPolicyProvider
    {
        public PermissionPolicyProvider(IOptions<AuthorizationOptions> options) : base(options) { }

        public override Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
        {
            //Console.WriteLine($"DEBUG POLICY: Đang request policy có tên: '{policyName}'");
            //if (policyName.StartsWith("Permission:", StringComparison.OrdinalIgnoreCase))
            //{
            //    var policy = new AuthorizationPolicyBuilder()
            //        .RequireAuthenticatedUser()
            //        .AddRequirements(new PermissionRequirement(policyName.Replace("Permission:", "")))
            //        .Build();
            //    return Task.FromResult<AuthorizationPolicy?>(policy);
            //}
            return base.GetPolicyAsync(policyName);
        }
    }
}
