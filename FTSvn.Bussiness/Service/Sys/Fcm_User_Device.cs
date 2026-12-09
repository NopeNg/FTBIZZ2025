using Main;
using Main.Utilities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Data;
using System.Data.Common;
namespace FTSvn.Bussiness.Service.Sys
{
    public class Fcm_User_Device
    {
        private FTSMain FTSMain;
        private DataSet DataSet;
        private DataTable DataTable;
        private string TableName;
        private string Available;
        //public Dictionary<string, object> list { get; set; } = new Dictionary<string, object>();
        //public DataTable Dm_Job_Tran { get; set; } = new DataTable();

        public Fcm_User_Device(FTSMain main, bool isload = false)
        {
            this.FTSMain = main;
            // Tùy chọn: Khởi tạo các cột cho DataTable tại đây nếu cần.
            // Dm_Job_Tran.Columns.Add("Id", typeof(int));
            // Dm_Job_Tran.Columns.Add("JobTitle", typeof(string));
            if (isload)
            {
                //LoadData(main);
            }
        }
        //private void LoadData(FTSMain main)
        //{
        //    using (var connection = new SqlConnection(main.connectionString))
        //    {
        //        connection.Open();

        //        // Câu lệnh SQL để lấy dữ liệu
        //        string query = "SELECT VAR_NAME, VAR_VALUE FROM SYS_SYSTEMVAR";
        //        using (var command = new SqlCommand(query, connection))
        //        using (var reader = command.ExecuteReader())
        //        {
        //            while (reader.Read())
        //            {
        //                string key = reader.GetString(0); // Cột Key
        //                string value = reader.GetString(1); // Cột Value
        //                list.TryAdd(key, value);
        //            }
        //        }
        //    }
        //}

        public void LoadEmptyData()
        {
            string sql = $@" SELECT * FROM FCM_USER_DEVICE
                        WHERE 1=0";
            DbCommand cmd = this.FTSMain.DbMain.CreateCommand(sql);
            this.FTSMain.DbMain.LoadDataSet(cmd, this.DataSet, this.TableName);
            this.DataTable = this.DataSet.Tables[this.TableName]!;
            //this.LoadOtherDm();
        }
        public void LoadData()
        {
            string sql = string.Empty;
            sql = $@" SELECT * FROM FCM_USER_DEVICE ";
            DbCommand cmd = this.FTSMain.DbMain.CreateCommand(sql);
            this.FTSMain.DbMain.LoadDataSet(cmd, this.DataSet, this.TableName);
            this.DataTable = this.DataSet.Tables[this.TableName]!;
        }

        public void DeleteToken(FTSMain FtsMain, string token, string employee_id)
        {
            if (!string.IsNullOrEmpty(token) && !string.IsNullOrEmpty(employee_id))
            {
                bool is_exist = IsExist(FtsMain, token, employee_id);
                if (is_exist)
                {
                    /* Thực hiện xóa token theo điều kiện token và employee_id */

                    //DataRow rowAvailable = this.DataSet.Tables["CHECK_FCM"]?.Rows[0]!;
                    //var rowAvailableJson = JsonConvert.SerializeObject(rowAvailable.ItemArray);
                    //foreach (DataRow row in this.DataTable.Rows)
                    //{
                    //    var rowJson = JsonConvert.SerializeObject(row.ItemArray);
                    //    if (rowJson == rowAvailableJson)
                    //    {
                    //        row.Delete();
                    //        row.EndEdit();
                    //        Available = "delSuccess";
                    //    }
                    //}
                    //base.UpdateData();
                }
                else
                {
                    Available = "unAvailable";
                }
            }
        }
        private void DeleteTokenExpired(string Token)
        {
            string sql = $@" DELETE FROM FCM_USER_DEVICE WHERE FCM_ID = @FCM_ID ";
            DbCommand cmd = this.FTSMain.DbMain.CreateCommand(sql);
            this.FTSMain.DbMain.AddParameter(cmd, "FCM_ID", DbType.String, Token);
            this.FTSMain.DbMain.ExecuteNonQuery(cmd);
        }
        public static void SaveToken(FTSMain FtsMain, string token, string employee_id)
        {
            if (!string.IsNullOrEmpty(token) && !string.IsNullOrEmpty(employee_id))
            {
                bool is_exist = IsExist(FtsMain, token, employee_id);
                if (!is_exist)
                {
                    //Available = "saveSuccess";
                    string sql = $@" INSERT INTO [dbo].[FCM_USER_DEVICE] ([PR_KEY], [EMPLOYEE_ID], [FCM_ID]) VALUES (NEWID(), @EMPLOYEE_ID, @FCM_ID); ";
                    DbCommand cmd = FtsMain.DbMain.CreateCommand(sql);
                    FtsMain.DbMain.AddParameter(cmd, "EMPLOYEE_ID", DbType.String, employee_id);
                    FtsMain.DbMain.AddParameter(cmd, "FCM_ID", DbType.String, token);
                    FtsMain.DbMain.ExecuteNonQuery(cmd);
                }
                else
                {
                    //Available = "Available";
                }
            }
        }
        public static bool IsExist(FTSMain FtsMain, string token, string employee_id)
        {
            string sql = $@"SELECT * FROM FCM_USER_DEVICE WHERE EMPLOYEE_ID = @EMPLOYEE_ID AND FCM_ID = @FCM_ID";
            DbCommand cmd = FtsMain.DbMain.CreateCommand(sql);
            FtsMain.DbMain.AddParameter(cmd, "EMPLOYEE_ID", DbType.String, employee_id);
            FtsMain.DbMain.AddParameter(cmd, "FCM_ID", DbType.String, token);
            DataTable dt = FtsMain.DbMain.LoadDataTable(cmd, "CHECK_FCM");
            if (dt.Rows.Count > 0)
                return true;
            else
                return false;
        }
        public string getTokenById(string employeeId)
        {
            string tokenTaked = string.Empty;
            employeeId = employeeId.Replace(" ", "");
            string sql = "SELECT FCM_ID FROM FCM_USER_DEVICE WHERE " +
                         " EMPLOYEE_ID = @employeeId ";
            DbCommand cmd = this.FTSMain.DbMain.CreateCommand(sql);
            this.FTSMain.DbMain.AddParameter(cmd, "employeeId", DbType.String, employeeId);
            if (this.DataSet.Tables["TOKEN_BY_ID"] != null)
            {
                this.DataSet.Tables["TOKEN_BY_ID"]!.Clear();
            }
            this.FTSMain.DbMain.LoadDataSet(cmd, this.DataSet, "TOKEN_BY_ID");
            DataTable tbl = this.DataSet.Tables["TOKEN_BY_ID"]!;
            if (tbl.Rows.Count > 0)
            {
                foreach (DataRow row in tbl.Rows)
                {
                    tokenTaked += row.ItemArray[0]?.ToString() + ",";
                }
            }
            return tokenTaked;
        }
        public static string getTokenByIds(FTSMain ftsmain, string employee_ids)
        {
            string tokenTaked = string.Empty;
            if (!string.IsNullOrEmpty(employee_ids))
            {
                string sql = $@"SELECT FCM_ID FROM FCM_USER_DEVICE
                            WHERE EMPLOYEE_ID IN {Functions.PopulateString(employee_ids)}";
                DataTable dt = ftsmain.DbMain.LoadDataTable(ftsmain.DbMain.CreateCommand(sql), "FCM_DEVICE");
                if (dt.Rows.Count > 0)
                {
                    List<string> tokens = dt.AsEnumerable().Where(r => !string.IsNullOrEmpty(r.Field<string>("FCM_ID")))
                        .Select(r => r.Field<string>("FCM_ID")).Distinct().ToList()!;
                    tokenTaked = string.Join(",", tokens);
                }
            }
            return tokenTaked;
        }
    }
}
