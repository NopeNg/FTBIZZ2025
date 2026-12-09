namespace FTSvnWeb.Server.Base
{
    // Lớp thực thi
    public class ApiBaseService : IApiBaseService
    {
        private readonly HttpClient? _httpClient;
        // ... constructor ...

        public async Task<object?> ExecuteReadAsync(string endpoint, object id, Type returnType)
        {
            if (_httpClient == null)
            {
                throw new InvalidOperationException("HttpClient is not initialized.");
            }
            var url = $"external-system/{endpoint}/{id}";
            var json = (await _httpClient.GetStringAsync(url))!;
        
            // Đây là phần phức tạp: Phải dùng Reflection/System.Text.Json.JsonSerializer 
            // để deserialize thành kiểu được truyền vào (returnType) lúc runtime.
            return System.Text.Json.JsonSerializer.Deserialize(json, returnType);
        }

    }
}
