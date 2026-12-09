using FTSvn.Bussiness.Service.Auth;
using FTSvnWeb.Api.Attributes;
using FTSvnWeb.Api.Controllers.Sys;
using FTSvnWeb.Api.Models.Account;
using FTSvnWeb.Api.Models.Sys;
using Main;
using Main.Dtos;
using Main.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Share.Auth;
using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace FTSvnWeb.Api.Controllers.Auth
{
    [Authorize]
    //[Route("api/[controller]")]
    [ApiController]
    [ApiGroup("APICustomer")]
    public class MobileConfigController : ObjectControllerBase
    {
        private readonly IConfiguration _config;
        private readonly FTSMain _ftsMain;
        private readonly IMobileConfigService mobileConfigService;

        public MobileConfigController(FTSMain ftsMain, IConfiguration config, IMobileConfigService mobileConfigService) : base(ftsMain)
        {
            _ftsMain = ftsMain;
            this.mobileConfigService = mobileConfigService;
            _config = config;
        }

        //[HttpPost]
        //[AllowAnonymous]
        //[Route("api/cTokens")]
        ///// <summary>
        ///// Hàm GetTokens lấy token xác thực api chỉ tối đa 1 phút, Hàm chỉ dùng 1 lần để load dữ liệu cấu hình TH không cần đăng nhập
        ///// </summary>
        ///// <param name="secretkey"></param>
        ///// <param name="client"></param>
        ///// <param name="codeVerifier"></param>
        ///// <returns></returns>
        //public async Task<IActionResult> GetCustomerTokens(
        //    [FromForm][Required] string userid,
        //    [FromForm][Required] string password,
        //    // TRÊN HEADER CHỈ CÒN ĐÚNG BỘ KHUNG BẢO MẬT CHECKSUM:
        //    [FromHeader(Name = "X-Timestamp")][Required] string timestamp,
        //    [FromHeader(Name = "X-Nonce")][Required] string nonce,
        //    [FromHeader(Name = "X-Signature")][Required] string signature,
        //    [FromHeader(Name = "X-Device-ID")][Required] string deviceId,
        //    [FromHeader(Name = "X-Auth-Token")] string token = "" // Thằng này vẫn để trống khi chưa đăng nhập
        //)
        //{
        //    string bodyJson = string.Empty;
        //    string checkSignature = Functions.CreateSignature(timestamp, nonce, token, deviceId, bodyJson);

        //    // So sánh chuỗi Server vừa tính với cái chữ ký 'signature' do thằng Dart gửi lên
        //    if (string.IsNullOrEmpty(checkSignature) || !checkSignature.Equals(signature, StringComparison.Ordinal))
        //    {
        //        return BadRequest(new LoginResponse { Id = 1, Msg = "MSG_SECURITY_VERIFY_INVALD!" });
        //    }

        //    if (string.IsNullOrEmpty(_config["FtsvnTenant:JwtSecurityKey"]))
        //        return BadRequest(new LoginResponse { Id = 1, Msg = "MSG_SECURITY_KEY_INVALD" });

        //    if(!userid.Equals(_config["FtsvnTenant:Client"], StringComparison.Ordinal) || 
        //       !password.Equals(Functions.Decrypt(_config["FtsvnTenant:Secret"] ?? string.Empty), StringComparison.Ordinal))
        //    {
        //        return BadRequest(new LoginResponse { Id = 1, Msg = "MSG_USER_INVALD" });
        //    }

        //    string? JwtSecKey = _config.GetSection("FtsvnTenant:JwtSecurityKey").Get<string>();
        //    if (JwtSecKey == null) JwtSecKey = string.Empty;
        //    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtSecKey));
        //    var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        //    int minute = 1;
        //    var expiry = DateTime.Now.AddMinutes(minute);
        //    var Token = new JwtSecurityToken(
        //        _config["JwtIssuer"],
        //        _config["JwtAudience"],
        //        new[] {
        //            new Claim(ClaimTypes.Actor, userid),
        //            new Claim(ClaimTypes.Name, signature)
        //        },
        //        expires: expiry,
        //        signingCredentials: creds);

        //    return Ok(new LoginResponse { Id = 0, Token = new JwtSecurityTokenHandler().WriteToken(Token) });
        //}

        public record CustomerRequest(string? customerId, string? password);
        [HttpPost("api/CheckInfoCustomer"), AllowAnonymous]
        public async Task<IActionResult> CheckInfoCustomer([FromBody] CustomerRequest request)
        {
            string customerId = request.customerId ?? string.Empty;
            string password = request.password ?? string.Empty;
            if (string.IsNullOrEmpty(customerId) || string.IsNullOrEmpty(password))
            {
                return BadRequest(new Result { Id = 1, Msg = "Thông tin khách hàng chưa khớp" });
            }
            try
            {
                var result = await mobileConfigService.CheckInfoCustomer(customerId, password);
                return Ok(result);
            }
            catch
            {
                return BadRequest(new Result { Id = 2, Msg = "Lỗi hệ thống" });
            }
        }

    }
}
