using FTSvn.Data.Entities.Auth;
using Main;
using Main.Utilities;
using Share.Auth;
using System.Data;
using System.Data.Common;
using System.Security;

namespace FTSvn.Data.Repositories.Auth
{
    
    public class Sec_UserRepository : Repository<Sec_User>, ISec_UserRepository
    {
        public Sec_UserRepository(FTSMain FtsMain) : base(FtsMain) { }

        //private const string SQL_LOGIN= """
        //    SELECT
        //        SEC_USER.*,
        //        INFO.EMPLOYEE_NAME,
        //        ORGANIZATION_NAME_DISPLAY,
        //        ORGANIZATION_NAME_SHORT,
        //        PARENT_ORGANIZATION_ID,
        //        INFO.POSITION_ID,
        //        INFO.POSITION_NAME,
        //        ADDRESS,
        //        MODULE_LIST,
        //        SEC_USER_GROUP.IS_PORTAL,
        //        PR.SERVICE_LINE_ID,
        //        PR.PR_ORGANIZATION_ID,
        //        PR.PR_ORGANIZATION_NAME
        //    FROM SEC_USER
        //    INNER JOIN dbo.DM_ORGANIZATION
        //        ON dbo.DM_ORGANIZATION.ORGANIZATION_ID = dbo.SEC_USER.ORGANIZATION_ID
        //    LEFT JOIN dbo.SEC_USER_GROUP
        //        ON dbo.SEC_USER_GROUP.USER_GROUP_ID = dbo.SEC_USER.USER_GROUP_ID
        //    INNER JOIN HR_EMPLOYEE_INFO_VIEW INFO
        //        ON INFO.EMPLOYEE_ID = SEC_USER.EMPLOYEE_ID
        //        AND INFO.EMPLOYEE_STATUS_ID = @EMPLOYEE_STATUS_DEFAULT_VALUE
        //    LEFT JOIN DM_PR_HR_ORGANIZATION AS PR
        //        ON INFO.PR_ORGANIZATION_ID_NOW = PR.PR_ORGANIZATION_ID
        //    WHERE SEC_USER.ACTIVE = 1
        //        AND SEC_USER.USER_ID = @USER_ID
        //        AND SEC_USER.USER_PASSWORD = @USER_PASSWORD
        //    """;

        //public async Task<Sec_User?> GetUserForLoginAsync(string userId, string password)
        //{
        //    // ── 1. Validate 
        //    if (string.IsNullOrWhiteSpace(userId))
        //        throw new ArgumentException("USER_ID không được để trống.", nameof(userId));
        //    if (string.IsNullOrWhiteSpace(password))
        //        throw new ArgumentException("PASSWORD không được để trống.", nameof(password));

        //    // ── 2. Tạo command 
        //    DbCommand cmd;
        //    try
        //    {
        //        string employeeStatusDefault = _ftsMain.systemVar.list["EMPLOYEE_STATUS_DEFAULT_VALUE"]?.ToString()
        //            ?? throw new InvalidOperationException("EMPLOYEE_STATUS_DEFAULT_VALUE chưa được cấu hình.");

        //        cmd = _ftsMain.DbMain.CreateCommand(SQL_LOGIN);
        //        _ftsMain.DbMain.AddParameter(cmd, "@USER_ID", DbType.String, userId);
        //        _ftsMain.DbMain.AddParameter(cmd, "@USER_PASSWORD", DbType.String, Functions.Encrypt(password));
        //        _ftsMain.DbMain.AddParameter(cmd, "@EMPLOYEE_STATUS_DEFAULT_VALUE", DbType.String, employeeStatusDefault);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new InvalidOperationException(
        //            $"[SecUserRepository] Lỗi khởi tạo command cho USER_ID='{userId}'.", ex);
        //    }

        //    // ── 3. Thực thi 
        //    try
        //    {
        //        List<Sec_User> users = await _ftsMain.DbMain.LoadEntitiesAsync<Sec_User>(cmd);
        //        return users.FirstOrDefault(); // null nếu không tìm thấy
        //    }
        //    catch (InvalidCastException ex)
        //    {
        //        throw new InvalidCastException(
        //            $"[SecUserRepository] Lỗi mapping dữ liệu cho USER_ID='{userId}'.", ex);
        //    }
        //    catch (InvalidOperationException ex)
        //    {
        //        throw new InvalidOperationException(
        //            $"[SecUserRepository] Lỗi kết nối database cho USER_ID='{userId}'.", ex);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception(
        //            $"[SecUserRepository] Lỗi không xác định cho USER_ID='{userId}'.", ex);
        //    }
        //}

        public async Task<(bool isExist, string employeeId)> ExistsUserLoginAsync(string userId, string password)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return (false, string.Empty);
            if (string.IsNullOrWhiteSpace(password))
                return (false, string.Empty);

            string sql = $@" SELECT EMPLOYEE_ID FROM SEC_USER WHERE USER_ID = @USER_ID AND USER_PASSWORD = @PASSWORD AND ACTIVE = 1 ";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "USER_ID", DbType.String, userId);
            _ftsMain.DbMain.AddParameter(cmd, "PASSWORD", DbType.String, Functions.Encrypt(password));
            object? result = await _ftsMain.DbMain.ExecuteScalarAsync(cmd);
            if(result == null || string.IsNullOrWhiteSpace(result.ToString()))
            {
                return (false, string.Empty);
            }
            return (true, result.ToString() ?? string.Empty);
        }

        public async Task<UserInfo?> GetUserInfoDataAsync(string UserId)
        {
            if (string.IsNullOrWhiteSpace(UserId) || string.IsNullOrEmpty(UserId))
                throw new ArgumentException("MSG_USER_INVALID");
            string Status = this._ftsMain.systemVar.list["EMPLOYEE_STATUS_DEFAULT_VALUE"]?.ToString() ?? "DLV";
            string sql = $@" 
                DECLARE @Now DATETIME = GETDATE();
                SELECT U.USER_ID, U.USER_NAME, U.USER_TYPE, U.EMPLOYEE_ID, A.EMPLOYEE_NAME, U.USER_GROUP_ID, U.FIRST_LOGIN, 
                    U.ORGANIZATION_ID, U.LIST_USER_GROUP, U.PR_ORGANIZATION_LIST, 
                    ORGANIZATION_NAME, ORGANIZATION_NAME_DISPLAY, ORGANIZATION_NAME_SHORT, PARENT_ORGANIZATION_ID,
                    P.POSITION_ID, DP.POSITION_NAME,
                    ADDRESS, MODULE_LIST, SEC_USER_GROUP.IS_PORTAL,
                    PR.SERVICE_LINE_ID, A.PR_ORGANIZATION_ID_NOW AS PR_ORGANIZATION_ID, PR.PR_ORGANIZATION_NAME,
                    A.EMPLOYEE_STATUS_ID, A.DATE_COMPANY, A.WORK_EMAIL, A.MOBILE_PHONE
                FROM SEC_USER U
                INNER JOIN DM_ORGANIZATION ON DM_ORGANIZATION.ORGANIZATION_ID = U.ORGANIZATION_ID
                LEFT JOIN SEC_USER_GROUP ON SEC_USER_GROUP.USER_GROUP_ID = U.USER_GROUP_ID
                INNER JOIN HR_EMPLOYEE_INFO A ON A.EMPLOYEE_ID = U.EMPLOYEE_ID AND A.EMPLOYEE_STATUS_ID = @EMPLOYEE_STATUS_ID 
		            AND (A.START_DATE_STATUS <= @Now)
                    AND (A.START_DATE_POSITION <= @Now)
                    AND (A.START_DATE_CONTRACT <= @Now)
	            LEFT JOIN dbo.HR_EMPLOYEE_POSITION AS P ON A.EMPLOYEE_ID = P.EMPLOYEE_ID 
		            AND P.IS_CURRENT = 1
		            AND A.START_DATE_POSITION = P.START_DATE
	            LEFT JOIN DM_POSITION DP ON P.POSITION_ID = DP.POSITION_ID
	            LEFT JOIN DM_PR_HR_ORGANIZATION AS PR ON A.PR_ORGANIZATION_ID_NOW = PR.PR_ORGANIZATION_ID
                WHERE U.ACTIVE = 1 AND U.USER_ID = @USER_ID ";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "USER_ID", DbType.String, UserId);
            _ftsMain.DbMain.AddParameter(cmd, "EMPLOYEE_STATUS_ID", DbType.String, Status);
            List<UserInfo> users = await _ftsMain.DbMain.LoadEntitiesAsync<UserInfo>(cmd);
            if(users != null && users.Count > 0)
            {
                return users[0];
            }
            return null;
        }

        public async Task<PasswordPolicyModel?> GetPasswordPolicyAsync()
        {
            string sql = @"SELECT TOP 1 
                    MIN_LENGTH, MAX_LENGTH,
                    REQUIRE_UPPERCASE, REQUIRE_LOWERCASE,
                    REQUIRE_NUMBER, REQUIRE_SPECIAL_CHAR,
                    ALLOWED_SPECIAL_CHARS, MAX_REPEATED_CHARS,
                    DISALLOW_USERNAME
                  FROM SYS_PASSWORD_POLICY
                  WHERE IS_ACTIVE = 1";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            List<PasswordPolicyModel> list = await _ftsMain.DbMain.LoadEntitiesAsync<PasswordPolicyModel>(cmd);
            return list?.FirstOrDefault();
        }

        public Task<bool> CheckPasswordHistoryAsync(string userId, string encryptedPassword)
        {
            string sql = @"SELECT TOP 3 PASSWORD_HASH 
                           FROM PASSWORD_HISTORY 
                           WHERE USER_ID = @USER_ID 
                           ORDER BY CREATED_DATE DESC";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "USER_ID", DbType.String, userId);
            DataTable dt = _ftsMain.DbMain.LoadDataTable(cmd, "PASSWORD_HISTORY");
            foreach (DataRow row in dt.Rows)
            {
                if (row["PASSWORD_HASH"]?.ToString() == encryptedPassword)
                    return Task.FromResult(true); // trùng password cũ
            }
            return Task.FromResult(false);
        }

        public async Task<bool> ChangePasswordAsync(string userId, string encryptedOldPass, string encryptedNewPass, DbTransaction? tran = null)
        {
            // 1. Verify old password
            string sqlCheck = @"SELECT 1 FROM SEC_USER WHERE USER_ID = @USER_ID AND USER_PASSWORD = @OLD_PASSWORD AND ACTIVE = 1";
            DbCommand cmdCheck = _ftsMain.DbMain.CreateCommand(sqlCheck);
            _ftsMain.DbMain.AddParameter(cmdCheck, "USER_ID", DbType.String, userId);
            _ftsMain.DbMain.AddParameter(cmdCheck, "OLD_PASSWORD", DbType.String, encryptedOldPass);
            object? result = await _ftsMain.DbMain.ExecuteScalarAsync(cmdCheck);
            if (result == null || result.ToString() != "1")
                return false;

            // 2. Load Sec_User entity và update bằng Repository.Update
            string sqlLoad = @"SELECT 
                    USER_ID, USER_GROUP_ID, USER_NAME, USER_PASSWORD, EMPLOYEE_ID,
                    CAST(ACTIVE AS SMALLINT) AS ACTIVE,
                    ORGANIZATION_ID, USER_KEY, USER_TYPE,
                    CAST(FIRST_LOGIN AS SMALLINT) AS FIRST_LOGIN,
                    CHANGEPASS_DATE, LIST_USER_GROUP, PR_ORGANIZATION_LIST, ROLE_ID
                FROM SEC_USER 
                WHERE USER_ID = @USER_ID AND ACTIVE = 1";
            DbCommand cmdLoad = _ftsMain.DbMain.CreateCommand(sqlLoad);
            _ftsMain.DbMain.AddParameter(cmdLoad, "USER_ID", DbType.String, userId);
            List<Sec_User> users = await _ftsMain.DbMain.LoadEntitiesAsync<Sec_User>(cmdLoad);
            if (users == null || users.Count == 0)
                return false;

            Sec_User user = users[0];
            user.USER_PASSWORD = encryptedNewPass;
            user.FIRST_LOGIN = 0;
            user.CHANGEPASS_DATE = DateTime.Now;

            await this.Update(user, tran);
            return true;
        }

        public async Task<string> GetWorkEmailAsync(string userId)
        {
            string sql = @"
        SELECT TOP 1 WORK_EMAIL 
        FROM HR_EMPLOYEE_INFO
        LEFT JOIN SEC_USER ON SEC_USER.EMPLOYEE_ID = HR_EMPLOYEE_INFO.EMPLOYEE_ID
        WHERE SEC_USER.USER_ID = @USER_ID";

            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "USER_ID", DbType.String, userId);

            object? result = await _ftsMain.DbMain.ExecuteScalarAsync(cmd);
            return result == null || result == DBNull.Value ? string.Empty : result.ToString()!;
        }

        public async Task<bool> ResetPasswordAsync(string userId, string newPassword, DbTransaction? tran = null)
        {
            Sec_User user = await this.GetById<Sec_User>(userId);
            if (user == null) return false;

            user.USER_PASSWORD = Functions.Encrypt(newPassword);
            user.FIRST_LOGIN = 0;
            user.CHANGEPASS_DATE = DateTime.Now;

            await this.Update(user, tran);
            return true;
        }

        public async Task<List<UserGroupMapping>> GetGroupMappingAsync() 
        {
            string sql = $@" 
                SELECT 
                    S.USER_ID,
                    TRIM(SS.value) AS USER_GROUP_ID
                FROM SEC_USER S
                CROSS APPLY STRING_SPLIT(
                    REPLACE(REPLACE(CONCAT(ISNULL(S.USER_GROUP_ID, ''), ',', ISNULL(S.LIST_USER_GROUP, '')), ':', ','), ',,', ','), 
                    ','
                ) SS
                INNER JOIN SEC_USER_GROUP UG ON UG.USER_GROUP_ID = TRIM(SS.value) AND UG.ACTIVE = 1
                WHERE TRIM(SS.value) <> '' AND S.ACTIVE = 1
                GROUP BY S.USER_ID, TRIM(SS.value)
            ";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            List<UserGroupMapping> result = await _ftsMain.DbMain.LoadEntitiesAsync<UserGroupMapping>(cmd);
            return result;
        }
        public async Task<List<UserEmployeeMapping>> GetUserEmployeeMappingAsync()
        {
            string sql = $@" 
                DECLARE @Now DATETIME = GETDATE();
                SELECT U.USER_ID, U.USER_NAME, U.USER_TYPE, U.EMPLOYEE_ID, I.EMPLOYEE_NAME, U.USER_GROUP_ID, U.FIRST_LOGIN, 
                    U.ORGANIZATION_ID, U.LIST_USER_GROUP, U.PR_ORGANIZATION_LIST, 
                    ORGANIZATION_NAME, ORGANIZATION_NAME_DISPLAY, ORGANIZATION_NAME_SHORT, PARENT_ORGANIZATION_ID,
                    P.POSITION_ID, DP.POSITION_NAME,
                    ADDRESS, MODULE_LIST, UG.ORGANIZATION_LIST, UG.IS_PORTAL,
                    PR.SERVICE_LINE_ID, I.PR_ORGANIZATION_ID_NOW AS PR_ORGANIZATION_ID, PR.PR_ORGANIZATION_NAME,
                    I.EMPLOYEE_STATUS_ID, I.DATE_COMPANY, I.WORK_EMAIL, I.MOBILE_PHONE, SIGN.MY_SIGN_USER_ID
                FROM SEC_USER U
                INNER JOIN DM_ORGANIZATION ON DM_ORGANIZATION.ORGANIZATION_ID = U.ORGANIZATION_ID
                LEFT JOIN SEC_USER_GROUP UG ON UG.USER_GROUP_ID = U.USER_GROUP_ID
                INNER JOIN HR_EMPLOYEE_INFO I ON I.EMPLOYEE_ID = U.EMPLOYEE_ID AND I.EMPLOYEE_STATUS_ID = 'DLV' 
                    AND (I.START_DATE_STATUS <= @Now)
                    AND (I.START_DATE_POSITION <= @Now)
                    AND (I.START_DATE_CONTRACT <= @Now)
                LEFT JOIN dbo.HR_EMPLOYEE_POSITION AS P ON I.EMPLOYEE_ID = P.EMPLOYEE_ID 
                    AND P.IS_CURRENT = 1
                    AND I.START_DATE_POSITION = P.START_DATE
                LEFT JOIN DM_POSITION DP ON P.POSITION_ID = DP.POSITION_ID
                LEFT JOIN DM_PR_HR_ORGANIZATION AS PR ON I.PR_ORGANIZATION_ID_NOW = PR.PR_ORGANIZATION_ID
                LEFT JOIN HR_EMPLOYEE_SIGN AS SIGN ON SIGN.EMPLOYEE_ID = U.EMPLOYEE_ID
                WHERE U.ACTIVE = 1
            ";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            List<UserEmployeeMapping> result = await _ftsMain.DbMain.LoadEntitiesAsync<UserEmployeeMapping>(cmd);
            return result;
        }

    }
}
