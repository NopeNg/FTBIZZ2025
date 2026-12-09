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
    public class Hr_Employee_HeathController : ObjectControllerBase
    {
        private readonly IHr_Employee_HeathService _obService;
        private readonly FTSMain _ftsMain;

        public Hr_Employee_HeathController(
            FTSMain ftsMain,
            IHr_Employee_HeathService obService)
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
                PageView<Hr_Employee_Health_View> data = await _obService.GetHealthByUser<Hr_Employee_Health_View>(request);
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
