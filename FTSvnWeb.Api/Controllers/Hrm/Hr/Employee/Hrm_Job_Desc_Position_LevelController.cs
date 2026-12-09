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
    public class Hrm_Job_Desc_Position_LevelController : ObjectControllerBase
    {
        private readonly IHrm_Job_Desc_Position_LevelService _obService;
        public Hrm_Job_Desc_Position_LevelController(FTSMain ftsMain,
            IHrm_Job_Desc_Position_LevelService obService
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
                PageView<Hrm_Job_Desc_Position_LevelModel> data = await _obService.GetJobDescByUser<Hrm_Job_Desc_Position_LevelModel>(request);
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
