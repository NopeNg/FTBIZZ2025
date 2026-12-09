using FTSvn.Data.Entities.Auth;
using Main;
using Share.Auth;
using System.Data;
using System.Data.Common;

namespace FTSvn.Data.Repositories.Auth
{
    public interface ISec_UserRepository : IRepository<Sec_User>
    {
        Task<(bool isExist, string employeeId)> ExistsUserLoginAsync(string UserId, string password);
        Task<UserInfo?> GetUserInfoDataAsync(string UserId);
        Task<PasswordPolicyModel?> GetPasswordPolicyAsync();
        Task<bool> CheckPasswordHistoryAsync(string userId, string encryptedPassword);
        Task<bool> ChangePasswordAsync(string userId, string encryptedOldPass, string encryptedNewPass, System.Data.Common.DbTransaction? tran = null);

        Task<string> GetWorkEmailAsync(string userId);
        Task<bool> ResetPasswordAsync(string userId, string newPassword, DbTransaction? tran = null);
        Task<List<UserGroupMapping>> GetGroupMappingAsync();
        Task<List<UserEmployeeMapping>> GetUserEmployeeMappingAsync();
    }
}
