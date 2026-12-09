using FTSvn.Bussiness.Service.Hrm.Hr;
using FTSvn.Data.Entities.Hrm.Hr;
using FTSvnWeb.Api.Attributes;
using FTSvnWeb.Api.Controllers.Sys;
using FTSvnWeb.Api.Models.Sys;
using Main;
using Main.Dtos;
using Main.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using Share.Auth;
using Share.Constants;
using Share.Hrm.Hr;
using static Share.Constants.ApiRoutes;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace FTSvnWeb.Api.Controllers.Hrm.Hr.DM
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [ApiGroup("HRM")]
    public class Dm_Hrm_WorkdayController : ObjectControllerBase
    {
        private readonly IDm_Hrm_WorkdayService _obService;
        private readonly FTSMain _ftsMain;

        // Constructor Injection
        public Dm_Hrm_WorkdayController(FTSMain ftsMain, IDm_Hrm_WorkdayService obService) 
            : base(ftsMain)
        {
            _ftsMain = ftsMain;
            _obService = obService;
        }

        //GET: api/Dm_Hrm_Workday/GetWorkDayForLeave
        [HttpGet("GetWorkDayForLeave")]
        [Permission(ApiRoutes.Dm_Hrm_Workday.GetWorkDayForLeave)]
        public async Task<IActionResult> GetWorkDayForLeave()
        {
            Result? except = null;
            try
            {
                Dictionary<string, object>? parameters = new Dictionary<string, object>()
                {
                    { "idlist", Request.ToText("idlist") },
                    { "values", Request.ToText("values") },
                    { "Filter", Request.ToText("Filter") },
                };
                PageView<Dm_Hrm_WorkdayModel> dataModel = await _obService.GetWorkDayForLeave(parameters);
                return Ok(dataModel);
            }
            catch (Exception ex)
            {
                except = new Result(ex);
                return BadRequest(except);
            }
        }


    }
}
