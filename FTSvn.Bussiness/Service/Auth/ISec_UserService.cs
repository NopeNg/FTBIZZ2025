using FTSvn.Data.Entities.Auth;
using Main;
using Share.Auth;
using Share.Mail;
using Share.Sys;

namespace FTSvn.Bussiness.Service.Auth
{
    public record PolicyError(string Code, string Message);
    public record ChangePasswordResult(string Code, string Message, List<PolicyError>? Errors = null);

    public interface ISec_UserService : IService<Sec_User>
    {
        Task<(bool isExist, string employeeId)> CheckUserLoginAsync(string UserId, string password);
        Task<UserInfo?> GetUserInfoAsync(string UserId);
        Task<object?> GetPasswordPolicyAsync();
        Task<ChangePasswordResult> ValidatePasswordPolicyAsync(string userId, string newPassword);
        Task<ChangePasswordResult> ChangePasswordAsync(string userId, string oldPassword, string newPassword);
        Task<(bool Success, string WorkEmail)> SendOTPAsync(string userId, MailSettings mailSettings);
        Task<Result> VerifyOTPAsync(string userId, string otp, MailSettings mailSettings);
        Task<List<UserGroupMapping>> GetUserGroupMapping();
        Task<List<UserEmployeeMapping>> GetUserEmployeeMapping();

    }
}
