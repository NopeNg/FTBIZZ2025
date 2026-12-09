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

// API lấy thông tin người phụ thuộc (giảm trừ gia cảnh) của nhân viên
namespace FTSvnWeb.Api.Controllers.Hrm.Hr.Employee
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [ApiGroup("HRM")]
    public class Pr_Pit_ReductionController : ObjectControllerBase
    {
        private readonly IPr_Pit_ReductionService _obService;
        public Pr_Pit_ReductionController(FTSMain ftsMain,
            IPr_Pit_ReductionService obService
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
                PageView<Pr_Pit_ReductionViewModel> data = await _obService.GetPitByUser<Pr_Pit_ReductionViewModel>(request);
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
