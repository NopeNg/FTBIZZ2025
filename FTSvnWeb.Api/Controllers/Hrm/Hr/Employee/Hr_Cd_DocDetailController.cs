using FTSvn.Bussiness.Service.Hrm.Hr;
using FTSvnWeb.Api.Attributes;
using FTSvnWeb.Api.Controllers.Sys;
using Main;
using Main.Dtos;
using Main.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Share.Auth;
using Share.Hrm.Hr;

namespace FTSvnWeb.Api.Controllers.Hrm.Hr.Employee
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [ApiGroup("HRM")]
    public class Hr_Cd_DocDetailController : ObjectControllerBase
    {
        private readonly IHr_Cd_DocDetailService _obService;
        private readonly FTSMain _ftsMain;

        public Hr_Cd_DocDetailController(
            FTSMain ftsMain,
            IHr_Cd_DocDetailService obService)
            : base(ftsMain)
        {
            _ftsMain = ftsMain;
            _obService = obService;
        } 

        [HttpPost("GetByUser")]
        public async Task<IActionResult> GetByUser([FromBody] GridRequest request)
        {
            Result? except = null;
            try
            {
                PageView<Hr_Cd_DocDetailViewModel> data = await _obService.GetDocDetailByUser<Hr_Cd_DocDetailViewModel>(request);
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