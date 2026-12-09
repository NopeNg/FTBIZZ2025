using FTSvn.Bussiness.Service.Hrm.Hr;
using FTSvnWeb.Api.Attributes;
using FTSvnWeb.Api.Controllers.Sys;
using FTSvnWeb.Api.Models.Sys;
using Main;
using Main.Dtos;
using Main.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Share.Auth;
using Share.Hrm.Hr;

// API lấy thông tin trình độ học vấn của nhân viên
namespace FTSvnWeb.Api.Controllers.Hrm.Hr.Employee
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [ApiGroup("HRM")]
    public class Hr_Employee_EducationController : ObjectControllerBase
    {
        private readonly IHr_Employee_EducationService _obService;
        private readonly FTSMain _ftsMain;

        public Hr_Employee_EducationController(
            FTSMain ftsMain,
            IHr_Employee_EducationService obService)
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
                PageView<Hr_Employee_EducationViewModel> data = await _obService.GetEduByUser<Hr_Employee_EducationViewModel>(request);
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
