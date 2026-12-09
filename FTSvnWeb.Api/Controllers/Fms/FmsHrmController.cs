using FTSvn.Bussiness.Fms;
using FTSvnWeb.Api.Attributes;
using FTSvnWeb.Api.Controllers.Sys;
using Main;
using Main.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Share.Auth;
using Share.Permission;

namespace FTSvnWeb.Api.Controllers.Fms
{
    [Route("api/[controller]")]
    [ApiController]
    [ApiGroup("HRM")]
    public class FmsHrmController : ObjectControllerBase
    {
        private readonly FmsClient _fmsClient;
        public FmsHrmController(FTSMain ftsMain, FmsClient fmsClient) : base(ftsMain)
        {
            _fmsClient = fmsClient;
        }

        [Authorize]
        [HttpPost("GetFmsHrmToken")]
        public async Task<IActionResult> GetFmsHrmToken([FromBody] List<BuildClaim> buildClaims)
        {
            try
            {
                var res = await _fmsClient.TokenAsync(buildClaims);
                if (!res.IsSuccessStatusCode)
                {
                    (Result? apiError, string json) = await res.GetContentAsync<Result>();
                    if(apiError == null)
                        throw new Exception(json);
                }

                (TokenResult? rs, _) = await res.GetContentAsync<TokenResult>();
                if (rs == null || string.IsNullOrWhiteSpace(rs.Token))
                    throw new Exception("MSG_TOKEN_INVALID");

                return Ok(new { Id = 0, rs.Token, rs.Expiry });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Id = 1, Msg = ex.Message });
            }
        }

    }
}