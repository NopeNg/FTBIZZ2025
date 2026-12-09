using FTSvn.Data.Entities.Auth;
using FTSvn.Data.Repositories.Auth;
using Main;
using Main.Utilities;
using MapsterMapper;
using Microsoft.Extensions.Configuration;
using Share.Auth;
using Share.Mail;
using Share.Sys;
using System.Data;
using System.Data.Common;
namespace FTSvn.Bussiness.Service.Auth
{
    public class LoginRequest
    {
        public string? UserId { get; set; }
        public string? Password { get; set; }
    }
    public class LoginResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public Sec_User? UserInfo { get; set; }
    }
    public static class ChangePasswordCode
    {
        public const string Success = "success";
        public const string Error = "error";
    }

    public class Sec_UserService : Service<Sec_User>, ISec_UserService
    {
        private readonly ISec_UserRepository _secRepo;
        private readonly ISys_Password_HistoryRepository _historyRepo;
        private readonly IConfiguration _configuration;
        public Sec_UserService(ISec_UserRepository secRepo, ISys_Password_HistoryRepository historyRepo, IMapper mapper,
            IConfiguration configuration)
            : base(secRepo, mapper)
        {
            _secRepo = secRepo;
            _historyRepo = historyRepo;
            _configuration = configuration;
        }

        public async Task<(bool isExist, string employeeId)> CheckUserLoginAsync(string UserId, string password)
        {
            return await _secRepo.ExistsUserLoginAsync(UserId.Trim(), password.Trim());
        }

        public async Task<UserInfo?> GetUserInfoAsync(string UserId)
        {
            try
            {
                return await _secRepo.GetUserInfoDataAsync(UserId.Trim());
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<object?> GetPasswordPolicyAsync()
        {
            PasswordPolicyModel? policy = await _secRepo.GetPasswordPolicyAsync();
            if (policy == null)
                return null;


            return new
            {
                minLength = policy.MIN_LENGTH,
                maxLength = policy.MAX_LENGTH,
                requireUpper = policy.REQUIRE_UPPERCASE,
                requireLower = policy.REQUIRE_LOWERCASE,
                requireNumber = policy.REQUIRE_NUMBER,
                requireSpecial = policy.REQUIRE_SPECIAL_CHAR,
                allowedChars = policy.ALLOWED_SPECIAL_CHARS ?? string.Empty,
                maxRepeated = policy.MAX_REPEATED_CHARS,
                disallowUser = policy.DISALLOW_USERNAME
            };
        }
        public async Task<ChangePasswordResult> ValidatePasswordPolicyAsync(string userId, string newPassword)
        {
            var errors = await ValidatePasswordByPolicyAsync(userId, newPassword);
            if (errors.Count > 0)
                return new ChangePasswordResult(ChangePasswordCode.Error, "Mật khẩu không hợp lệ", errors);
            return new ChangePasswordResult(ChangePasswordCode.Success, "Mật khẩu hợp lệ", new List<PolicyError>());
        }

        public async Task<ChangePasswordResult> ChangePasswordAsync(string userId, string oldPassword, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return new ChangePasswordResult(ChangePasswordCode.Error, "Mã người dùng không được để trống");
            if (string.IsNullOrWhiteSpace(oldPassword))
                return new ChangePasswordResult(ChangePasswordCode.Error, "Mật khẩu cũ không được để trống");
            if (string.IsNullOrWhiteSpace(newPassword))
                return new ChangePasswordResult(ChangePasswordCode.Error, "Mật khẩu mới không được để trống");

            var policyErrors = await ValidatePasswordByPolicyAsync(userId, newPassword);
            if (policyErrors.Count > 0)
                return new ChangePasswordResult(ChangePasswordCode.Error, "Mật khẩu không hợp lệ", policyErrors);

            string encryptedNewPass = Functions.Encrypt(newPassword);
            bool isDuplicate = await _secRepo.CheckPasswordHistoryAsync(userId, encryptedNewPass);
            if (isDuplicate)
                return new ChangePasswordResult(ChangePasswordCode.Error, "Mật khẩu đã được sử dụng gần đây");

            using DbTransaction tran = await _secRepo.BeginTransactionAsync();
            try
            {
                string encryptedOldPass = Functions.Encrypt(oldPassword);
                bool changed = await _secRepo.ChangePasswordAsync(userId, encryptedOldPass, encryptedNewPass, tran);
                if (!changed)
                {
                    await _secRepo.RollbackTransactionAsync(tran);
                    return new ChangePasswordResult(ChangePasswordCode.Error, "Tên đăng nhập hoặc mật khẩu không đúng");
                }

                var historyEntity = new Sys_Password_History
                {
                    PR_KEY = Guid.NewGuid(),
                    USER_ID = userId,
                    PASSWORD_HASH = encryptedNewPass,
                    CREATED_DATE = DateTime.Now
                };
                await _historyRepo.Insert(historyEntity, tran);

                await _secRepo.CommitTransactionAsync(tran);
                return new ChangePasswordResult(ChangePasswordCode.Success, "Đổi mật khẩu thành công");
            }
            catch (Exception)
            {
                await _secRepo.RollbackTransactionAsync(tran);
                throw;
            }
        }

        private async Task<List<PolicyError>> ValidatePasswordByPolicyAsync(string userId, string newPassword)
        {
            var errors = new List<PolicyError>();
            PasswordPolicyModel? policy = await _secRepo.GetPasswordPolicyAsync();

            if (policy == null) return errors;


            int minLen = policy.MIN_LENGTH;
            int maxLen = policy.MAX_LENGTH;
            bool reqUpper = policy.REQUIRE_UPPERCASE;
            bool reqLower = policy.REQUIRE_LOWERCASE;
            bool reqNumber = policy.REQUIRE_NUMBER;
            bool reqSpec = policy.REQUIRE_SPECIAL_CHAR;
            string allowed = policy.ALLOWED_SPECIAL_CHARS ?? string.Empty;
            int maxRepeat = policy.MAX_REPEATED_CHARS;
            bool noUser = policy.DISALLOW_USERNAME;

            if (newPassword.Length < minLen)
                errors.Add(new PolicyError("MIN_LENGTH", $"Phải có ít nhất {minLen} ký tự"));

            if (newPassword.Length > maxLen)
                errors.Add(new PolicyError("MAX_LENGTH", $"Không được vượt quá {maxLen} ký tự"));

            if (reqUpper && !newPassword.Any(char.IsUpper))
                errors.Add(new PolicyError("REQUIRE_UPPER", "Phải chứa ít nhất 1 ký tự in hoa"));

            if (reqLower && !newPassword.Any(char.IsLower))
                errors.Add(new PolicyError("REQUIRE_LOWER", "Phải chứa ít nhất 1 ký tự thường"));

            if (reqNumber && !newPassword.Any(char.IsDigit))
                errors.Add(new PolicyError("REQUIRE_NUMBER", "Phải chứa ít nhất 1 chữ số"));

            if (reqSpec)
            {
                var chars = string.IsNullOrEmpty(allowed) ? "!@#$%^&*()_+-=[]{}|;:,.<>?" : allowed;
                if (!newPassword.Any(c => chars.IndexOf(c) >= 0))
                    errors.Add(new PolicyError("REQUIRE_SPECIAL", $"Phải chứa ít nhất 1 ký tự đặc biệt ({chars})"));
            }

            if (maxRepeat > 0)
            {
                for (int i = 0; i <= newPassword.Length - maxRepeat - 1; i++)
                {
                    if (newPassword.Substring(i, maxRepeat + 1).Distinct().Count() == 1)
                    {
                        errors.Add(new PolicyError("MAX_REPEATED", $"Không được có quá {maxRepeat} ký tự giống nhau liên tiếp"));
                        break;
                    }
                }
            }

            if (noUser && !string.IsNullOrEmpty(userId) &&
                newPassword.IndexOf(userId, StringComparison.OrdinalIgnoreCase) >= 0)
                errors.Add(new PolicyError("DISALLOW_USERNAME", "Không được chứa tên đăng nhập"));

            return errors;
        }

        public async Task<(bool Success, string WorkEmail)> SendOTPAsync(string userId, MailSettings mailSettings)
        {
            string workEmail = await _secRepo.GetWorkEmailAsync(userId);
            if (string.IsNullOrEmpty(workEmail))
                return (false, string.Empty);

            if (_configuration == null || _configuration["FtsvnTenant:Secret"] == null)
            {
                throw new Exception("MSG_CONFIGURATION_NULL");
            }
            string otp = Functions.GenerateTOTP(_configuration["FtsvnTenant:Secret"]!, userId + "_OTP_CHANGEPASS", 60);

            string subject = "MÃ XÁC THỰC";
            string body = $"Mã xác thực của bạn là : {otp}";

            mailSettings.MailContents.Add(new MailContent
            {
                list_to = workEmail,
                subject_mail = subject,
                htmlBody = body
            });

            bool result = Sys_SendMail.Send_Mail(mailSettings);
            return result ? (true, workEmail) : (false, string.Empty);
        }

        public async Task<Result> VerifyOTPAsync(string userId, string otp, MailSettings mailSettings)
        {
            bool IsVerify = Functions.VerifyTOTP(otp, _configuration["FtsvnTenant:Secret"]!, userId + "_OTP_CHANGEPASS", 60);

            if (!IsVerify)
                return new Result(1, "MSG_OTP_INVALID");

            string newPassword = Functions.CreateNewPassWord(6);

            using DbTransaction tran = await _secRepo.BeginTransactionAsync();
            try
            {
                bool reset = await _secRepo.ResetPasswordAsync(userId, newPassword, tran);
                if (!reset)
                {
                    await _secRepo.RollbackTransactionAsync(tran);
                    return new Result(2, "MSG_ACCOUNT_NOT_EXIST");
                }

                await _secRepo.CommitTransactionAsync(tran);

                string workEmail = await _secRepo.GetWorkEmailAsync(userId);
                if (!string.IsNullOrEmpty(workEmail))
                {
                    string subject = "Đổi lại mật khẩu đăng nhập";
                    string body = $"Mật khẩu mới của bạn là : {newPassword}";

                    mailSettings.MailContents.Add(new MailContent
                    {
                        list_to = workEmail,
                        subject_mail = subject,
                        htmlBody = body
                    });
                    Sys_SendMail.Send_Mail(mailSettings);
                }
                return new Result(0, "MSG_RESET_PASSWORD_SUCCESS");
            }
            catch (Exception)
            {
                await _secRepo.RollbackTransactionAsync(tran);
                throw;
            }
        }

        public async Task<List<UserGroupMapping>> GetUserGroupMapping()
        {
            return await _secRepo.GetGroupMappingAsync();
        }
        public async Task<List<UserEmployeeMapping>> GetUserEmployeeMapping()
        {
            return await _secRepo.GetUserEmployeeMappingAsync();
        }

        
    }

}
