using FTSvnWeb.Server.Base.Singleton;
using FTSvnWeb.Server.Models.Account;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Share.Auth;
using System.Net.Http.Headers;
using static FTSvnWeb.Server.Base.Singleton.ConfigService;
namespace FTSvnWeb.Server.Base.Scoped
{
    public class JsInteropBridge
    {
        private static IServiceProvider? _serviceProvider;
        private readonly HttpClient _httpClient;
        private readonly SessionService _sessionService;
        private readonly IServerManager _serverManager;
        private readonly IHttpContextAccessor _httpContextAccessor;
        // Kho lưu trữ các Component đang hoạt động (tên component -> instance)
        private readonly Dictionary<string, ObjectBaseComponent> _componentRegistry = new();
        public JsInteropBridge(
            IServiceProvider serviceProvider,
            HttpClient httpClient,
            SessionService sessionService,
            IServerManager serverManager,
            IHttpContextAccessor httpContextAccessor)
        {
            _serviceProvider = serviceProvider;
            _httpClient = httpClient;
            _sessionService = sessionService;
            _serverManager = serverManager;
            _httpContextAccessor = httpContextAccessor;
        }

        [JSInvokable]
        public async Task SavesToken(string token, string employee_id)
        {
            if (string.IsNullOrEmpty(token))
            {
                throw new ArgumentException("Token không được rỗng.", nameof(token));
            }
            if (string.IsNullOrEmpty(token))
            {
                throw new ArgumentException("ID nhân viên không được rỗng.", nameof(employee_id));
            }
            var requestBody = new
            {
                token,
                employee_id
            };
            try
            {
                var storedToken = await _serverManager.GetTokenAsync(_sessionService.SessionId);
                if (!string.IsNullOrEmpty(storedToken))
                {
                    ConfigService configService = _serviceProvider?.GetRequiredService<ConfigService>()!;
                    string apiBaseUrl = configService?.GetAppSetting("FtsvnTenant:Api").TrimEnd('/') + $@"/api/Fcm_User_Device/SavesToken?token={Uri.EscapeDataString(token)}&employee_id={Uri.EscapeDataString(employee_id)}";
                    // Sử dụng token đã lưu trong ServerManager
                    _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", storedToken);

                    // Thực hiện cuộc gọi API POST
                    var response = await _httpClient.PostAsJsonAsync(apiBaseUrl, requestBody);
                    // Kiểm tra phản hồi từ API
                    if (!response.IsSuccessStatusCode)
                    {
                        // Xử lý khi API trả về lỗi
                        var errorContent = await response.Content.ReadAsStringAsync();
                        throw new Exception($"{response.StatusCode} - {errorContent}");
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        // Phương thức Đăng ký (Được gọi từ OnInitialized của Component)
        public void RegisterComponent(string componentName, ObjectBaseComponent componentInstance)
        {
            _componentRegistry[componentName] = componentInstance;
        }

        // Phương thức Hủy đăng ký
        public void UnregisterComponent(string componentName)
        {
            _componentRegistry.Remove(componentName);
        }

        // PHƯƠNG THỨC GỌI TỪ JS: (Sử dụng tên component để tìm)
        [JSInvokable]
        public async Task<object?> DispatchRead(string componentName, string endpoint, string data)
        {
            if (_componentRegistry.TryGetValue(componentName, out var componentInstance))
            {
                // 1. Tìm thấy instance Component đang hoạt động
                // 2. Gọi phương thức [JSInvokable] trên chính instance đó
                //    Phương thức này sẽ tự động gọi đến ReadDataAsync đã override

                // Do ComponentDotNetHelper đã được tạo trong component, Blazor sẽ ánh xạ đúng.
                return await componentInstance.Read(endpoint, data);
            }

            throw new KeyNotFoundException($"Component instance '{componentName}' not found in registry.");
        }
        [JSInvokable] public async Task<Result> DispatchAction(string componentName, string actionName, object? data = null)
        {
            if (!_componentRegistry.TryGetValue(componentName, out var component))
            {
                return new Result(-1, $"Component '{componentName}' not found");
            }
            var result = await component.Dispatch(actionName, data);

            if (result is Result ex)
                return ex;

            // Nếu action không trả Result
            return new Result(0, "Success");
        }
    }
}
