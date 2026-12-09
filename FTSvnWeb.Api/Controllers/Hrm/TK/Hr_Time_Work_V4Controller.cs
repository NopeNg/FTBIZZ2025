using FTSvn.Bussiness.Service.Hrm.TK;
using FTSvnWeb.Api.Attributes;
using FTSvnWeb.Api.Controllers.Sys;
using Main;
using Main.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Share.Auth;
using Share.Hrm.TK;

namespace FTSvnWeb.Api.Controllers.Hrm.TK
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [ApiGroup("HRM")]
    public class Hr_Time_Work_V4Controller : ObjectControllerBase
    {
        private readonly IHr_Time_Work_V4Service _obService;

        public Hr_Time_Work_V4Controller(FTSMain ftsMain, IHr_Time_Work_V4Service obService) 
            : base(ftsMain)
        {
            _obService = obService;
        }

        [HttpPost("ReadByUser")]
        //[Permission(Hr_Time_Work_V4.ReadByUser)]
        public async Task<IActionResult> ReadByUser([FromBody] GridRequest request)
        {
            try
            {
                List<HrTimeWorkV4Model> result = await _obService.ReadByUser<HrTimeWorkV4Model>(request);
                return Ok(new Result(0, "MSG_SUCCESS", result));
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }
    }
}
