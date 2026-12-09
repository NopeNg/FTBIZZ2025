using Azure.Core;
using FTSvnWeb.Server.Base.Scoped;
using FTSvnWeb.Server.Models.Account;
using Main.Utilities;
using Microsoft.AspNetCore.Components; // Dùng cho NavigationManager
using Microsoft.AspNetCore.Components.Authorization; // Cần thiết cho AuthenticationStateProvider
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.JSInterop; // Cần thiết cho JSRuntime
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Share.Auth;
using Share.Constants;
using System.ComponentModel.DataAnnotations;
using System.Net; // Cần dùng để so sánh HttpStatusCode
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using static FTSvnWeb.Server.Base.Scoped.CustomAuthenticationStateProvider; // Cần thiết nếu dùng Session (ClaimsPrincipal)
using static System.Net.WebRequestMethods;
namespace FTSvnWeb.Server.Base
{
    public class HttpService
    {
        public readonly HttpClient _httpClient;
        private readonly string _apiBaseHost;
        private readonly string _apiBaseClient;
        private readonly string _apiBaseVerifier;
        private readonly int _apiBaseExpiryMinute;
        private readonly SessionService _session; // session để lấy Token hiện tại
        private readonly NavigationManager _navigation;
        // THÊM MỚI: JSRuntime để tương tác với trình duyệt (SessionStorage/LocalStorage/JS function)
        private readonly IJSRuntime _jsRuntime;
        // THÊM MỚI: AuthenticationStateProvider để quản lý trạng thái xác thực Blazor
        private readonly CustomAuthenticationStateProvider _authProvider;

        public HttpService(
            HttpClient httpClient,
            IConfiguration configuration,
            SessionService session,
            NavigationManager navigation,
            IJSRuntime jsRuntime,
            CustomAuthenticationStateProvider authProvider)
        {
            _httpClient = httpClient;
            // Lấy Base Host từ cấu hình
            _apiBaseHost = configuration["FtsvnTenant:Api"]?.TrimEnd('/') ?? string.Empty;
            _apiBaseClient = configuration["FtsvnTenant:Client"]?.Trim() ?? string.Empty;
            _apiBaseVerifier = configuration["FtsvnTenant:Secret"]?.TrimEnd('/') ?? string.Empty;
            _apiBaseExpiryMinute = configuration.GetValue("ApiBaseExpiryMinute", 30);
            _session = session;
            _navigation = navigation;
            _jsRuntime = jsRuntime;
            _authProvider = authProvider;
            // Cần lưu ý: Với IHttpClientFactory, việc thiết lập DefaultRequestHeaders 
            // trong constructor có thể bị ghi đè hoặc không hiệu quả cho Blazor Server.
            // Tốt nhất là thiết lập Authorization Header ngay trước mỗi request (như hàm GetAsync bên dưới).
        }

        public record LoginModel
        {
            [Required(ErrorMessage = "Vui lòng nhập tên người dùng")]
            public string Username { get; set; } = string.Empty;

            [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
            public string Password { get; set; } = string.Empty;
        }

        private void SetAppCheck(HttpRequestHeaders headers, XDevice? xdevice = null)
        {
            if (!string.IsNullOrEmpty(_apiBaseVerifier))
            {
                // Cộng chuỗi: Trộn Key với thời gian rồi băm SHA256
                using var sha256 = System.Security.Cryptography.SHA256.Create();
                byte[] hashBytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes($"{_apiBaseVerifier}_{DateTime.UtcNow.ToString("yyyyMMddHHmm")}"));
                string token = Convert.ToBase64String(hashBytes);
                headers.Remove("X-Web-AppCheck");
                headers.TryAddWithoutValidation("X-Web-AppCheck", token);
                //Console.WriteLine("X-Web-AppCheck:" + token);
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
        private void SetAuthorizationHeader(string? value = null)
        {
            var token = value;
            if (token == null || string.IsNullOrEmpty(token))
            {
                // 1. Lấy Token hiện tại của người dùng từ SessionService
                if(_session != null)
                {
                    token = _session.Token;
                }
            }            
            // 2. Thiết lập Authorization Header
            // Lưu ý: Trong môi trường Blazor Server, việc thiết lập headers trên 
            // _httpClient.DefaultRequestHeaders có thể xung đột nếu nhiều request
            // được gửi đồng thời. Tốt nhất nên dùng HttpRequestMessage (xem phần nâng cao) 
            // hoặc đảm bảo HttpClient được quản lý scope cẩn thận. 
            // Tuy nhiên, với AddHttpClient<T>, cách thiết lập này thường hoạt động 
            // ổn trong môi trường Scoped của Blazor Server.

            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
            else
            {
                _httpClient.DefaultRequestHeaders.Authorization = null;
            }
            this.SetAppCheck(_httpClient.DefaultRequestHeaders);            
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
                    // Xóa Token cũ là không cần thiết vì đã có trong UpdateAuthenticationStateAsync
                    //_session.Token = string.Empty;
                    if (!string.IsNullOrEmpty(_session.SessionId) && !string.IsNullOrEmpty(_session.Token))
                    {
                        try
                        {
                            string user = await _jsRuntime.InvokeAsync<string>("sessionStorage.getItem", "USER_ID") ?? "";
                            string id = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", "id") ?? "";

                            // Cập nhật trạng thái xác thực, xóa cache
                            await _authProvider.UpdateAuthenticationStateAsync(_session, new ActionState("logout"));
                            // Cập nhật user_online
                            await _jsRuntime.InvokeVoidAsync("ftsvn.invoke", "Logout", user, id);

                            // Chuyển hướng người dùng về trang Login
                            // forceLoad: true đảm bảo một lần tải lại toàn bộ trang,
                            // giúp reset trạng thái Blazor Circuit và tránh lỗi.
                            _navigation.NavigateTo("/login", forceLoad: true);

                            // Tạo và trả về một response rỗng (không chứa Content)
                            return new HttpResponseMessage(HttpStatusCode.Unauthorized)
                            {
                                Content = new StringContent(string.Empty)
                            };
                        }
                        catch { }
                    }
                }
            }
            // Nếu isNavigation = false, ta chỉ trả về response 401 gốc (đã xóa token)
            return response;
        }
        /// <summary>
        /// Hàm TokenAsync để lấy Token mới chỉ giới hạn token chỉ hoạt động trong vòng 1 phút
        /// </summary>
        /// <param name="relativeUrl"></param>
        /// <returns></returns>
        public async Task<HttpResponseMessage> TokenAsync(string relativeUrl, int minute = 1)
        {
            // 2.Tạo Full URL và thực hiện cuộc gọi
            string fullUrl = _apiBaseHost + "/" + relativeUrl.TrimStart('/');
            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, fullUrl)
            {
                
                Content = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("secretkey", Functions.EncryptRfc2898(DateTime.UtcNow.ToString()))
                })
            };
            request.Headers.Add("client", _apiBaseClient); // Replace with actual client ID
            request.Headers.Add("codeVerifier", _apiBaseVerifier); // Replace with actual code verifier
            request.Headers.Add("expiryMinute", minute.ToString()); // Replace with actual expiryMinute
            this.SetAppCheck(request.Headers);                

            // 2. Thực hiện cuộc gọi API
            HttpResponseMessage response = await _httpClient.SendAsync(request);
            return response;
        }
        /// <summary>
        /// Hàm TokenAsync để lấy Token mới với LoginModel username/password
        /// </summary>
        /// <param name="relativeUrl"></param>
        /// <param name="loginModel"></param>
        /// <returns></returns>
        public async Task<HttpResponseMessage> TokenAsync(string relativeUrl, LoginModel loginModel, XDevice? xdevice = null)
        {
            // 2.Tạo Full URL và thực hiện cuộc gọi
            string fullUrl = _apiBaseHost + "/" + relativeUrl.TrimStart('/');
            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, fullUrl)
            {
                Content = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("UserId", loginModel.Username),
                    new KeyValuePair<string, string>("Password", loginModel.Password)
                })
            };
            request.Headers.Add("client", _apiBaseClient); // Replace with actual client ID
            request.Headers.Add("codeVerifier", _apiBaseVerifier); // Replace with actual code verifier
            request.Headers.Add("expiryMinute", _apiBaseExpiryMinute.ToString()); // Replace with actual expiryMinute
            this.SetAppCheck(request.Headers, xdevice);

            // 2. Thực hiện cuộc gọi API
            HttpResponseMessage response = await _httpClient.SendAsync(request);
            return response;
        }

        /// <summary>
        /// Hàm SendAsync dùng HttpRequestMessage để gửi request
        /// </summary>
        /// <param name="request"></param>
        /// <param name="isNavigation"></param>
        /// <returns></returns>
        public async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, bool isNavigation)
        {
            // 1. Thiết lập Header trước khi gửi
            SetAuthorizationHeader();
            // 2. Thực hiện cuộc gọi API
            HttpResponseMessage response = await _httpClient.SendAsync(request);
            response = (await HandleUnauthorizedResponseAsync(response, isNavigation))!;
            return response;
        }
        public async Task<HttpResponseMessage> GetTokenAsync(string relativeUrl)
        {
            var responseTokens = await TokenAsync("api/GetTokens");
            if (responseTokens.IsSuccessStatusCode)
            {
                string jsonResponse = await responseTokens.Content.ReadAsStringAsync();
                TokenResponse rs = System.Text.Json.JsonSerializer.Deserialize<TokenResponse>(jsonResponse, new JsonSerializerOptions
                {
                    // Bật chính sách đặt tên camelCase để khớp với JSON
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                })!;
                string token = rs?.Token!;
                // 1.Thiết lập Header
                this.SetAuthorizationHeader(token);
                // 2.Tạo Full URL và thực hiện cuộc gọi
                string fullUrl = _apiBaseHost + "/" + relativeUrl.TrimStart('/');
                HttpResponseMessage response = await _httpClient.GetAsync(fullUrl);
                // 3. Trả về kết quả bình thường
                return response;
            }
            return responseTokens;
        }
        /// <summary>
        /// Thực hiện cuộc gọi GET API với BaseHost và Token mặc định.
        /// </summary>
        /// <param name="relativeUrl">Phần đường dẫn sau BaseHost (ví dụ: "api/NavMenu?user_group=abc").</param>
        /// <returns>HttpResponseMessage</returns>
        public async Task<HttpResponseMessage> GetAsync(string relativeUrl, bool isNavigation = true)
        {
            // 1.Thiết lập Header
            this.SetAuthorizationHeader();
            // 2.Tạo Full URL và thực hiện cuộc gọi
            string fullUrl = _apiBaseHost + "/" + relativeUrl.TrimStart('/');
            HttpResponseMessage response = await _httpClient.GetAsync(fullUrl);
            // 3. Xử lý lỗi 401 nếu cần token không tồn tại hoặc hết hạn
            response = (await this.HandleUnauthorizedResponseAsync(response, isNavigation))!;
            // 4. Trả về kết quả bình thường
            return response;
        }
        public async Task<HttpResponseMessage> GetAsJsonAsync<TValue>(string relativeUrl, TValue value, bool isNavigation = true)
        {
            // 1.Thiết lập Header
            this.SetAuthorizationHeader();
            // 2.Tạo Full URL và thực hiện cuộc gọi
            string fullUrl = _apiBaseHost + "/" + relativeUrl.TrimStart('/');
            var jsonContent = JsonContent.Create(value);
            // 3. Tạo HttpRequestMessage với HttpMethod.Delete
            var request = new HttpRequestMessage(HttpMethod.Get, fullUrl)
            {
                // Gán nội dung JSON vào request
                Content = jsonContent
            };
            HttpResponseMessage response = await this.SendAsync(request, isNavigation);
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
        public async Task<HttpResponseMessage> PostAsync(string relativeUrl, HttpContent content, bool isNavigation = true)
        {
            // 1.Thiết lập Header
            this.SetAuthorizationHeader();
            // 2.Tạo Full URL và thực hiện cuộc gọi
            string fullUrl = _apiBaseHost + "/" + relativeUrl.TrimStart('/');
            HttpResponseMessage response = await _httpClient.PostAsync(fullUrl, content);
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
        public async Task<HttpResponseMessage> PostAsJsonAsync<TValue>(string relativeUrl, TValue value, bool isNavigation = true)
        {
            // 1.Thiết lập Header
            this.SetAuthorizationHeader();
            // 2.Tạo Full URL và thực hiện cuộc gọi
            string fullUrl = _apiBaseHost + "/" + relativeUrl.TrimStart('/');
            HttpResponseMessage response = await _httpClient.PostAsJsonAsync<TValue>(fullUrl, value);
            // 3. Xử lý lỗi 401 nếu cần token không tồn tại hoặc hết hạn
            response = (await this.HandleUnauthorizedResponseAsync(response, isNavigation))!;
            // 4. Trả về kết quả bình thường
            return response;
        }
        /// <summary>
        /// Hàm PutAsync truyền HttpContent content
        /// </summary>
        /// <param name="relativeUrl"></param>
        /// <param name="content"></param>
        /// <param name="isNavigation"></param>
        /// <returns></returns>
        public async Task<HttpResponseMessage> PutAsync(string relativeUrl, HttpContent content, bool isNavigation = true)
        {
            // 1.Thiết lập Header
            this.SetAuthorizationHeader();
            // 2.Tạo Full URL và thực hiện cuộc gọi
            string fullUrl = _apiBaseHost + "/" + relativeUrl.TrimStart('/');
            HttpResponseMessage response = await _httpClient.PutAsync(fullUrl, content);
            // 3. Xử lý lỗi 401 nếu cần token không tồn tại hoặc hết hạn
            response = (await this.HandleUnauthorizedResponseAsync(response, isNavigation))!;
            // 4. Trả về kết quả bình thường
            return response;
        }
        /// <summary>
        /// Hàm PutAsJsonAsync truyền thám số kiểu object Json
        /// </summary>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="relativeUrl"></param>
        /// <param name="value"></param>
        /// <param name="isNavigation"></param>
        /// <returns></returns>
        public async Task<HttpResponseMessage> PutAsJsonAsync<TValue>(string relativeUrl, TValue value, bool isNavigation = true)
        {
            // 1.Thiết lập Header
            this.SetAuthorizationHeader();
            // 2.Tạo Full URL và thực hiện cuộc gọi
            string fullUrl = _apiBaseHost + "/" + relativeUrl.TrimStart('/');
            HttpResponseMessage response = await _httpClient.PutAsJsonAsync<TValue>(fullUrl, value);
            // 3. Xử lý lỗi 401 nếu cần token không tồn tại hoặc hết hạn
            response = (await this.HandleUnauthorizedResponseAsync(response, isNavigation))!;
            // 4. Trả về kết quả bình thường
            return response;
        }

        /// <summary>
        /// Hàm PatchAsync truyền HttpContent content
        /// </summary>
        /// <param name="relativeUrl"></param>
        /// <param name="content"></param>
        /// <param name="isNavigation"></param>
        /// <returns></returns>
        public async Task<HttpResponseMessage> PatchAsync(string relativeUrl, HttpContent content, bool isNavigation = true)
        {
            // 1.Thiết lập Header
            this.SetAuthorizationHeader();
            // 2.Tạo Full URL và thực hiện cuộc gọi
            string fullUrl = _apiBaseHost + "/" + relativeUrl.TrimStart('/');
            HttpResponseMessage response = await _httpClient.PatchAsync(fullUrl, content);
            // 3. Xử lý lỗi 401 nếu cần token không tồn tại hoặc hết hạn
            response = (await this.HandleUnauthorizedResponseAsync(response, isNavigation))!;
            // 4. Trả về kết quả bình thường
            return response;
        }
        /// <summary>
        /// Hàm PatchAsJsonAsync truyền thám số kiểu object Json
        /// </summary>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="relativeUrl"></param>
        /// <param name="value"></param>
        /// <param name="isNavigation"></param>
        /// <returns></returns>
        public async Task<HttpResponseMessage> PatchAsJsonAsync<TValue>(string relativeUrl, TValue value, bool isNavigation = true)
        {
            // 1.Thiết lập Header
            this.SetAuthorizationHeader();
            // 2.Tạo Full URL và thực hiện cuộc gọi
            string fullUrl = _apiBaseHost + "/" + relativeUrl.TrimStart('/');
            HttpResponseMessage response = await _httpClient.PatchAsJsonAsync<TValue>(fullUrl, value);
            // 3. Xử lý lỗi 401 nếu cần token không tồn tại hoặc hết hạn
            response = (await this.HandleUnauthorizedResponseAsync(response, isNavigation))!;
            // 4. Trả về kết quả bình thường
            return response;
        }
        /// <summary>
        /// Hàm DeleteAsync truyền HttpContent content
        /// </summary>
        /// <param name="relativeUrl"></param>
        /// <param name="isNavigation"></param>
        /// <returns></returns>
        public async Task<HttpResponseMessage> DeleteAsync(string relativeUrl, bool isNavigation = true)
        {
            // 1.Thiết lập Header
            this.SetAuthorizationHeader();
            // 2.Tạo Full URL và thực hiện cuộc gọi
            string fullUrl = _apiBaseHost + "/" + relativeUrl.TrimStart('/');
            HttpResponseMessage response = await _httpClient.DeleteAsync(fullUrl);
            // 3. Xử lý lỗi 401 nếu cần token không tồn tại hoặc hết hạn
            response = (await this.HandleUnauthorizedResponseAsync(response, isNavigation))!;
            // 4. Trả về kết quả bình thường
            return response;
        }
        /// <summary>
        /// Hàm DeleteAsJsonAsync truyền thám số kiểu object Json
        /// </summary>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="relativeUrl"></param>
        /// <param name="value"></param>
        /// <param name="isNavigation"></param>
        /// <returns></returns>
        public async Task<HttpResponseMessage> DeleteFromJsonAsync<TValue>(string relativeUrl, TValue value, bool isNavigation = true)
        {
            // 1.Thiết lập Header
            this.SetAuthorizationHeader();
            // 2.Tạo Full URL và thực hiện cuộc gọi
            string fullUrl = _apiBaseHost + "/" + relativeUrl.TrimStart('/');
            var jsonContent = JsonContent.Create(value);
            // 3. Tạo HttpRequestMessage với HttpMethod.Delete
            var request = new HttpRequestMessage(HttpMethod.Delete, fullUrl)
            {
                // Gán nội dung JSON vào request
                Content = jsonContent
            };
            HttpResponseMessage response = await this.SendAsync(request, isNavigation);
            // 4. Trả về kết quả bình thường
            return response;
        }
    }
}
