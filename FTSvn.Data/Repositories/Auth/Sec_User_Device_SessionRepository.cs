using FTSvn.Data.Entities.Auth;
using FTSvn.Data.Entities.Hrm.Hr;
using FTSvn.Data.Repositories.Hrm.Hr;
using Main;
using Main.Dtos;
using Share.Auth;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;
using static FTSvn.Data.Repositories.Hrm.Hr.Hr_Employee_Info_ViewRepository;

namespace FTSvn.Data.Repositories.Auth
{
    public class Sec_User_Device_SessionRepository : Repository<Sec_User_Device_Session>, ISec_User_Device_SessionRepository
    {
        public Sec_User_Device_SessionRepository(FTSMain FtsMain) : base(FtsMain) { }

        public async Task<PageView<Sec_User_Device_SessionModel>> GetDevice(string device_id)
        {
            try
            {
                if (string.IsNullOrEmpty(TableName))
                {
                    throw new Exception("TableName is not defined.");
                }
                if (string.IsNullOrEmpty(device_id))
                {
                    throw new Exception("device is not defined.");
                }

                DbCommand cmd = _ftsMain.DbMain.CreateCommand("");

                _ftsMain.DbMain.AddParameter(cmd, "DEVICE_ID", DbType.String, device_id);
                //_ftsMain.DbMain.AddParameter(cmd, "USER_ID", DbType.String, userID);

                string sqlClause = $@" WHERE DEVICE_ID = @DEVICE_ID ";

                List<Sec_User_Device_SessionModel> Items = new List<Sec_User_Device_SessionModel>();
                // 1. Định nghĩa SQL
                string pagingSql = $@"
                    SELECT *
                    FROM {TableName}    
                    {sqlClause}
                ";
                cmd.CommandText = pagingSql;

                // Tải dữ liệu bằng hàm chung
                Items = await _ftsMain.DbMain.LoadEntitiesAsync<Sec_User_Device_SessionModel>(cmd);

                return new PageView<Sec_User_Device_SessionModel>
                {
                    Total = Items.Count,
                    Items = Items,
                };
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<PageView<Sec_User_Device_SessionModel>> GetDeviceUser(string device_id, string user_id)
        {
            try
            {
                if (string.IsNullOrEmpty(TableName))
                {
                    throw new Exception("TableName is not defined.");
                }
                if (string.IsNullOrEmpty(device_id))
                {
                    throw new Exception("device is not defined.");
                }
                if (string.IsNullOrEmpty(user_id))
                {
                    throw new Exception("user is not defined.");
                }

                DbCommand cmd = _ftsMain.DbMain.CreateCommand("");

                _ftsMain.DbMain.AddParameter(cmd, "DEVICE_ID", DbType.String, device_id);
                _ftsMain.DbMain.AddParameter(cmd, "USER_ID", DbType.String, user_id);

                string sqlClause = $@" WHERE DEVICE_ID = @DEVICE_ID AND USER_ID = @USER_ID ";

                List<Sec_User_Device_SessionModel> Items = new List<Sec_User_Device_SessionModel>();
                // 1. Định nghĩa SQL
                string pagingSql = $@"
                    SELECT *
                    FROM {TableName}    
                    {sqlClause}
                ";
                cmd.CommandText = pagingSql;
                Items = await _ftsMain.DbMain.LoadEntitiesAsync<Sec_User_Device_SessionModel>(cmd);

                return new PageView<Sec_User_Device_SessionModel>
                {
                    Total = Items.Count,
                    Items = Items,
                };
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<PageView<Sec_User_Device_SessionModel>> GetDeviceUserActive(string device_id, string user_id)
        {
            try
            {
                if (string.IsNullOrEmpty(TableName))
                {
                    throw new Exception("TableName is not defined.");
                }
                if (string.IsNullOrEmpty(device_id))
                {
                    throw new Exception("device is not defined.");
                }
                if (string.IsNullOrEmpty(user_id))
                {
                    throw new Exception("user is not defined.");
                }

                DbCommand cmd = _ftsMain.DbMain.CreateCommand("");

                _ftsMain.DbMain.AddParameter(cmd, "DEVICE_ID", DbType.String, device_id);
                _ftsMain.DbMain.AddParameter(cmd, "USER_ID", DbType.String, user_id);

                string sqlClause = $@" WHERE DEVICE_ID = @DEVICE_ID AND USER_ID = @USER_ID AND IS_STATE = 1 ";

                List<Sec_User_Device_SessionModel> Items;
                // 1. Định nghĩa SQL
                string pagingSql = $@"
                    SELECT *
                    FROM {TableName}    
                    {sqlClause}
                ";
                cmd.CommandText = pagingSql;
                Items = await _ftsMain.DbMain.LoadEntitiesAsync<Sec_User_Device_SessionModel>(cmd);
                if(Items == null || Items.Count == 0)
                {
                    return new PageView<Sec_User_Device_SessionModel>
                    {
                        Total = 0,
                        Items = null,
                    };
                }
                return new PageView<Sec_User_Device_SessionModel>
                {
                    Total = Items.Count,
                    Items = Items,
                };
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<bool> DeactivateInvalidFcmAsync(string idlist)
        {
            try
            {
                DbCommand cmd = _ftsMain.DbMain.CreateCommand("");
                _ftsMain.DbMain.AddParameter(cmd, "STR_FCM_TOKEN", DbType.String, idlist ?? string.Empty);
                cmd.CommandText = $@"
                    UPDATE dbo.SEC_USER_DEVICE_SESSION
                    SET IS_STATE = 0
                    WHERE IS_STATE = 1
                      AND FCM_TOKEN IN (SELECT DataStr FROM dbo.FUNCSplitToTable(@STR_FCM_TOKEN))";
                int affectedRows = await _ftsMain.DbMain.ExecuteNonQueryAsync(cmd);
                return affectedRows > 0;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Dictionary<string, string[]>> GetFids(string[] employee_ids)
        {
            string idlist = string.Join(",", employee_ids);
            return await GetFids(idlist);
        }
        public async Task<Dictionary<string, string[]>> GetFids(string employeeStr)
        {
            string sql = $@" 
                SELECT DISTINCT s.EMPLOYEE_ID, FCM_TOKEN as FID
                FROM SEC_USER s
                LEFT JOIN SEC_USER_DEVICE_SESSION deSec ON deSec.USER_ID = s.USER_ID AND IS_STATE = 1 AND FCM_TOKEN IS NOT NULL AND FCM_TOKEN <> ''
                WHERE 
                    s.EMPLOYEE_ID IN (SELECT DataStr FROM dbo.FUNCSplitToTable(@STR_EMPLOYEE))
                    and s.ACTIVE = 1
            ";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "STR_EMPLOYEE", DbType.String, employeeStr ?? string.Empty);
            List<EmployeeFids> result = await _ftsMain.DbMain.LoadEntitiesAsync<EmployeeFids>(cmd);
            return result
                .Where(x => !string.IsNullOrEmpty(x.EMPLOYEE_ID))
                .GroupBy(x => x.EMPLOYEE_ID)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(x => x.FID)
                          .Where(f => !string.IsNullOrEmpty(f)) // Lọc bỏ token null hoặc rỗng nếu có
                          .Distinct()                           // Loại bỏ các token trùng lặp (nếu cần)
                          .ToArray()                            // Chuyển thành mảng string[]
                );
        }

    }
}
