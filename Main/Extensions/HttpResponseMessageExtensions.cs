using System.Text.Json;

namespace Main.Extensions
{
    public static class HttpResponseMessageExtensions
    {
        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            /* Bật chính sách đặt tên camelCase để khớp với JSON */
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            /* Nên thêm dòng này để tránh lỗi nếu JSON viết hoa */
            PropertyNameCaseInsensitive = true 
        };
        public static async Task<(T? Data, string Json)> GetContentAsync<T>(this HttpResponseMessage response) where T : class
        {
            string jsonResponse = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode || string.IsNullOrWhiteSpace(jsonResponse))
            {
                return(null, jsonResponse);
            }
            try
            {
                return (JsonSerializer.Deserialize<T>(jsonResponse, _jsonOptions), jsonResponse);
            }
            catch (JsonException)
            {
                // Log lỗi tại đây nếu cần
                return (null, jsonResponse);
            }
        }
    }
}
