using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using FTSvn.Bussiness.Service.Auth;
using FTSvn.Bussiness.Service.Sys;
using FTSvnWeb.Api.Attributes;
using Google.Apis.Auth.OAuth2;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Share.Auth;
using Share.Sys;
using Share.Utilities;
using System;

namespace YourApp.Controllers
{
  //  [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    [ApiGroup("HRM")]
    public class PushController : ControllerBase
    {
        private readonly IConfiguration _config;
        private const int PreviewMaxLength = 100; // 2 dòng trên hầu hết màn hình
        private readonly ISec_UserDeviceSessionService _sesionService;
        private readonly IPushService _push;
        public PushController(IConfiguration config, ISec_UserDeviceSessionService sessionService, IPushService push)
        {
            _config = config;
            _sesionService = sessionService;
            _push = push;
        }

        /// <summary>
        /// Send: Thông báo có tiêu đề, nội dung, link => đều khác nhau.
        /// </summary>
        [HttpPost("send")]
        public async Task<IActionResult> Send([FromBody] List<PushToken> request)
        {
            try
            {
                bool hasFid = request.Any(x => !string.IsNullOrWhiteSpace(x.Fid));
                if(hasFid)
                {
                    return Ok(await _push.SendFid(request));
                }
                return Ok(await _push.Send(request));
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }

        /// <summary>
        /// SendRequest: Gửi thông báo có link khác nhau, tiêu đề và nội dung giống nhau
        /// </summary>
        [HttpPost("send-request")]
        public async Task<IActionResult> SendRequest([FromBody] PushRequest request)
        {
            try
            {
                bool hasFid = request.Devices.Any(x => !string.IsNullOrWhiteSpace(x.Fid));
                if (hasFid)
                {
                    return Ok(await _push.SendRequestFid(request));
                }
                return Ok(await _push.SendRequest(request));
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }

        /// <summary>
        /// SendMulticast: Thông báo đẩy có chung title, nội dung, và link
        /// </summary>
        [HttpPost("send-multicast")]
        public async Task<IActionResult> SendMulticast([FromBody] PushNotify request)
        {
            try
            {
                bool hasFid = request.Fids.Any(x => !string.IsNullOrWhiteSpace(x));
                if (hasFid)
                {
                    return Ok(await _push.SendMulticastFid(request));
                }
                return Ok(await _push.SendMulticast(request));
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }
    }
}