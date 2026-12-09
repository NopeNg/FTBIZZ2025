using FTSvn.Bussiness.Cache;
using FTSvn.Bussiness.Service.Hrm.Hr;
using FTSvn.Data.Entities.Hrm.Hr;
using FTSvnWeb.Api.Attributes;
using FTSvnWeb.Api.Controllers.Sys;
using Main;
using Main.Dtos;
using Main.Extensions;
using Main.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Share.Auth;
using Share.Hrm.Hr;
using Share.Utilities;

namespace FTSvnWeb.Api.Controllers.Hrm.Hr.Employee
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [ApiGroup("HRM")]
    public class Hr_Employee_Info_ViewController : ObjectControllerBase
    {
        private readonly IHr_Employee_Info_ViewService _obService;
        private readonly IHr_AskService _hrAskService;
        private readonly FTSMain _ftsMain;

        // Constructor Injection
        public Hr_Employee_Info_ViewController(FTSMain ftsMain, IHr_Employee_Info_ViewService obService, IHr_AskService hrAskService)
            : base(ftsMain)
        {
            _ftsMain = ftsMain;
            _obService = obService;
            _hrAskService = hrAskService;
        }

        //GET: api/Hr_Employee_Info_View/GetEmployeeSub
        [HttpGet("GetEmployeeSub")]
        public async Task<IActionResult> GetEmployeeSub()
        {
            Result? except = null;
            try
            {
                Dictionary<string, object>? parameters = new Dictionary<string, object>()
                {
                    //{ "idlist", ToText("idlist") },
                    { "values", Request.ToText("values") },
                    { "Filter", Request.ToText("Filter") },
                    { "Skip", Request.ToInt32("Skip") },
                    { "Take", Request.ToInt32("Take") },
                    { "pr_org", Request.ToText("pr_org") },
                    { "nviec_date", Request.ToDateTime1("nviec_date") },
                };
                var dataModel = await _obService.GetEmployeeSub(parameters);
                return Ok(dataModel);
            }
            catch (Exception ex)
            {
                except = new Result(ex);
                return BadRequest(except);
            }
        }

        //GET: api/Hr_Employee_Info_View/GetEmployeeInfo

        [HttpPost("GetEmployeeInfo")]
        public async Task<IActionResult> GetEmployeeInfo([FromBody] GridRequest request)
        {
            Result? except = null;
            try
            {
                PageView<Hr_Employee_Info_ViewModel> data = await _obService.GetEmployeeInfo<Hr_Employee_Info_ViewModel>(request);
                except = new Result(0, "MSG_SUCCESS", data);
                return Ok(except);
            }
            catch (Exception ex)
            {
                except = new Result(ex);
                return BadRequest(except);
            }
        }

        [HttpGet("search-name-employee")]
        public async Task<IActionResult> Search_Name_Employee([FromQuery] string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return Ok(new List<EmployeeView>());

            await EmployeeViewCache.LoadCache();
            return Ok(EmployeeViewCache.SearchByName(name));
        }

        //POST: api/Hr_Employee_Info_View/GetHrAsk
        [HttpPost("GetHrAsk")]
        public async Task<IActionResult> GetHrAsk([FromBody] GridRequest request)
        {
            Result? except = null;
            try
            {
                PageView<Hr_AskViewModel> data = await _hrAskService.GetHrAsk<Hr_AskViewModel>(request);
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
