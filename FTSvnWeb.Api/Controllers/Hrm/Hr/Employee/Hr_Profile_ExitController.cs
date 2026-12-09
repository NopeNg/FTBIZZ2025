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
//controller lịch công tác trong nước của nhân viên
namespace FTSvnWeb.Api.Controllers.Hrm.Hr.Employee
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [ApiGroup("HRM")]
    public class Hr_Profile_ExitController : ObjectControllerBase
    {
        private readonly IHr_Profile_ExitService _obService;
        private readonly FTSMain _ftsMain;

        public Hr_Profile_ExitController(
            FTSMain ftsMain,
            IHr_Profile_ExitService obService)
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
                PageView<Hr_Profile_Exit_View> data = await _obService.GetProfileByUser<Hr_Profile_Exit_View>(request);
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
