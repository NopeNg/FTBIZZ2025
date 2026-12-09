using Main;
using Main.Dtos;
using Main.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Share.Auth;
using Share.Constants;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
namespace FTSvnWeb.Api.Attributes
{
    public class FlexibleAppCheckMiddleware
    {
        // 1. _next chính là "người kế nhiệm" (Middleware tiếp theo hoặc Controller)
        private readonly RequestDelegate _next;
        private readonly IConfiguration _configuration;
        private readonly string _apiRouteMode;
        private readonly HashSet<string> _trustedIPs;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<FTSMain> _logger;
        // 2. Constructor này bắt buộc phải có để .NET nạp Middleware tiếp theo vào biến _next
        public FlexibleAppCheckMiddleware(RequestDelegate next, IConfiguration configuration, IHttpClientFactory httpClientFactory, ILogger<FTSMain> logger)
        {
            _next = next;
            _configuration = configuration;
            _httpClientFactory = httpClientFactory;
            // Đọc mảng cấu hình các trang web từ appsettings.json (chỉ chạy 1 lần duy nhất lúc khởi động)
            var ips = configuration.GetSection("AppCheckConfig:TrustedIPs").Get<List<string>>();
            // Lưu vào HashSet để tối ưu tốc độ tìm kiếm trên RAM khi có request vào
            _trustedIPs = new HashSet<string>(ips ?? new List<string>(), StringComparer.OrdinalIgnoreCase);
            _apiRouteMode = configuration["ApiRouteMode"] ?? "All";
            _logger = logger;
        }

        // 3. Hàm InvokeAsync là nơi TOÀN BỘ logic kiểm tra của bạn diễn ra khi có Request gọi đến
        public async Task InvokeAsync(HttpContext context)
        {
            string path = context.Request.Path.Value?.ToLower() ?? "";
            if (string.Equals(context.Request.Path.Value, "/api/fms/transmit", StringComparison.OrdinalIgnoreCase))
            {
                await _next(context);
                await _handleError(context);
                return;
            }

            // =================================================================
            // TẦNG 1: CHÍNH XÁC LÀ CHÍNH NÓ (SAME-ORIGIN) -> THẢ CỬA LUÔN
            // remoteIp.Equals(context.Connection.LocalIpAddress) => cho phép Web khác hoặc các Subdomain chạy chung máy chủ có thể truy cập
            // IPAddress.IsLoopback(remoteIp) => Chỉ cho đúng con Web API tự gọi chính nó thì cho qua, còn Subdomain hay máy ngoài là phải trình thẻ xác thực
            // =================================================================
            var remoteIp = context.Connection.RemoteIpAddress;
            if (context.Request.Headers.TryGetValue("Sec-Fetch-Site", out var fetchSite))
            {
                if (fetchSite == "same-origin" || fetchSite == "none")
                {
                    if (remoteIp == null)
                    {
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        return;
                    }
                    
                    if (path == "/" || path == "" || path == "/page" || path.StartsWith("/page/"))
                    {
                        await _next(context);
                        await _handleError(context);
                        return;
                    }
                    if (IPAddress.IsLoopback(remoteIp))
                    {
                        context.Items["PlatformApi"] = PlatformApi.Api;
                        await _next(context);
                        await _handleError(context);
                        return;
                    }
                }
            }

            // Nhặt các thẻ căn cước (Header) mà Client gửi lên
            context.Request.Headers.TryGetValue("X-Web-AppCheck", out var webCheckInternal); /* Web nội bộ cty viết */
            context.Request.Headers.TryGetValue("X-Firebase-AppCheck", out var mobileCheckInternal); /* mobile app nội bộ cty viết */
            context.Request.Headers.TryGetValue("X-Win-AppCheck", out var winCheckInternal);/* Phân mềm win nội bộ cty viết */
            
            context.Request.Headers.TryGetValue("X-API-AppCheck", out var apiCheckInternal);
            context.Request.Headers.TryGetValue("X-External-AppCheck", out var AppCheckExternal);
            if (!string.IsNullOrEmpty(apiCheckInternal))
            {
                try
                {
                    // Gọi hàm verify tự viết bên dưới
                    bool isTokenValid = Functions.IsVerifyApi(apiCheckInternal.ToString(), _configuration["FtsvnTenant:Secret"]?.TrimEnd('/') ?? string.Empty, "APIUL");
                    if (isTokenValid)
                    {
                        context.Items["PlatformApi"] = PlatformApi.Api;
                        await _next(context); // Mã xịn -> Cho qua cửa!
                        await _handleError(context);
                        return;
                    }
                }
                catch (Exception) { }
            }
            if (!string.IsNullOrEmpty(webCheckInternal))
            {
                try
                {
                    string secret = _configuration["FtsvnTenant:Secret"]?.TrimEnd('/') ?? string.Empty;
                    // Gọi hàm verify tự viết bên dưới
                    bool isTokenValid = Functions.IsVerifyWeb(webCheckInternal.ToString(), secret);

                    if (isTokenValid)
                    {
                        context.Items["PlatformApi"] = PlatformApi.Web;
                        await _next(context); // Mã xịn -> Cho qua cửa!
                        await _handleError(context);
                        return;
                    }
                }
                catch (Exception) { }
            }
            // Nếu không phải Web xịn, kiểm tra xem có phải App Mobile chính chủ không
            if (!string.IsNullOrEmpty(mobileCheckInternal))
            {
                try
                {
                    bool isTokenValid = false;
                    context.Request.Headers.TryGetValue("X-Customer-ID", out var customerId);
                    // Gọi hàm verify tự viết bên dưới
                    if (_apiRouteMode == "APICustomer" && !string.IsNullOrWhiteSpace(customerId.ToString()))
                    {
                        isTokenValid = await VerifyFirebaseAppCheckTokenAsync(mobileCheckInternal.ToString(), customerId.ToString());
                    }
                    else
                    {
                        isTokenValid = await VerifyFirebaseAppCheckTokenAsync(mobileCheckInternal.ToString());
                    }
                    if (isTokenValid)
                    {
                        context.Items["PlatformApi"] = PlatformApi.Mobile;
                        await _next(context); // Mã xịn -> Cho qua cửa!
                        await _handleError(context);
                        return;
                    }
                }
                catch (Exception) {}
            }
            /* Win chưa viết nó phải checksum chữ ký gốc và đem ra so sánh => biết phải app chính gốc không */
            if (!string.IsNullOrEmpty(winCheckInternal))
            {
                try
                {
                    string secret = _configuration["FtsvnTenant:Secret"]?.TrimEnd('/') ?? string.Empty;
                    //Functions.GenerateWinToken(secret);
                    // Gọi hàm verify tự viết bên dưới
                    bool isTokenValid = Functions.IsVerifyWin(winCheckInternal.ToString(), secret);

                    if (isTokenValid)
                    {
                        context.Items["PlatformApi"] = PlatformApi.Win;
                        await _next(context); // Mã xịn -> Cho qua cửa!
                        await _handleError(context);
                        return;
                    }
                }
                catch (Exception) { }
            }
            if (!string.IsNullOrEmpty(AppCheckExternal))
            {
                try
                {
                    string secret = _configuration["FtsvnTenant:Secret"]?.TrimEnd('/') ?? string.Empty;
                    // Gọi hàm verify tự viết bên dưới
                    bool isTokenValid = Functions.IsVerifyExternal(AppCheckExternal.ToString(), secret);

                    if (isTokenValid)
                    {
                        context.Items["PlatformApi"] = PlatformApi.External;
                        await _next(context); // Mã xịn -> Cho qua cửa!
                        await _handleError(context);
                        return;
                    }
                }
                catch (Exception) { }
            }

            // --- KIỂM TRA IP khách vãng lai  ---
            // IP khách mà nó không dùng phân mềm của mình mà đòi cấp API thì phải vào đây mới cho phép
            if (remoteIp == null)
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return;
            }
            string clientIpStr = remoteIp.ToString();
            if (_trustedIPs.Contains(clientIpStr))
            {
                context.Items["PlatformApi"] = PlatformApi.External;
                await _next(context);
                await _handleError(context);
                return;
            }

            // --- PHẦN 2: XỬ LÝ TỪ CHỐI (NGẮT LUỒNG - KHÔNG CHO ĐI TIẾP) ---

            // Nếu chạy xuống đến đây, nghĩa là Request không pass qua được bất kỳ điều kiện nào ở trên
            // (Không phải Web xịn, cũng đéo có token App xịn -> Hacker/Postman)

            // Thiết lập trạng thái trả về là 401 (Chưa xác thực)
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;

            // Trả về một chuỗi JSON báo lỗi cho phía gọi API biết
            await context.Response.WriteAsJsonAsync(new { Success = false, Message = "Cook! Thiết bị không hợp lệ!" });

            // QUAN TRỌNG: Ở đây chúng ta KHÔNG gọi `await _next(context)`. 
            // Request bị CHẶN ĐỨNG VÀ QUAY ĐẦU NGAY TẠI ĐÂY, code trong Controller của bạn hoàn toàn an toàn, không bị chạm tới.
        }

        // HÀM TỰ VERIFY TOKEN APP CHECK THEO CHUẨN GOOGLE
        private async Task<bool> VerifyFirebaseAppCheckTokenAsync(string token, string customerId = "")
        {
            FireBase_Admin firebase = FireBaseCache.Admin;
            if (!string.IsNullOrWhiteSpace(customerId))
            {
                firebase = FireBaseCache.Get(customerId);
            }
            if (string.IsNullOrEmpty(token)) return false;
            if (string.IsNullOrEmpty(firebase.project_number)) return false;
            if (string.IsNullOrEmpty(firebase.project_id)) return false;

            try
            {
                HttpClient client = _httpClientFactory.CreateClient("FirebaseClient");
                bool result = await Functions.IsVerifyMobile(token, firebase.project_number, firebase.project_id);
                return result;
            }
            catch (Exception)
            {
                // Token lậu, token fake hoặc hết hạn sẽ bị xích lại ở đây
                return false;
            }
        }

        private bool IsInternalNetwork(System.Net.IPAddress remoteIp)
        {
            // Nếu là dạng IPv6 lai IPv4, ép nó về IPv4 thuần chủng để check cho dễ
            if (remoteIp.IsIPv4MappedToIPv6)
            {
                remoteIp = remoteIp.MapToIPv4();
            }

            // Chuyển IP thành mảng 4 block số (Ví dụ: 192.168.1.55 thành [192, 168, 1, 55])
            byte[] bytes = remoteIp.GetAddressBytes();

            if (bytes.Length != 4) return false;

            // ĐỐI CHIẾU VỚI 3 DẢI NỘI BỘ CHUẨN QUỐC TẾ:

            // Dải Lớp A: Từ 10.0.0.0 đến 10.255.255.255
            if (bytes[0] == 10) return true;

            // Dải Lớp B: Từ 172.16.0.0 đến 172.31.255.255 (Mấy cụm Docker, mạng ảo Cloud hay nằm ở đây)
            if (bytes[0] == 172 && bytes[1] >= 16 && bytes[1] <= 31) return true;

            // Dải Lớp C: Từ 192.168.0.0 đến 192.168.255.255 (Mạng LAN văn phòng công ty, wifi ở nhà)
            if (bytes[0] == 192 && bytes[1] == 168) return true;

            // Nếu đéo trùng thằng nào ở trên -> Chắc chắn là IP lạ từ ngoài Internet đâm vào!
            return false;
        }

        private async Task _handleError(HttpContext context)
        {
            // Kiểm tra statusCode và check xem có lỗi cần report không
            if (context.Response.StatusCode == 403 && context.Items.ContainsKey("ApiPermissionError"))
            {
                var errorMessage = context.Items["ApiPermissionError"] as string;
                context.Response.ContentType = "text/plain; charset=utf-8";
                await context.Response.WriteAsync(errorMessage ?? "Access Denied");
            }
        }

    }
}
