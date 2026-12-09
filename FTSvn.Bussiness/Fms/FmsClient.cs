using Main.Utilities;
using Microsoft.Extensions.Configuration;
using Share.Auth;
using Share.Constants;
using Share.Permission;
using System.Net; // Cần dùng để so sánh HttpStatusCode
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
namespace FTSvn.Bussiness.Fms
{
    public class FmsClient
    {
        public readonly HttpClient _fmsClient;
        private readonly string _apiBaseHost;
        private readonly string _apiBaseClient;
        private readonly string _apiBaseSecret;
        private readonly int _apiBaseExpiryMinute;

        public FmsClient(
            HttpClient httpClient,
            IConfiguration configuration)
        {
            _fmsClient = httpClient;
            // Lấy Base Host từ cấu hình
            _apiBaseHost = configuration["FmsApiBase:URL"]?.TrimEnd('/') ?? string.Empty;
            _apiBaseClient = configuration["FtsvnTenant:Client"]?.Trim() ?? string.Empty;
            _apiBaseSecret = configuration["FtsvnTenant:Secret"]?.TrimEnd('/') ?? string.Empty;
            _apiBaseExpiryMinute = configuration.GetValue("ApiBaseExpiryMinute", 30);
        }
        public string BuildApiUrl(string relativeUrl) => _apiBaseHost + "/" + relativeUrl.TrimStart('/');
        private void SetAppCheck(HttpRequestHeaders headers, XDevice? xdevice = null)
        {
            if (!string.IsNullOrEmpty(_apiBaseSecret))
            {
                headers.Remove("X-API-AppCheck");
                headers.TryAddWithoutValidation("X-API-AppCheck", Functions.ToSignatureApi(_apiBaseSecret, "APIUL"));
                if(xdevice != null)
                {
                    if (!string.IsNullOrWhiteSpace(xdevice.DEVICE_ID))
                    {
                        headers.Remove("X-Device-ID");
                        headers.TryAddWithoutValidation("X-Device-ID", xdevice.DEVICE_ID);
                    }
                    if (!string.IsNullOrWhiteSpace(xdevice.DEVICE_NAME))
                    {
                        headers.Remove("X-Device-Name");
                        headers.TryAddWithoutValidation("X-Device-Name", xdevice.DEVICE_NAME);
                    }
                    if (!string.IsNullOrWhiteSpace(xdevice.PLATFORM))
                    {
                        headers.Remove("X-Platform");
                        headers.TryAddWithoutValidation("X-Platform", xdevice.PLATFORM);
                    }
                    if (!string.IsNullOrWhiteSpace(xdevice.OS_VERSION))
                    {
                        headers.Remove("X-OS-Version");
                        headers.TryAddWithoutValidation("X-OS-Version", xdevice.OS_VERSION);
                    }
                    if (!string.IsNullOrWhiteSpace(xdevice.APP_VERSION))
                    {
                        headers.Remove("X-App-Version");
                        headers.TryAddWithoutValidation("X-App-Version", xdevice.APP_VERSION);
                    }
                    if (!string.IsNullOrWhiteSpace(xdevice.FCM_TOKEN))
                    {
                        headers.Remove("X-FCM-Tokenn");
                        headers.TryAddWithoutValidation("X-FCM-Token", xdevice.FCM_TOKEN);
                    }
                    if (!string.IsNullOrWhiteSpace(xdevice.IP_ADDRESS))
                    {
                        headers.Remove("X-IP-Address");
                        headers.TryAddWithoutValidation("X-IP-Address", xdevice.IP_ADDRESS);
                    }

                }
            }
        }
        /// <summary>
        /// Thiết lập Header
        /// </summary>
        private async Task SetAuthorizationHeader(List<BuildClaim> buildClaims, string? value = null)
        {
            var token = value;
            if (token == null || string.IsNullOrEmpty(token))
            {
                var responseTokens = await TokenAsync(buildClaims);
                if (responseTokens.IsSuccessStatusCode)
                {
                    string jsonResponse = await responseTokens.Content.ReadAsStringAsync();
                    TokenResponse rs = System.Text.Json.JsonSerializer.Deserialize<TokenResponse>(jsonResponse, new JsonSerializerOptions
                    {
                        // Bật chính sách đặt tên camelCase để khớp với JSON
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                    })!;
                    token = rs?.Token!;
                }
            }
            // 2. Thiết lập Authorization Header
            // Lưu ý: Trong môi trường Blazor Server, việc thiết lập headers trên 
            // _fmsClient.DefaultRequestHeaders có thể xung đột nếu nhiều request
            // được gửi đồng thời. Tốt nhất nên dùng HttpRequestMessage (xem phần nâng cao) 
            // hoặc đảm bảo HttpClient được quản lý scope cẩn thận. 
            // Tuy nhiên, với AddHttpClient<T>, cách thiết lập này thường hoạt động 
            // ổn trong môi trường Scoped của Blazor Server.

            if (!string.IsNullOrEmpty(token))
            {
                _fmsClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
            else
            {
                _fmsClient.DefaultRequestHeaders.Authorization = null;
            }
            this.SetAppCheck(_fmsClient.DefaultRequestHeaders);

            return;
        }

        /// <summary>
        /// Tách logic xử lý lỗi 401 (Dựa trên hàm bạn đã cung cấp)
        /// </summary>
        /// <param name="response"></param>
        /// <param name="isNavigation"></param>
        /// <returns></returns>
        private async Task<HttpResponseMessage?> HandleUnauthorizedResponseAsync(HttpResponseMessage response, bool isNavigation)
        {
            if (isNavigation)
            {
                // 3. XỬ LÝ LỖI TOKEN HẾT HẠN HOẶC KHÔNG HỢP LỆ (LOGIC MỚI)
                if (response.StatusCode == HttpStatusCode.Unauthorized) // Tương đương với code 401
                {
                    try
                    {
                        // Tạo và trả về một response rỗng (không chứa Content)
                        return new HttpResponseMessage(HttpStatusCode.Unauthorized)
                        {
                            Content = new StringContent(string.Empty)
                        };
                    }
                    catch { }
                }
            }
            // Nếu isNavigation = false, ta chỉ trả về response 401 gốc (đã xóa token)
            return response;
        }
        /// <summary>
        /// Hàm SendAsync dùng HttpRequestMessage để gửi request
        /// </summary>
        /// <param name="request"></param>
        /// <param name="isNavigation"></param>
        /// <returns></returns>

        /// <summary>
        /// Hàm TokenAsync để lấy Token mới chỉ giới hạn token chỉ hoạt động trong vòng 1 phút
        /// </summary>
        /// <param name="relativeUrl"></param>
        /// <returns></returns>
        public async Task<HttpResponseMessage> TokenAsync(string relativeUrl, List<BuildClaim> buildClaims)
        {
            // 2.Tạo Full URL và thực hiện cuộc gọi
            string fullUrl = _apiBaseHost + "/" + relativeUrl.TrimStart('/');
            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, fullUrl)
            {
                Content = JsonContent.Create(buildClaims)
            };
            this.SetAppCheck(request.Headers);                

            // 2. Thực hiện cuộc gọi API
            HttpResponseMessage response = await _fmsClient.SendAsync(request);
            return response;
        }
        public async Task<HttpResponseMessage> TokenAsync(List<BuildClaim> buildClaims) => await TokenAsync(ApiRoutes.Fms.GetFmsToken, buildClaims);
       

        /// <summary>
        /// Thực hiện cuộc gọi GET API với BaseHost và Token mặc định.
        /// </summary>
        /// <param name="relativeUrl">Phần đường dẫn sau BaseHost (ví dụ: "api/NavMenu?user_group=abc").</param>
        /// <returns>HttpResponseMessage</returns>
        public async Task<HttpResponseMessage> GetAsync(string relativeUrl, List<BuildClaim> buildClaims, bool isNavigation = true)
        {
            // 1.Thiết lập Header
            await SetAuthorizationHeader(buildClaims);
            // 2.Tạo Full URL và thực hiện cuộc gọi
            string fullUrl = _apiBaseHost + "/" + relativeUrl.TrimStart('/');
            HttpResponseMessage response = await _fmsClient.GetAsync(fullUrl);
            // 3. Xử lý lỗi 401 nếu cần token không tồn tại hoặc hết hạn
            response = (await this.HandleUnauthorizedResponseAsync(response, isNavigation))!;
            // 4. Trả về kết quả bình thường
            return response;
        }
        /// <summary>
        /// Hàm PostAsync truyền HttpContent content
        /// </summary>
        /// <param name="relativeUrl"></param>
        /// <param name="content"></param>
        /// <param name="isNavigation"></param>
        /// <returns></returns>
        public async Task<HttpResponseMessage> PostAsync(string relativeUrl, HttpContent content, List<BuildClaim> buildClaims, bool isNavigation = true)
        {
            // 1.Thiết lập Header
            await SetAuthorizationHeader(buildClaims);
            // 2.Tạo Full URL và thực hiện cuộc gọi
            string fullUrl = _apiBaseHost + "/" + relativeUrl.TrimStart('/');
            HttpResponseMessage response = await _fmsClient.PostAsync(fullUrl, content);
            // 3. Xử lý lỗi 401 nếu cần token không tồn tại hoặc hết hạn
            response = (await this.HandleUnauthorizedResponseAsync(response, isNavigation))!;
            // 4. Trả về kết quả bình thường
            return response;
        }
        /// <summary>
        /// Hàm PostAsJsonAsync truyền thám số kiểu object Json
        /// </summary>
        /// <typeparam name="TValue">ví dụ var myObject = new { Name = "Alice", Age = 30 };</typeparam>
        /// <param name="relativeUrl"></param>
        /// <param name="value"></param>
        /// <param name="isNavigation"></param>
        /// <returns></returns>
        public async Task<HttpResponseMessage> PostAsJsonAsync<TValue>(string relativeUrl, TValue value, List<BuildClaim> buildClaims, bool isNavigation = true)
        {
            // 1.Thiết lập Header
            await SetAuthorizationHeader(buildClaims);
            // 2.Tạo Full URL và thực hiện cuộc gọi
            string fullUrl = _apiBaseHost + "/" + relativeUrl.TrimStart('/');
            HttpResponseMessage response = await _fmsClient.PostAsJsonAsync<TValue>(fullUrl, value);
            // 3. Xử lý lỗi 401 nếu cần token không tồn tại hoặc hết hạn
            response = (await this.HandleUnauthorizedResponseAsync(response, isNavigation))!;
            // 4. Trả về kết quả bình thường
            return response;
        }

    }
}
