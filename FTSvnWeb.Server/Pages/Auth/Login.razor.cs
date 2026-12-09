using Newtonsoft.Json;
using System.Data;
using System.Net.Http.Headers;
using System.Text;
using System.IO.Compression;
using FTSvnWeb.Server.Base.Utilities;
using System.Security.AccessControl;
using FTSvnWeb.Server.Base.Singleton;
using Microsoft.JSInterop;
using static FTSvnWeb.Server.Base.Singleton.UserData;
using Share.Auth;

namespace FTSvnWeb.Server.Pages.Auth
{
    public partial class Login
    {
        private string navMenuStr = string.Empty;
        private async Task<Dictionary<string, MenuAccess>> GetTableMenu()
        {
            try
            {
                // Tạo một chuỗi chứa tất cả các phần tử, phân cách bằng dấu phẩy
                string combined = string.Join(",", Session.USER_GROUP_ID, Session.LIST_USER_GROUP);

                // Tách chuỗi, bỏ khoảng trắng, lấy giá trị duy nhất và gộp lại
                string user_group = string.Join(",", combined
                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => s.Trim())
                    .Distinct());

                if (string.IsNullOrEmpty(user_group))
                {
                    throw new ArgumentException("Nhóm người dùng Không được rỗng.", nameof(user_group));
                }
                if (!string.IsNullOrEmpty(Session.Token))
                {
                    // Thực hiện cuộc gọi API
                    var response = await Http.GetAsync($@"/api/NavMenu?user_group={Uri.EscapeDataString(user_group)}");
                    // Kiểm tra phản hồi từ API
                    if (response.IsSuccessStatusCode)
                    {
                        Result? apiResponse = await response.Content.ReadFromJsonAsync<Result>();
                        if (apiResponse != null)
                        {
                            DataTable sys_menu = JsonConvert.DeserializeObject<DataTable>(apiResponse.Data.ToString())!;
                            // Khởi tạo Html navMenu 
                            _ = IJSRuntime.InvokeVoidAsync("AppStorage.setLocal", new { मेनू = JsInteropStatic.InitMenu(sys_menu) });

                            DataTable? sys_permission = sys_menu.DefaultView.ToTable(true, "MENU_ID", "SEF_URL", "KEYWORD", "IS_VIEW", "IS_EXECUTE", "MENU_LEVEL");
                            sys_permission.DefaultView.RowFilter = "SEF_URL IS NOT NULL AND SEF_URL <> ''";
                            sys_permission = sys_permission.DefaultView.ToTable(true);
                            // Lưu thông tin phân quyền truy cập URL
                            Dictionary<string, MenuAccess> AccessUrl = sys_permission.AsEnumerable()
                                .Where(row => row.Field<long>("IS_VIEW") == 1)
                                .GroupBy(row => row.Field<string>("SEF_URL")!)
                                .ToDictionary(
                                    group => group.Key,
                                    group => {
                                        var firstRow = group.OrderByDescending(r => r.Field<long>("MENU_LEVEL")).First();
                                        return new MenuAccess(
                                            MENU_ID: firstRow.Field<string>("MENU_ID")!,
                                            IS_VIEW: firstRow.Field<long>("IS_VIEW") == 1
                                        );
                                    }
                                );
                            return AccessUrl;
                        }
                    }
                    else
                    {
                        var errorContent = await response.Content.ReadAsStringAsync();
                        throw new Exception($"{response.StatusCode} - {errorContent}");
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
            return new Dictionary<string, MenuAccess>();
        }
        
        
    }
}
