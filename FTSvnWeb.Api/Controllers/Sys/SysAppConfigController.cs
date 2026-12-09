using FTSvn.Bussiness.Service.Sys;
using FTSvnWeb.Api.Attributes;
using Main;
using Main.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Share.Auth;

namespace FTSvnWeb.Api.Controllers.Sys
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [ApiGroup("HRM")]
    public class SysAppConfigController : ObjectControllerBase
    {
        private readonly ISys_App_ConfigService _obService;

        public SysAppConfigController(FTSMain ftsMain, ISys_App_ConfigService obService)
            : base(ftsMain)
        {
            _obService = obService;
        }

        /// <summary>
        /// API truyền vào APP_ID và lấy ra CONFIG. Nếu isDecrypt = true thì giải mã qua Functions.Decrypt
        /// </summary>
        /// <param name="appId">Mã ứng dụng (APP_ID)</param>
        /// <param name="isDecrypt">true: giải mã, false: giữ nguyên giá trị</param>
        /// <returns>Chuỗi CONFIG</returns>
        [HttpGet("GetConfig")]
        public async Task<IActionResult> GetConfig([FromQuery] string? appId, [FromQuery] bool? isDecrypt)
        {
            try
            {
                string targetAppId = !string.IsNullOrWhiteSpace(appId) ? appId : Request.ToText("APP_ID");
                if (string.IsNullOrWhiteSpace(targetAppId))
                    targetAppId = Request.ToText("appId");

                if (string.IsNullOrWhiteSpace(targetAppId))
                    return BadRequest(new Result(1, "APP_ID không được để trống"));

                bool decryptFlag = isDecrypt ?? Request.ToBoolean("isDecrypt");

                string? config = await _obService.GetConfigAsync(targetAppId, decryptFlag);
                return Ok(new Result(0, "MSG_SUCCESS", config ?? string.Empty));
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }
    }
}
