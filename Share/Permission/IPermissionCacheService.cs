using FTSvn.Data.Entities.Auth;
using Share.Constants;
using System;
using System.Collections.Generic;
using System.Text;

namespace Share.Permission
{
    public interface IPermissionCacheService
    {
        //Task ReloadPermissionsAsync();
        Task<bool> HasPermission(string userId, string permission, PlatformApi? platformApi);
        Task<string> GetEmployeeId(string userId);
        Task<UserEmployeeMapping?> GetUserEmployee(string userId);
        Task<HashSet<string>> GetHashSetGroup(string userId);
        Task<string[]> GetArrayGroup(string userId);
    }
}
