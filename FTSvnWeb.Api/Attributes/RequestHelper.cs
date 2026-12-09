using Main.Dtos;
using Main.Utilities;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Share.Auth;
using Share.Constants;
//using System.Linq.Dynamic.Core.Tokenizer;

namespace FTSvnWeb.Api.Attributes
{
    public class RequestHelper
    {
        public static async Task<(PlatformApi platformApi, bool verify)> GetAppCheckAsync(HttpRequest Request, IConfiguration config)
        {
            Request.Headers.TryGetValue("X-Web-AppCheck", out var webCheckInternal); /* Web nội bộ cty viết */
            Request.Headers.TryGetValue("X-Firebase-AppCheck", out var mobileCheckInternal); /* mobile app nội bộ cty viết */
            Request.Headers.TryGetValue("X-Win-AppCheck", out var winCheckInternal);/* Phân mềm win nội bộ cty viết */
            Request.Headers.TryGetValue("X-API-AppCheck", out var apiCheckInternal); /* API nội bộ cty viết */
            Request.Headers.TryGetValue("X-Customer-ID", out var customerId);
            string apiRouteMode = config["ApiRouteMode"] ?? "All";

            if (!string.IsNullOrEmpty(webCheckInternal))
            {
                try
                {
                    string secret = config["FtsvnTenant:Secret"]?.TrimEnd('/') ?? string.Empty;
                    // Gọi hàm verify tự viết bên dưới
                    bool isTokenValid = Functions.IsVerifyWeb(webCheckInternal.ToString(), secret);

                    if (isTokenValid)
                    {
                        return (PlatformApi.Web, true);
                    }
                }
                catch (Exception) { }
            }

            // Nếu không phải Web xịn, kiểm tra xem có phải App Mobile chính chủ không
            if (!string.IsNullOrEmpty(mobileCheckInternal))
            {
                try
                {
                    FireBase_Admin _firebase = FireBaseCache.Admin;
                    // Gọi hàm verify tự viết bên dưới
                    if (apiRouteMode == "APICustomer" && !string.IsNullOrWhiteSpace(customerId.ToString()))
                    {

                        _firebase = FireBaseCache.Get(customerId.ToString());
                    }
                    //HttpClient client = _httpClientFactory.CreateClient("FirebaseClient");
                    // Gọi hàm verify tự viết bên dưới
                    bool isTokenValid = await Functions.IsVerifyMobile(mobileCheckInternal.ToString(), _firebase.project_number, _firebase.project_id);

                    if (isTokenValid)
                    {
                        return (PlatformApi.Mobile, true);
                    }
                }
                catch (Exception) { }
            }

            if (!string.IsNullOrEmpty(winCheckInternal))
            {
                try
                {
                    string secret = config["FtsvnTenant:Secret"]?.TrimEnd('/') ?? string.Empty;
                    bool isTokenValid = Functions.IsVerifyWin(winCheckInternal.ToString(), secret);
                    if (isTokenValid)
                    {
                        return (PlatformApi.Win, true);
                    }
                }
                catch (Exception) { }
            }
            if (!string.IsNullOrEmpty(apiCheckInternal))
            {
                try
                {
                    bool isTokenValid = Functions.IsVerifyApi(apiCheckInternal.ToString(), config["FtsvnTenant:Secret"]?.TrimEnd('/') ?? string.Empty, "APIUL");
                    if (isTokenValid)
                    {
                        return (PlatformApi.Api, true);
                    }
                }
                catch (Exception) { }
            }

            return (PlatformApi.External, false);
        }
    }
}
