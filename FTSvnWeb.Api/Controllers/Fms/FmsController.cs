using Azure;
using Azure.Core;
using FTSvn.Bussiness.Fms;
using FTSvn.Bussiness.Jwt;
using FTSvnWeb.Api.Attributes;
using FTSvnWeb.Api.Models.Sys;
using Main.Extensions;
using Main.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Asn1.Ocsp;
using Org.BouncyCastle.Tls.Crypto;
using Share.Auth;
using Share.Constants;
using Share.Fms;
using Share.Permission;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace FTSvnWeb.Api.Controllers.Fms
{
    [Route("api/[controller]")]
    [ApiController]
    [ApiGroup("APIFMS")]
    public class FmsController : ControllerBase
    {
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _config;
        private readonly IFmsService _fms;
        private readonly IJwtHandler _jwt;
        private readonly IAuthorizationService _auth;
        private readonly FileWatcherService _fileWatcher;

        public FmsController(IWebHostEnvironment env, IConfiguration config, IFmsService fms, 
            IJwtHandler jwt, 
            IAuthorizationService auth,
            FileWatcherService fileWatcher
            )
        {
            _env = env;
            _config = config;
            _fms = fms;
            _jwt = jwt;
            _auth = auth;
            _fileWatcher = fileWatcher;
        }

        [HttpPost("GetFmsToken")]
        public async Task<IActionResult> GetFmsToken([FromBody] List<BuildClaim> buildClaims)
        {
            try
            {
                // Kiểm tra FtsvnTenant đã được cấu hình chưa
                string? fmsSecret = _config["FtsvnTenant:Secret"];
                string? fmsClient = _config["FtsvnTenant:Client"];
                if (string.IsNullOrEmpty(fmsSecret) || string.IsNullOrEmpty(fmsClient))
                    throw new InvalidOperationException("MSG_FTSVN_TENANT_INVALID");

                string apiCheckToken = Request.Headers["X-API-AppCheck"].ToString();

                // Xác thực platform (Win / Web / Mobile / Api) qua hàm dùng chung
                var (platformApi, isTokenValid) = await RequestHelper.GetAppCheckAsync(Request, _config);
                if (!isTokenValid)
                    throw new UnauthorizedAccessException("MSG_UNAUTHORIZED_APPCHECK");

                if (platformApi != PlatformApi.Api)
                    throw new UnauthorizedAccessException("MSG_UNAUTHORIZED_PLATFORM");

                // Chuyển từ BuildClaim sang Claim thực thụ
                var claims = buildClaims.Select(bc => new Claim(bc.Type, bc.Value)).ToList();
                // Thêm các claim bắt buộc (nếu cần)
                claims.Add(ApiClaim.APIFMS);
                claims.Add(new Claim("client", fmsClient));

                string module = claims.FirstOrDefault(c => c.Type == "module")?.Value ?? string.Empty;
                if (string.IsNullOrWhiteSpace(module))
                {
                    throw new ArgumentNullException("MSG_MODULE_INVALID");
                }
                string permiss = claims.FirstOrDefault(c => c.Type == module)?.Value ?? string.Empty;
                bool signedUrl = (permiss == ApiRoutes.Fms.Transmit || permiss == nameof(ApiRoutes.Fms) + "." + nameof(ApiRoutes.Fms.Transmit));

                int minute = (int.TryParse(_config["JwtExpiryInMinute"] ?? "", out int val) && val > 0) ? val : 30;
                var claimMinute = claims.FirstOrDefault(c => c.Type.Equals("minute", StringComparison.OrdinalIgnoreCase));
                if(claimMinute != null)
                {
                    minute = int.TryParse(claimMinute.Value, out int valMinute) ? valMinute : 1;
                }
                var entry = _jwt.GetToken(claims, minute);
                if (signedUrl)
                {
                    /* Chữ ký cấp quyền xem, tải file cho 1 file trong khoảng thời gian */
                    return Ok(new { Id = 0, Token = Functions.EncryptRfc2898(entry.Token), entry.Expiry });
                }
                return Ok(new { Id = 0, entry.Token, entry.Expiry });
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }

        [HttpPost("Upload/{module}")]
        [Permission(ApiRoutes.Fms.Upload, ApiPolicy.APIFMS)]
        [Consumes("multipart/form-data")]
        [AllowFile]
        public async Task<IActionResult> Upload(string module, [FromForm] List<IFormFile> Files)
        {
            try
            {
                var uploadDetails = await _fms.ProcessUploadAsync(module, Request);
                return Ok(new { Success = true, Details = uploadDetails });
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }

        private static readonly SemaphoreSlim _fileSemaphore = new SemaphoreSlim(50, 50); // Chỉ 50 người được "thò tay" vào ổ cứng cùng lúc

        [HttpGet("Transmit")]
        [EnableRateLimiting("DownloadPolicy")]
        public async Task<IActionResult> TransmitFile(string dToken)
        {
            try
            {
                var principal = _jwt.ValidateToken(Functions.DecryptRfc2898(dToken));
                if (principal == null) return Unauthorized();

                // 1. Khởi tạo Attribute y hệt như cách gắn trên Controller
                var attr = new PermissionAttribute(ApiRoutes.Fms.Transmit, ApiPolicy.APIFMS);
                // 2. Ép nó tự "đẻ" ra danh sách requirement (Nó sẽ tự gọi PermissionScanner và return FmsPermissionRequirement)
                var requirements = attr.GetRequirements();

                var key = PermissionScanner.GetKeyFromRoute(ApiRoutes.Fms.Transmit);
                if (key == null) return Forbid();

                // 2. Dùng _authorizationService đã inject trong constructor
                var authResult = await _auth.AuthorizeAsync(principal, null, requirements.ToArray());
                if (!authResult.Succeeded)
                {
                    return Forbid("Bạn không có quyền tải file này!");
                }

                FileInfo file = await _fms.ProcessTransmitAsync(principal);

                //var result = Request.ValidateRange(Response, file.Length);
                //if (!result.IsSuccess)
                //{
                //    return StatusCode(result.StatusCode);

                //}
                // 4. XẾP HÀNG ĐỢI (Chống nghẽn Disk I/O)
                bool entered = await _fileSemaphore.WaitAsync(TimeSpan.FromSeconds(10));
                if (!entered)
                {
                    // Server quá tải, trả về 503 Service Unavailable
                    return StatusCode(503, "Số lượng người truy cập quá tải. Vui lòng thử lại lúc khác");
                }
                try
                {
                    Response.Headers.Append("Content-Disposition", $"inline; filename={Path.GetFileName(file.FullName)}");
                    /* PhysicalFile bắt buộc nằm trong Controller để Range hoạt động */
                    return PhysicalFile(file.FullName, file.GetContentType(), enableRangeProcessing: true);
                }
                finally
                {
                    _fileSemaphore.Release();
                }
            }
            catch (ArgumentException aex) {
                return StatusCode(StatusCodes.Status400BadRequest, aex.Message);
            }
            catch (FileNotFoundException fex) {
                return StatusCode(StatusCodes.Status404NotFound, fex.Message);
            }
            catch (Exception ex) {
                return BadRequest(ex.Message);
            }
        }


        [HttpPost("FileExists")][Permission(ApiRoutes.Fms.FileExists, ApiPolicy.APIFMS)]
        public IActionResult FileExists([FromBody] List<string> filePaths)
        {
            if (filePaths == null || !filePaths.Any())
                return BadRequest(new Result(1,"MSG_FILE_NOT_FOUND"));

            // Trả về kết quả dưới dạng Map (Dictionary) để client dễ tra cứu:
            // Key: Đường dẫn file, Value: true/false
            var results = filePaths.ToDictionary(
                path => path,
                path => _fileWatcher.FileExists(Path.Combine(_fileWatcher.rootDocument, path))
            );
            return Ok(results);
        }

        //[HttpPost("TestUploadApi")]
        //public async Task TestUploadApi()
        //{
        //    string filePath = @"C:\Users\Ma\Downloads\EBOOK.Fastwork KPI.ver2.0.0.pdf";
        //    string token = @"eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJtb2R1bGUiOiJwYXlzbGlwIiwicGF5c2xpcCI6IkZtcy5VcGxvYWQiLCJtaW51dGUiOiI0MCIsImFwaWZtc19wYXNzZWQiOiJ0cnVlIiwiY2xpZW50IjoiRlRTVk5fQVBJIiwiZXhwIjoxNzgzOTM2OTIxLCJpc3MiOiJGdHN2biIsImF1ZCI6Iktow6FjaCBow6BuZyBj4bunYSBGVFNWTiJ9.v6XNlfmZqt5JxLjlWJ878sIcY6Pb-HvfYzZffVOmQuw";
        //    using var client = new HttpClient();
        //    using var form = new MultipartFormDataContent();
        //    var provider = new FileExtensionContentTypeProvider();
        //    if (!provider.TryGetContentType(filePath, out var contentType))
        //    {
        //        contentType = "application/octet-stream"; // Mặc định nếu không xác định được
        //    }

        //    // 1. Thêm Metadata
        //    form.Add(new StringContent("2026"), "year");
        //    form.Add(new StringContent("07"), "month");

        //    // 2. Thêm File
        //    var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
        //    var fileContent = new ByteArrayContent(fileBytes);
        //    fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(contentType);
        //    form.Add(fileContent, "file", Path.GetFileName(filePath));


        //    // 3. Chuẩn bị Request
        //    string fmsSecret = _config["FtsvnTenant:Secret"]?.TrimEnd('/') ?? string.Empty;
        //    var url = "https://localhost:7280/" + ApiRoutes.Fms.Upload.BuildModuleUrl("payslip");

        //    using var request = new HttpRequestMessage(HttpMethod.Post, url);
        //    request.Headers.Add("X-API-AppCheck", Functions.ToSignatureApi(fmsSecret, "APIUL"));
        //    request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        //    request.Content = form; // Gán form vào request

        //    // 4. Gửi bằng SendAsync (Chuẩn nhất)
        //    var response = await client.SendAsync(request);
        //    var result = await response.Content.ReadAsStringAsync();

        //    if (response.IsSuccessStatusCode)
        //        Console.WriteLine("Thành công: " + result);
        //    else
        //        Console.WriteLine($"Lỗi ({response.StatusCode}): {result}");
        //}

    }
}