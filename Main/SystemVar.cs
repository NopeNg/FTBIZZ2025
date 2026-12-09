/*
 * Date Created: 27/11/2025
 * Created By: bao.nguyen
 * Email: bao.nguyen@ftsvn.com
 */
using Main.Dtos;
using Main.Utilities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Collections.Concurrent;
using System.Data;
namespace Main
{
    public class SystemVar
    {
        private readonly FTSMain _ftsMain;
        public ConcurrentDictionary<string, object> list { get; set; } = new ConcurrentDictionary<string, object>();
        //public DataTable Dm_Job_Tran { get; set; } = new DataTable();

        public SystemVar(FTSMain main)
        {
            _ftsMain = main;
        }
        //public void LoadData()
        //{
        //    using (var connection = new SqlConnection(_ftsMain.DbMain.connectionString))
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
        //                list[key] = value;
        //            }
        //        }
        //    }
        //}
        //public ConcurrentDictionary<string, object> GetByHashSet(HashSet<string> hashlist)
        //{
        //    ConcurrentDictionary<string, object> result = new ConcurrentDictionary<string, object>();
        //    if (hashlist == null || !hashlist.Any()) return result;
        //    foreach (var key in hashlist)
        //    {
        //        if (_ftsMain.systemVar.list.TryGetValue(key, out var val) && val != null)
        //        {
        //            result.TryAdd(key, val);
        //        }
        //    }
        //    return result;
        //}
        public static void RunConfiguration(IConfiguration configuration)
        {
            var ApiRouteMode = configuration["ApiRouteMode"] ?? "All";
            
            DbMain tempMain = new DbMain(configuration);
            using (var connection = new SqlConnection(tempMain.connectionString))
            {
                connection.Open();

                // Câu lệnh SQL để lấy dữ liệu
                string query = "SELECT TOP 1 USER_ID, PASSWORD, JWT_SECURITY_KEY, FIRE_BASE_ADMIN FROM SEC_USER_API";
                using (var command = new SqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string Client = reader.IsDBNull(0) ? string.Empty : reader.GetString(0); // Cột Key
                        string Secret = reader.IsDBNull(1) ? string.Empty : reader.GetString(1); // Cột Value
                        string JwtSecurityKey = reader.IsDBNull(2) ? string.Empty : reader.GetString(2);
                        string firebaseAdmin = reader.IsDBNull(3) ? string.Empty : reader.GetString(3);
                        configuration["FtsvnTenant:Client"] = Client;
                        configuration["FtsvnTenant:Secret"] = Secret;
                        configuration["FtsvnTenant:JwtSecurityKey"] = JwtSecurityKey;
                        
                        configuration["firebaseAdmin"] = firebaseAdmin;
                        try
                        {
                            FireBaseCache.Admin = JsonConvert.DeserializeObject<FireBase_Admin>(Functions.DecryptRfc2898(firebaseAdmin) ?? string.Empty) ?? new();
                        }
                        catch { }                        
                    }
                }
            }
            if (ApiRouteMode == "APICustomer")
            {
                using (var connection = new SqlConnection(tempMain.connectionString))
                {
                    connection.Open();

                    // Câu lệnh SQL để lấy dữ liệu
                    string query = "SELECT CUSTOMER_ID, FIRE_BASE_ADMIN FROM MOBI_CONFIG_API_CUSTOMER ";
                    using (var command = new SqlCommand(query, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string customerId = reader.IsDBNull(0) ? string.Empty : reader.GetString(0); // Cột Key
                            string firebaseJson = reader.IsDBNull(1) ? string.Empty : reader.GetString(1);
                            if (!string.IsNullOrEmpty(customerId) && !string.IsNullOrEmpty(firebaseJson))
                            {
                                try
                                {
                                    // Parse JSON từ DB thành object FireBase_Admin ngay lúc khởi động
                                    FireBase_Admin firebase = JsonConvert.DeserializeObject<FireBase_Admin>(Functions.DecryptRfc2898(firebaseJson ?? string.Empty) ?? string.Empty) ?? new();

                                    if (firebase != null)
                                    {
                                        FireBaseCache.Configs[customerId] = firebase;
                                    }
                                }
                                catch
                                {
                                    // Log lỗi nếu JSON trong DB bị lỗi cú pháp
                                }
                            }
                        }
                    }
                }
            }
        }

    }
}
