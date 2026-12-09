using FTSvnWeb.Api.Attributes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Share.Auth;

namespace FTSvnWeb.Api.Controllers.Sys
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [ApiGroup("HRM")]
    public class MfaConfigController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public MfaConfigController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet("GetWebConfig")]
        public IActionResult GetWebConfig()
        {
            try
            {
                var result = new
                {
                    expiryInMinute = _configuration.GetValue<int>("MFA:Web:expiryInMinute"),
                    refreshTokenInDay = _configuration.GetValue<int>("MFA:Web:refreshTokenInDay")
                };

                return Ok(new Result(0, "MSG_SUCCESS", result));
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(2, ex.Message));
            }
        }
    }
}
