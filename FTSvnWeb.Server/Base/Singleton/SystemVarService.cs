using Newtonsoft.Json;
using static FTSvnWeb.Server.Pages.Auth.Login;
using System.Collections.Concurrent;
using Share.Auth;
namespace FTSvnWeb.Server.Base.Singleton
{
    public class SystemVarService: IHostedService 
    {
        private readonly IConfiguration _configuration;
        private readonly IHttpClientFactory _clientFactory;
        private readonly IServiceScopeFactory _scopeFactory;
        public ConcurrentDictionary<string, object> list { get; set; } = new ConcurrentDictionary<string, object>();
        
        public SystemVarService(IConfiguration configuration, IHttpClientFactory clientFactory, IServiceScopeFactory scopeFactory)
        {
            _configuration = configuration;
            _clientFactory = clientFactory;
            _scopeFactory = scopeFactory;
        }

        // Logic khởi tạo an toàn, chạy bất đồng bộ trên luồng nền
        public async Task StartAsync(CancellationToken cancellationToken)
        {
            await RefreshSystemVarsAsync();
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
        public async Task RefreshSystemVarsAsync()
        {
            using (var scope = _scopeFactory.CreateScope())
            {
                // Lấy HttpService (đã được tiêm đầy đủ 6 tham số) TỪ SCOPE
                var httpService = scope.ServiceProvider.GetRequiredService<HttpService>();
                try
                {
                    // Gọi hàm khởi tạo
                    await GetSystemVarsAsync(httpService);
                }
                catch { }
            }
        }
        private async Task GetSystemVarsAsync(HttpService Http)
        {
            var response = await Http.GetTokenAsync($@"/api/SystemVar");
            // Kiểm tra phản hồi từ API
            if (response.IsSuccessStatusCode)
            {
                Result? apiResponse = await response.Content.ReadFromJsonAsync<Result>();
                if (apiResponse != null)
                {
                    list = JsonConvert.DeserializeObject<ConcurrentDictionary<string, object>>(apiResponse.Data)!;
                }
            }
            else
            {
                string errorContent = await response.Content.ReadAsStringAsync();
                throw new Exception($"{response.StatusCode} - {errorContent}");
            }
        }

    }
}
