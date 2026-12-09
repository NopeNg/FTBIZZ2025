using FTSvn.Bussiness.Service;
using FTSvn.Bussiness.Service.Auth;
using FTSvnWeb.Api.Attributes;
using FTSvnWeb.Api.Controllers.Sys;
using FTSvnWeb.Api.Extensions;
using FTSvnWeb.Api.Models.Sys;
using Main;
using Main.Extensions;
using Main.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR.Protocol;
using Share.Auth;
using Share.Sys;
using System.ComponentModel.DataAnnotations;

namespace FTSvnWeb.Api.Controllers.Auth
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [ApiGroup("SEC")]
    public class SecUserController : ObjectControllerBase
    {
        private readonly ISec_UserService _uService;
        private readonly FTSMain _ftsMain;
        private readonly SystemVar _systemVar;

        public record ChangePassParam(string UserId, string OldPassword, string NewPassword);

        public SecUserController(FTSMain ftsMain, ISec_UserService secUService)
            : base(ftsMain)
        {
            _ftsMain = ftsMain;
            _uService = secUService;
            _systemVar = ftsMain.systemVar;
        }

        [HttpGet("GetPasswordPolicy")]
        public async Task<IActionResult> GetPasswordPolicy()
        {
            Result? except = null;
            try
            {
                var policy = await _uService.GetPasswordPolicyAsync();
                if (policy == null)
                    return Ok(new Result(1, "MSG_NO_POLICY"));

                return Ok(new Result(0, "MSG_SUCCESS", policy));
            }
            catch (Exception ex)
            {
                except = new Result(ex);
                return BadRequest(except);
            }
        }
        /// <summary>
        /// hàm đổi mật khẩu người dùng
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost("ChangePass")]
        public async Task<IActionResult> ChangePass([FromBody] ChangePassParam param)
        {
            try
            {
                var result = await _uService.ChangePasswordAsync(param.UserId, param.OldPassword, param.NewPassword);
                return Ok(new Result { 
                    Id = (result.Code == ChangePasswordCode.Success) ? 0 : 1, 
                    Msg = result.Message, 
                    Data = new 
                    { 
                        errors = result.Errors 
                    }
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }
        [HttpPost("ValidatePassword")]
        public async Task<IActionResult> ValidatePassword([FromBody] ChangePassParam param)
        {
            try
            {
                var result = await _uService.ValidatePasswordPolicyAsync(param.UserId, param.NewPassword);
                return Ok(new Result { 
                    Id = (result.Code == ChangePasswordCode.Success) ? 0 : 1,
                    Msg = result.Message,
                    Data = new
                    {
                        errors = result.Errors
                    }
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }
      /// <summary>
      /// hàm dùng để lấy otp cho tính năng quên mật khẩu
      /// </summary>
        [HttpPost("SendForgotPassOTP")]
        [AllowAnonymous]
        public async Task<IActionResult> SendForgotPassOTP(
            [FromHeader(Name = "X-Timestamp")][Required] string timestamp,
            [FromHeader(Name = "X-Nonce")][Required] string nonce,
            [FromHeader(Name = "X-Signature")][Required] string signature,
            [FromHeader(Name = "X-Device-ID")][Required] string deviceId,
            [FromHeader(Name = "X-Auth-Token")] string token = ""
        )
        {
            try
            {
                string bodyJson = string.Empty;
                string checkSignature = Functions.CreateSignature(timestamp, nonce, token, deviceId, bodyJson);

                if (string.IsNullOrEmpty(checkSignature) || !checkSignature.Equals(signature, StringComparison.Ordinal))
                {
                    return BadRequest(new Result { Id = 1, Msg = "MSG_SECURITY_VERIFY_INVALD" });
                }

                var (success, workEmail) = await _uService.SendOTPAsync(Request.ToText("UserId"), _systemVar.list.ToMailSettings());
                return Ok(new Result { 
                    Id = success ? 0 : 1, 
                    Msg = success ? "MSG_SUCCESS" : "MSG_SEND_OTP_FAILED", 
                    Data = new { 
                        email = workEmail 
                    } 
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new Result { Id = 1, Msg = ex.Message });
            }
        }
        // Controller
        [HttpPost("VerifyForgotPassOTP")]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyForgotPassOTP(
            [FromHeader(Name = "X-Timestamp")][Required] string timestamp,
            [FromHeader(Name = "X-Nonce")][Required] string nonce,
            [FromHeader(Name = "X-Signature")][Required] string signature,
            [FromHeader(Name = "X-Device-ID")][Required] string deviceId,
            [FromHeader(Name = "X-Auth-Token")] string token = ""
        )
        {
            try
            {
                string bodyJson = string.Empty;
                string checkSignature = Functions.CreateSignature(timestamp, nonce, token, deviceId, bodyJson);

                if (string.IsNullOrEmpty(checkSignature) || !checkSignature.Equals(signature, StringComparison.Ordinal))
                {
                    return BadRequest(new Result(1, "MSG_SECURITY_VERIFY_INVALID"));
                }

                var result = await _uService.VerifyOTPAsync(Request.ToText("UserId"), Request.ToText("Otp"), _systemVar.list.ToMailSettings());

                if (!result.IsSuccess)
                    return BadRequest(result);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(2, ex.Message));
            }
        }
    }
}
