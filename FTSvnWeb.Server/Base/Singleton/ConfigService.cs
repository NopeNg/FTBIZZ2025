using Microsoft.JSInterop;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Share.Sys;
using System.Collections.Concurrent;

namespace FTSvnWeb.Server.Base.Singleton
{
    public class ConfigService
    {
        private readonly IConfiguration _configuration;
        private readonly string _rootPath;
        /// <summary>
        /// Cấu hình mặc định hệ thống với json
        /// </summary>
        public ConcurrentDictionary<string, object> Default = new ConcurrentDictionary<string, object>();
        /// <summary>
        /// Cấu hình từng trang web với json
        /// </summary>
        public ConcurrentDictionary<string, Dictionary<string, object>> Page = new ConcurrentDictionary<string, Dictionary<string, object>>();
        /// <summary>
        /// Cache Cấu hình grid chung cho toàn user
        /// </summary>
        public ConcurrentDictionary<string, List<Sys_GridModel>> SysGrid = new ConcurrentDictionary<string, List<Sys_GridModel>>();

        public ConfigService(IConfiguration configuration, IWebHostEnvironment env)
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
            _rootPath = env?.ContentRootPath ?? string.Empty;
            if (env != null)
            {
                InitializePage(env);
                InitializeDefault(env);
            }
            
        }

        // Hàm ví dụ để lấy giá trị config
        public string GetAppSetting(string key)
        {
            return _configuration[key]!;
        }
        public record FirebaseClientSettings(
            bool fcmApiBlock,
            string apiKey,
            string authDomain,
            string databaseURL,
            string projectId,
            string storageBucket,
            string messagingSenderId,
            string appId,
            string measurementId,
            string vapidKey
        );
        public FirebaseClientSettings GetFirebaseClientSDK(string key = "FirebaseClientSDK")
        {
            FirebaseClientSettings clienSDK = _configuration.GetSection(key).Get<FirebaseClientSettings>()!;
            return clienSDK;
        }

        /// <summary>
        /// Khởi tạo cấu hình mặc định
        /// </summary>
        /// <param name="env"></param>
        /// <exception cref="InvalidOperationException"></exception>
        public async void InitializeDefault(IWebHostEnvironment env)
        {
            string langfile = "default";
            // Lấy IWebHostEnvironment từ service provider
            if (env == null)
            {
                throw new InvalidOperationException("Không thể lấy IWebHostEnvironment.");
            }
            // Tạo đường dẫn đến thư mục UserData bên trong App_Data
            string langPath = Path.Combine(env.ContentRootPath, "App_Data", "default");
            // Tạo thư mục nếu nó chưa tồn tại
            if (!Directory.Exists(langPath))
            {
                Directory.CreateDirectory(langPath);
            }
            // Tạo đường dẫn file cụ thể
            string filePath = Path.Combine(langPath, $@"{langfile}.json");
            if (File.Exists(filePath))
            {
                string jsontext = await File.ReadAllTextAsync(filePath);
                Default = JsonConvert.DeserializeObject<ConcurrentDictionary<string, object>>(jsontext)!;
            }
            else
            {
                await File.WriteAllTextAsync(filePath, JsonConvert.SerializeObject(Default));
            }
        }
        /// <summary>
        /// Khởi tạo cấu hình thư mục page cho từng trang
        /// </summary>
        /// <param name="env"></param>
        /// <exception cref="InvalidOperationException"></exception>
        public void InitializePage(IWebHostEnvironment env)
        {
            // Lấy IWebHostEnvironment từ service provider
            if (env == null)
            {
                throw new InvalidOperationException("Không thể lấy IWebHostEnvironment.");
            }
            // Tạo đường dẫn đến thư mục UserData bên trong App_Data
            string langPath = Path.Combine(env.ContentRootPath, "App_Data", "page");
            // Tạo thư mục nếu nó chưa tồn tại
            if (!Directory.Exists(langPath))
            {
                Directory.CreateDirectory(langPath);
            }
        }

        public async Task SyncDefault(string key, object value)
        {
            string langfile = "default";
            // Tạo đường dẫn đến thư mục UserData bên trong App_Data
            string langPath = Path.Combine(_rootPath, "App_Data", "default");
            // Tạo thư mục nếu nó chưa tồn tại
            if (Directory.Exists(langPath))
            {
                // Tạo đường dẫn file cụ thể
                string filePath = Path.Combine(langPath, $@"{langfile}.json");
                if (File.Exists(filePath))
                {
                    Default.AddOrUpdate(key, value, (k, oldValue) =>
                    {
                        // 1. Chuyển giá trị cũ và giá trị mới về JObject để thao tác
                        var oldJObject = JObject.FromObject(oldValue);
                        var newJObject = JObject.FromObject(value);

                        // 2. Merge newJObject vào oldJObject
                        // Mặc dù merge, nhưng các key trùng nhau trong newJObject sẽ ghi đè vào oldJObject
                        // Các key chỉ có ở oldJObject sẽ được giữ nguyên
                        oldJObject.Merge(newJObject, new JsonMergeSettings
                        {
                            MergeArrayHandling = MergeArrayHandling.Union
                        });

                        // 3. Trả về object đã được gộp dữ liệu
                        return oldJObject.ToObject<object>()!;
                    });
                    await File.WriteAllTextAsync(filePath, JsonConvert.SerializeObject(Default));
                }
            }
        }
    }
}
