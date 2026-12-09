using Azure.Core;
using Main.Utilities;
using FTSvnWeb.Server.Base.Scoped;
using FTSvnWeb.Server.Base.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http.Headers;
using System.Reflection;
using System.Security;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static FTSvnWeb.Server.Base.Singleton.ConfigService;
using static FTSvnWeb.Server.Base.Singleton.UserData;
using static System.Net.WebRequestMethods;

namespace FTSvnWeb.Server.Base.Singleton
{
    public class JsInteropStatic
    {
        private static IServiceProvider? _serviceProvider;
        public static void Initialize(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }
        [JSInvokable]
        public static string GetToday()
        {
            return DateTime.Today.ToString("yyyy-MM-dd");
        }
        [JSInvokable]
        public static FirebaseClientSettings GetFirebaseClientSDK()
        {
            if (_serviceProvider == null)
            {
                throw new InvalidOperationException("JsInteropBridge chưa được khởi tạo.");
            }
            SystemVarService systemVars = _serviceProvider.GetRequiredService<SystemVarService>();
            // Lấy dịch vụ ConfigService từ service provider
            var configService = _serviceProvider.GetRequiredService<ConfigService>();
            FirebaseClientSettings clientSDK = configService.GetFirebaseClientSDK();
            try
            {
                if (systemVars.list.TryGetValue("FCM_API_BLOCK", out object? value))
                {
                    if (value != null)
                    {
                        bool fcmApiBlock = Convert.ToBoolean(value);
                        clientSDK = clientSDK with { fcmApiBlock = fcmApiBlock };
                    }
                }
            }
            catch { }
            return clientSDK;
        }

        [JSInvokable]
        public static string GetConfigDefault()
        {
            if (_serviceProvider == null)
            {
                throw new InvalidOperationException("JsInteropBridge chưa được khởi tạo.");
            }
            // Lấy dịch vụ ConfigService từ service provider
            var configService = _serviceProvider.GetRequiredService<ConfigService>();
            return JsonConvert.SerializeObject(configService.Default);
        }

        [JSInvokable]
        public static string GetLanguage()
        {
            if (_serviceProvider == null)
            {
                throw new InvalidOperationException("JsInteropBridge chưa được khởi tạo.");
            }
            // Lấy dịch vụ ConfigService từ service provider
            var languageService = _serviceProvider.GetRequiredService<LanguageService>();
            return JsonConvert.SerializeObject(languageService.lang);
        }

        [JSInvokable]
        public static string SetLanguage(string code, string node, string langPage)
        {
            try
            {
                if (_serviceProvider == null)
                {
                    throw new InvalidOperationException("JsInteropBridge chưa được khởi tạo.");
                }
                // Lấy dịch vụ ConfigService từ service provider
                var languageService = _serviceProvider.GetRequiredService<LanguageService>();
                languageService.SetLanguage(code, node, langPage);
            }
            catch (JSException)
            {
                throw;
            }
            return "";
        }
        [JSInvokable]
        public static string SetLanguageValue(string code, string node, string key, string value)
        {
            try
            {
                if (_serviceProvider == null)
                {
                    throw new InvalidOperationException("JsInteropBridge chưa được khởi tạo.");
                }
                // Lấy dịch vụ ConfigService từ service provider
                var languageService = _serviceProvider.GetRequiredService<LanguageService>();
                _ = languageService.SetLanguageValueAsync(code, node, key, value);
            }
            catch (JSException)
            {
                throw;
            }
            return "";
        }

        #region Hàm liên quan đến Lưu thông tin UserData
        /// <summary>
        /// Hàm lấy thông tin người dùng UserData
        /// </summary>
        /// <param name="UserId"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="Exception"></exception>
        public static async Task<UserData> GetUserData(string UserId)
        {
            try
            {
                if (_serviceProvider == null)
                {
                    throw new InvalidOperationException("JsInteropStatic chưa được khởi tạo.");
                }

                if (string.IsNullOrEmpty(UserId))
                {
                    throw new ArgumentException("UserId không được để trống.", nameof(UserId));
                }


                // Lấy IWebHostEnvironment từ service provider
                IWebHostEnvironment? env = _serviceProvider.GetService<IWebHostEnvironment>();
                if (env == null)
                {
                    throw new InvalidOperationException("Không thể lấy IWebHostEnvironment.");
                }
                string contentGet = string.Empty;
                // Tạo đường dẫn đến thư mục UserData bên trong App_Data
                string userDataPath = Path.Combine(env.ContentRootPath, "App_Data", "UserData", UserId);
                // Tạo đường dẫn file cụ thể, ví dụ user_data.json
                string filePath = Path.Combine(userDataPath, $@"{UserId}.json");
                if (System.IO.File.Exists(filePath))
                {
                    contentGet = await System.IO.File.ReadAllTextAsync(filePath);
                    if (!string.IsNullOrEmpty(contentGet))
                    {
                        contentGet = Functions.Decompress(contentGet);
                    }
                    else
                    {
                        contentGet = JsonConvert.SerializeObject(new UserData());
                    }
                }
                else
                {
                    contentGet = JsonConvert.SerializeObject(new UserData());
                }
                UserData userDataSet = JsonConvert.DeserializeObject<UserData>(contentGet)!;
                return userDataSet;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        /// <summary>
        /// Lưu dữ liệu người dùng bao gồm menu đã khởi tạo, phân quyền truy cập URL và phân quyền thực thi
        /// </summary>
        /// <param name="UserId">Mã người dùng</param>
        /// <param name="sys_menu">bảng danh sách menu</param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public static async Task SaveUserData(string UserId, DataTable sys_menu)
        {
            try
            {
                // Khởi tạo menu
                string navMenuStr = InitMenu(sys_menu);

                // Lọc bỏ các dòng trùng lặp và những dòng không có SEF_URL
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
                // Lưu thông tin phân quyền thực thi
                Dictionary<string, bool> ExcuteMenu = sys_permission.AsEnumerable()
                    .ToDictionary(
                        row => row.Field<string>("MENU_ID")!,
                        row => row.Field<long>("IS_EXECUTE") == 1
                    );

                await SaveUserData(UserId, new UserData() { navMenu = navMenuStr, AccessUrl = AccessUrl, ExcuteMenu = ExcuteMenu, sys_keyword = JsonConvert.SerializeObject(sys_permission) });
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        /// <summary>
        /// Hàm lưu dữ liệu người dùng userData
        /// </summary>
        /// <param name="UserId"></param>
        /// <param name="userData"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="Exception"></exception>
        private static async Task SaveUserData(string UserId, UserData userData)
        {
            try
            {
                if (_serviceProvider == null)
                {
                    throw new InvalidOperationException("JsInteropStatic chưa được khởi tạo.");
                }

                if (string.IsNullOrEmpty(UserId))
                {
                    throw new ArgumentException("UserId không được để trống.", nameof(UserId));
                }


                // Lấy IWebHostEnvironment từ service provider
                IWebHostEnvironment? env = _serviceProvider.GetService<IWebHostEnvironment>();
                if (env == null)
                {
                    throw new InvalidOperationException("Không thể lấy IWebHostEnvironment.");
                }
                // Tạo đường dẫn đến thư mục UserData bên trong App_Data
                string userDataPath = Path.Combine(env.ContentRootPath, "App_Data", "UserData", UserId);

                // Tạo thư mục nếu nó chưa tồn tại
                if (!Directory.Exists(userDataPath))
                {
                    Directory.CreateDirectory(userDataPath);
                }
                string contentGet = string.Empty;
                // Tạo đường dẫn file cụ thể, ví dụ user_data.json
                string filePath = Path.Combine(userDataPath, $@"{UserId}.json");
                if (System.IO.File.Exists(filePath))
                {
                    contentGet = await System.IO.File.ReadAllTextAsync(filePath);
                    if (!string.IsNullOrEmpty(contentGet))
                    {
                        contentGet = Functions.Decompress(contentGet);
                    }
                    else
                    {
                        contentGet = JsonConvert.SerializeObject(new UserData());
                    }
                }
                else
                {
                    contentGet = JsonConvert.SerializeObject(new UserData());
                }
                UserData userDataSet = new UserData();
                try
                {
                    userDataSet = JsonConvert.DeserializeObject<UserData>(contentGet)!;
                }
                catch { }


                // Dùng vòng for với Reflection để cập nhật thuộc tính
                // Lấy tất cả thuộc tính của đối tượng UserData mới
                PropertyInfo[] properties = typeof(UserData).GetProperties(BindingFlags.Public | BindingFlags.Instance);

                foreach (PropertyInfo property in properties)
                {
                    // Lấy giá trị từ đối tượng mới (userData)
                    object newValue = property.GetValue(userData)!;
                    if (newValue != null && !string.IsNullOrEmpty((newValue.ToString() ?? string.Empty).Trim()))
                    {
                        // Điều này sẽ cập nhật từng thuộc tính một
                        property.SetValue(userDataSet, newValue);
                    }
                }
                string compress = string.Empty;
                string contentSet = JsonConvert.SerializeObject(userDataSet);
                if (!string.IsNullOrEmpty(contentSet))
                {
                    compress = Functions.Compress(contentSet);
                }
                await System.IO.File.WriteAllTextAsync(filePath, compress);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        /// <summary>
        /// Hàm lưu dữ liệu người dùng theo Key, Value
        /// </summary>
        /// <param name="UserId"></param>
        /// <param name="Key"></param>
        /// <param name="Data"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="Exception"></exception>
        public static async Task SaveUserData(string UserId, string Key, string Data)
        {
            try
            {
                if (_serviceProvider == null)
                {
                    throw new InvalidOperationException("JsInteropStatic chưa được khởi tạo.");
                }

                if (string.IsNullOrEmpty(UserId))
                {
                    throw new ArgumentException("UserId không được để trống.", nameof(UserId));
                }
                // Dùng Reflection để tìm thuộc tính từ tên `key`
                PropertyInfo? property = typeof(UserData).GetProperty(Key, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
                // Kiểm tra xem thuộc tính có tồn tại không
                if (property == null)
                {
                    throw new ArgumentException($"Key '{Key}' không tồn tại trong class UserData.");
                }

                // Lấy IWebHostEnvironment từ service provider
                IWebHostEnvironment? env = _serviceProvider.GetService<IWebHostEnvironment>();
                if (env == null)
                {
                    throw new InvalidOperationException("Không thể lấy IWebHostEnvironment.");
                }
                //// Tạo đường dẫn đến thư mục UserData bên trong App_Data
                //string appDataPath = Path.Combine(Env.ContentRootPath, "App_Data");
                string userDataPath = Path.Combine(env.ContentRootPath, "App_Data", "UserData", UserId);

                // Tạo thư mục nếu nó chưa tồn tại
                if (!Directory.Exists(userDataPath))
                {
                    Directory.CreateDirectory(userDataPath);
                }
                string contentGet = string.Empty;
                // Tạo đường dẫn file cụ thể, ví dụ user_data.json
                string filePath = Path.Combine(userDataPath, $@"{UserId}.json");
                if (System.IO.File.Exists(filePath))
                {
                    contentGet = await System.IO.File.ReadAllTextAsync(filePath);
                    if (!string.IsNullOrEmpty(contentGet))
                    {
                        contentGet = Functions.Decompress(contentGet);
                    }
                    else
                    {
                        contentGet = JsonConvert.SerializeObject(new UserData());
                    }
                }
                else
                {
                    contentGet = JsonConvert.SerializeObject(new UserData());
                }
                UserData userDataSet = JsonConvert.DeserializeObject<UserData>(contentGet)!;

                // Gán giá trị mới cho thuộc tính
                property.SetValue(userDataSet, Data);

                string compress = string.Empty;
                string contentSet = JsonConvert.SerializeObject(userDataSet);
                if (!string.IsNullOrEmpty(contentSet))
                {
                    compress = Functions.Compress(contentSet);
                }
                await System.IO.File.WriteAllTextAsync(filePath, compress);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
        #region Hàm khởi tạo menu 
        public static string InitMenu(DataTable dt)
        {
            string menu = string.Empty;
            Dictionary<string, Menulevel1> level1 = new Dictionary<string, Menulevel1>();
            if (dt != null)
            {
                DataRow[] lv1 = dt.Select("ACTIVE = 1 AND MENU_LEVEL = 1 AND MENU_GROUP = 'PORTAL' AND MENU_TAG <> '' ", " MENU_TAG, MENU_LEVEL, MENU_ORDER ");
                foreach (DataRow ro1 in lv1)
                {
                    string key1 = ro1["MENU_ID"].ToString()!;
                    if (!string.IsNullOrEmpty(key1))
                    {
                        if (!level1.ContainsKey(key1))
                        {
                            Dictionary<string, Menulevel2> level2 = new Dictionary<string, Menulevel2>();
                            DataRow[] lv2 = dt.Select("ACTIVE = 1 AND MENU_GROUP = 'PORTAL' AND MENU_LEVEL = 2 AND PARENT_ID = '" + key1 + "'");
                            foreach (DataRow ro2 in lv2)
                            {
                                string key2 = ro2["MENU_ID"].ToString()!;
                                if (!string.IsNullOrEmpty(key2))
                                {
                                    if (!level2.ContainsKey(key2))
                                    {
                                        Dictionary<string, Menulevel3> level3 = new Dictionary<string, Menulevel3>();
                                        DataRow[] lv3 = dt.Select("ACTIVE = 1 AND MENU_GROUP = 'PORTAL' AND MENU_LEVEL = 3 AND PARENT_ID = '" + key2 + "'");
                                        foreach (DataRow ro3 in lv3)
                                        {
                                            string key3 = ro3["MENU_ID"].ToString()!;
                                            if (!string.IsNullOrEmpty(key3))
                                            {
                                                if (!level3.ContainsKey(key3))
                                                {
                                                    Menulevel3 menulevel3 = new Menulevel3()
                                                    {
                                                        MENU_ID = key3,
                                                        MENU_TAG = ro3["MENU_TAG"].ToString()!,
                                                        SEF_URL = ro3["SEF_URL"].ToString()!,
                                                        MENU_CODE = ro3["MENU_CODE"].ToString()!,
                                                        MENU_TITLE = ro3["MENU_TITLE"].ToString()!,
                                                        MENU_ICON = ro3["MENU_ICON"].ToString()!,
                                                    };
                                                    level3.Add(key3, menulevel3);
                                                }

                                            }
                                        }
                                        Menulevel2 menulevel2 = new Menulevel2()
                                        {
                                            MENU_ID = key2,
                                            MENU_TAG = ro2["MENU_TAG"].ToString()!,
                                            SEF_URL = ro2["SEF_URL"].ToString()!,
                                            MENU_CODE = ro2["MENU_CODE"].ToString()!,
                                            MENU_TITLE = ro2["MENU_TITLE"].ToString()!,
                                            MENU_ICON = ro2["MENU_ICON"].ToString()!,
                                            level3 = level3
                                        };
                                        level2.Add(key2, menulevel2);
                                    }
                                }
                            }
                            Menulevel1 menulevel1 = new Menulevel1()
                            {
                                MENU_ID = key1,
                                MENU_TAG = ro1["MENU_TAG"].ToString()!,
                                SEF_URL = ro1["SEF_URL"].ToString()!,
                                MENU_CODE = ro1["MENU_CODE"].ToString()!,
                                MENU_TITLE = ro1["MENU_TITLE"].ToString()!,
                                MENU_ICON = ro1["MENU_ICON"].ToString()!,
                                level2 = level2
                            };
                            level1.Add(key1, menulevel1);
                        }
                    }
                    
                }
            }
            if (level1.Count > 0)
            {
                menu = JsonConvert.SerializeObject(level1);
                menu = Functions.Compress(menu);
            }
            return menu;

            //string str = string.Empty;
            //if (dt != null)
            //{
            //    DataRow[] lv1 = dt.Select("ACTIVE = 1 AND MENU_LEVEL = 1 AND MENU_GROUP = 'PORTAL' AND MENU_TAG <> '' ", " MENU_TAG, MENU_LEVEL, MENU_ORDER ");
            //    int maxlength = lv1.Select(x => (x.Field<string>("MENU_TAG") ?? string.Empty).Trim().ToUpper()).Distinct().Where(x => !string.IsNullOrEmpty(x)).Count();
            //    string[] menu_tag = new string[maxlength];
            //    int dem = 0;
            //    foreach (DataRow ro1 in lv1)
            //    {
            //        string tag = (ro1["MENU_TAG"].ToString() ?? string.Empty).Trim().ToUpper();
            //        if (tag.Length > 0)
            //        {
            //            if (Array.IndexOf(menu_tag, tag) == -1)
            //            {
            //                menu_tag[dem] = tag;
            //                str += $@"<li class='side-item side-item-category mt-4'>{tag}</li>";
            //                dem++;
            //            }
            //        }
            //        DataRow[] lv2 = dt.Select("ACTIVE = 1 AND MENU_GROUP = 'PORTAL' AND MENU_LEVEL = 2 AND PARENT_ID = '" + ro1["MENU_ID"] + "'");
            //        if (lv2.Length <= 0)
            //        {
            //            string href = string.IsNullOrEmpty((ro1["SEF_URL"].ToString() ?? string.Empty).Trim()) ? "#" : $@"/{ro1["SEF_URL"].ToString()}";
            //            str += $@"<li class='slide'>
            //                <a id='{ro1["MENU_ID"]}' class='side-menu__item' data-bs-toggle='slide' data-sefurl='{ro1["SEF_URL"]}' href='{href}'>
            //                    <i class='{ro1["MENU_ICON"]} sidemenu_icon'></i>
            //                    <span class='side-menu__label'>
            //                        <span tkey='mnu_code_{ro1["MENU_ID"]}' class='menu-code'>{ro1["MENU_CODE"]}</span>&nbsp;
            //                        <span tkey='mnu_title_{ro1["MENU_ID"]}' class='nav-list'>{ro1["MENU_TITLE"]}</span>
            //                    </span>
            //                </a>
            //                </li>";
            //            continue;
            //        }
            //        else
            //        {
            //            string str1 = string.Empty;
            //            foreach (DataRow ro2 in lv2)
            //            {
            //                DataRow[] lv3 = dt.Select("ACTIVE = 1 AND MENU_GROUP = 'PORTAL' AND MENU_LEVEL = 3 AND PARENT_ID = '" + ro2["MENU_ID"] + "'");
            //                if (lv3.Length <= 0)
            //                {
            //                    str1 += $@"
            //                        <li>
            //                            <a class='slide-item' id='{ro2["MENU_ID"]}' tkey='mnu_{ro2["MENU_ID"]}' data-sefurl='{ro2["SEF_URL"]}' href='/{ro2["SEF_URL"]}'>
            //                                {ro2["MENU_TITLE"]}
            //                            </a>
            //                        </li>
            //                    ";
            //                    continue;
            //                }
            //                else
            //                {
            //                    string str2 = string.Empty;
            //                    foreach (DataRow ro3 in lv3)
            //                    {
            //                        str2 += $@"
            //                            <li>
            //                                <a class='sub-slide-item' id='{ro3["MENU_ID"]}' tkey='mnu_{ro3["MENU_ID"]}' data-sefurl='{ro3["SEF_URL"]}' href='/{ro3["SEF_URL"]}'>
            //                                    {ro3["MENU_TITLE"]}
            //                                </a>
            //                            </li>";
            //                    }
            //                    str1 += $@"
            //                        <li class='sub-slide'>
            //                            <a class='sub-side-menu__item' data-bs-toggle='sub-slide' href='#'>
            //                                <span class='sub-side-menu__label' tkey='mnu_{ro2["MENU_ID"]}'>{ro2["MENU_TITLE"]}</span>
            //                                <i class='sub-angle fa fa-angle-right'></i>
            //                            </a>
            //                            <ul class='sub-slide-menu'>{str2}</ul>
            //                        </li>";
            //                }
            //            }
            //            str += $@"
            //            <li class='slide'>
            //                <a class='side-menu__item' data-bs-toggle='slide' href='#'>
            //                    <i class='{ro1["MENU_ICON"]} sidemenu_icon'></i>
            //                    <span class='side-menu__label'>
            //                        <span tkey='mnu_code_{ro1["MENU_ID"]}' class='menu-code'>{ro1["MENU_CODE"]}</span>&nbsp;
            //                        <span tkey='mnu_title_{ro1["MENU_ID"]}' class='nav-list'>{ro1["MENU_TITLE"]}</span>
            //                    </span>
            //                    <i class='angle fa fa-angle-right'></i>
            //                </a>
            //                <ul class='slide-menu'>{str1}</ul>
            //            </li>";
            //        }
            //    }
            //    str = str + string.Empty;
            //}
            //if (!string.IsNullOrEmpty(str))
            //{
            //    str = Functions.Compress(str);
            //}
            //return str;
        }
        #endregion
        #region Hàm xác thực và truy cập phân quyền URL
        public static Task<(bool IsAccessible, MenuAccess? MenuAccess)> Access(SessionService Session, string Url)
        {
            try
            {
                if(string.IsNullOrEmpty(Url) || Url == "/" || Url == "login" || Url == "/login")
                {
                    //ConfigService configService = _serviceProvider?.GetRequiredService<ConfigService>()!;
                    //string homePage = configService?.GetAppSetting("HomePage")!;
                    //if (string.IsNullOrEmpty(homePage)){
                    //    homePage = "e-dashboard";
                    //}
                    //Url = homePage;
                    /* mặc định trang login là rỗng hoặc "/" hoặc "/login" */
                }
                else if (Url == "index")
                {
                    ConfigService configService = _serviceProvider?.GetRequiredService<ConfigService>()!;
                    string homePage = configService?.GetAppSetting("HomePage")!;
                    if (string.IsNullOrEmpty(homePage))
                    {
                        homePage = "e-dashboard";
                    }
                    Url = homePage;
                }
                if (Session != null && Session.AccessUrl.Count > 0)
                {
                    if (Session.AccessUrl.TryGetValue(Url, out MenuAccess? obAccess))
                    {
                        if (obAccess != null)
                        {
                            Session.MENU_ID = obAccess.MENU_ID;
                            return Task.FromResult<(bool IsAccessible, MenuAccess? MenuAccess)>((obAccess.IS_VIEW, obAccess));
                        }
                    }
                }
            }
            catch { }
            return Task.FromResult<(bool IsAccessible, MenuAccess? MenuAccess)>((false, null));
        }
        public static async Task<(bool IsAccessible, MenuAccess? MenuAccess)> Access(string UserId, string Url)
        {
            try
            {
                UserData userData = await GetUserData(UserId);
                if (userData != null && userData.AccessUrl.Count > 0)
                {
                    if (userData.AccessUrl.TryGetValue(Url, out MenuAccess? obAccess))
                    {
                        if (obAccess != null)
                        {
                            return (obAccess.IS_VIEW, obAccess);
                        }
                    }
                }
            }
            catch { }
            return (false, null);
        }
        #endregion

    }

    /// <summary>
    /// Dữ liệu người dùng lưu trữ trong file JSON
    /// </summary>
    public class UserData
    {
        [SetsRequiredMembers]
        public UserData()
        {
            navMenu = string.Empty;
            AccessUrl = new Dictionary<string, MenuAccess>();
            ExcuteMenu = new Dictionary<string, bool>();
            sys_keyword = string.Empty;
        }
        public record MenuAccess(string MENU_ID, bool IS_VIEW);
         
        /// <summary>
        /// Menu đã được khởi tạo dạng HTML
        /// </summary>
        public required string navMenu { get; set; }
        public required Dictionary<string, MenuAccess> AccessUrl { get; set; }
        public required Dictionary<string, bool> ExcuteMenu { get; set; }
        /// <summary>
        /// Danh sách quyền của menu dạng JSON
        /// </summary>
        public required string sys_keyword { get; set; }
    }

    public class Menulevel1
    {
        public string MENU_ID { get; set; } = string.Empty;
        public string MENU_TAG { get; set; } = string.Empty;
        public string SEF_URL { get; set; } = string.Empty;
        public string MENU_CODE { get; set; } = string.Empty;
        public string MENU_TITLE { get; set; } = string.Empty;
        public string MENU_ICON { get; set; } = string.Empty;
        public Dictionary<string, Menulevel2> level2 = new Dictionary<string, Menulevel2>();


    }
    public class Menulevel2
    {
        public string MENU_ID { get; set; } = string.Empty;
        public string MENU_TAG { get; set; } = string.Empty;
        public string SEF_URL { get; set; } = string.Empty;
        public string MENU_CODE { get; set; } = string.Empty;
        public string MENU_TITLE { get; set; } = string.Empty;
        public string MENU_ICON { get; set; } = string.Empty;
        public Dictionary<string, Menulevel3> level3 = new Dictionary<string, Menulevel3>();

    }
    public class Menulevel3
    {
        public string MENU_ID { get; set; } = string.Empty;
        public string MENU_TAG { get; set; } = string.Empty;
        public string SEF_URL { get; set; } = string.Empty;
        public string MENU_CODE { get; set; } = string.Empty;
        public string MENU_TITLE { get; set; } = string.Empty;
        public string MENU_ICON { get; set; } = string.Empty;
    }

}
