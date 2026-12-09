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
//controller lấy thông tin khóa đào tạo nội bộ của thông tin chi tiết
namespace FTSvnWeb.Api.Controllers.Hrm.Hr.Employee
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    [ApiGroup("HRM")]
    public class Hr_Training_EmployeeController : ObjectControllerBase
    {
        private readonly IHr_Training_EmployeeService _obService;
        private readonly FTSMain _ftsMain;

        public Hr_Training_EmployeeController(
            FTSMain ftsMain,
            IHr_Training_EmployeeService obService) : base(ftsMain)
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
                PageView<Hr_Training_EmployeeView> data = await _obService.GetTrainingByUser<Hr_Training_EmployeeView>(request);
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
