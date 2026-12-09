using FTSvn.Data.Entities.Auth;
using FTSvn.Data.Repositories.Auth;
using Main;
using Main.Dtos;
using Main.Utilities;
using MapsterMapper;
using Newtonsoft.Json;
using Share.Auth;
using System.Collections.Concurrent;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace FTSvn.Bussiness.Service.Auth
{
    public interface IMobileConfigService : IService<Mobile_Config>
    {
        Task<PageView<MobileConfigViewModel>> CheckInfoCustomer(string customerId, string password);
    }   
    public class MobileConfigService : Service<Mobile_Config>, IMobileConfigService
    {
        private readonly IMobileConfigRepository _mobileConfigRepository;
        private readonly HttpClient _httpClient;
        public MobileConfigService(IMobileConfigRepository mobileConfigRepository, IMapper mapper, HttpClient httpClient) 
            : base(mobileConfigRepository, mapper)
        {
            _mobileConfigRepository = mobileConfigRepository;
            _httpClient = httpClient;
        }
        //private async Task<HttpResponseMessage> TokenAsync(FtsvnTenant Tenant, string relativeUrl, int minute = 1)
        //{
        //    // 2.Tạo Full URL và thực hiện cuộc gọi
        //    string fullUrl = Tenant.Api + "/" + relativeUrl.TrimStart('/');
        //    HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, fullUrl)
        //    {

        //        Content = new FormUrlEncodedContent(new[]
        //        {
        //            new KeyValuePair<string, string>("secretkey", Functions.EncryptRfc2898(DateTime.UtcNow.ToString()))
        //        })
        //    };
        //    request.Headers.Add("client", Tenant.Client); // Replace with actual client ID
        //    request.Headers.Add("codeVerifier", Tenant.Secret); // Replace with actual code verifier
        //    request.Headers.Add("expiryMinute", minute.ToString()); // Replace with actual expiryMinute

        //    // 2. Thực hiện cuộc gọi API
        //    HttpResponseMessage response = await _httpClient.SendAsync(request);
        //    return response;
        //}
        //private async Task<HttpResponseMessage> GetTokenAsync(FtsvnTenant Tenant, string relativeUrl)
        //{
        //    var responseTokens = await TokenAsync(Tenant, "api/GetTokens");
        //    if (responseTokens.IsSuccessStatusCode)
        //    {
        //        string jsonResponse = await responseTokens.Content.ReadAsStringAsync();
        //        TokenResponse rs = System.Text.Json.JsonSerializer.Deserialize<TokenResponse>(jsonResponse, new JsonSerializerOptions
        //        {
        //            // Bật chính sách đặt tên camelCase để khớp với JSON
        //            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        //        })!;
        //        string token = rs?.Token!;
                
        //        // 1.Thiết lập Header
        //        if (!string.IsNullOrEmpty(token))
        //        {
        //            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        //        }
        //        else
        //        {
        //            _httpClient.DefaultRequestHeaders.Authorization = null;
        //        }
        //        // 2.Tạo Full URL và thực hiện cuộc gọi
        //        string fullUrl = Tenant.Api + "/" + relativeUrl.TrimStart('/');
        //        HttpResponseMessage response = await _httpClient.GetAsync(fullUrl);
        //        // 3. Trả về kết quả bình thường
        //        return response;
        //    }
        //    return responseTokens;
        //}
        public async Task<PageView<MobileConfigViewModel>> CheckInfoCustomer(string customerId, string password)
        {
            try
            {
                if (_mobileConfigRepository is null)
                {
                    return new PageView<MobileConfigViewModel>()
                    {
                        Errors = new Dictionary<string, List<string>>
                        {
                            { "SOMETHING_WRONG", new List<string> { "Lỗi hệ thống" } }
                        }
                    };
                }
                MobileConfigViewModel pagedData = await _mobileConfigRepository.CheckInfoCustomer(customerId, password);
                if (string.IsNullOrEmpty(pagedData.CUSTOMER_ID) || string.IsNullOrEmpty(pagedData.CUSTOMER_URL) || string.IsNullOrEmpty(pagedData.USER_API) || string.IsNullOrEmpty(pagedData.PASS_API))
                {
                    return new PageView<MobileConfigViewModel>()
                    {
                        Errors = new Dictionary<string, List<string>>
                        {
                            { "MSG_DATA_EMPTY", new List<string> { "Dữ liệu chưa tồn tại hoặc không khớp" } }
                        }
                    };
                }
                pagedData.PASS_API = Functions.Hash265ASCII(pagedData.PASS_API ?? string.Empty);

                return new PageView<MobileConfigViewModel>()
                {
                    Total = 1,
                    Items = new List<MobileConfigViewModel> { pagedData },
                };
            }
            catch (Exception ex)
            {
                return new PageView<MobileConfigViewModel>()
                {
                    Errors = new Dictionary<string, List<string>>
                    {
                        { "EXCEPTION", new List<string> { ex.Message } }
                    }
                };
            }
        }
    }
}
