using FTSvn.Bussiness.Service.Hrm.DM;
using FTSvnWeb.Api.Attributes;
using FTSvnWeb.Api.Controllers.Sys;
using Main;
using Main.Dtos;
using Main.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Share.Auth;
using Share.Hrm.DM;

namespace FTSvnWeb.Api.Controllers.Hrm.Hr.DM
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [ApiGroup("HRM")]
    public class Dm_Pr_ReasonController : ObjectControllerBase
    {
        private readonly IDm_Pr_ReasonService _obService;
        public Dm_Pr_ReasonController(FTSMain ftsMain,
            IDm_Pr_ReasonService obService
            ) : base(ftsMain)
        {
            _obService = obService;
        }

        [HttpPost("GetByUser")]
        public async Task<IActionResult> GetByUser([FromBody] GridRequest request)
        {
            Result? except = null;
            try
            {
                PageView<Dm_Pr_ReasonViewModel> data = await _obService.GetReasonByUser<Dm_Pr_ReasonViewModel>(request);
                except = new Result(0, "MSG_SUCCESS", data);
                return Ok(except);
            }
            catch (Exception ex)
            {
                except = new Result(ex);
                return BadRequest(except);
            }
        }

    }
}