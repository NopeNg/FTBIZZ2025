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

namespace FTSvnWeb.Api.Controllers.Hrm.Hr.Employee
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [ApiGroup("HRM")]
    public class Hr_Employee_Emergency_ContactController : ObjectControllerBase
    {
        private readonly IHr_Employee_Emergency_ContactService _obService;
        private readonly FTSMain _ftsMain;

        public Hr_Employee_Emergency_ContactController(
            FTSMain ftsMain,
            IHr_Employee_Emergency_ContactService obService)
            : base(ftsMain)
        {
            _ftsMain = ftsMain;
            _obService = obService;
        }

        [HttpGet("{employeeId}")]
        public async Task<IActionResult> GetById([FromRoute] string employeeId)
        {
            Result? except = null;
            try
            {
                var data = await _obService.GetById<Hr_Employee_Emergency_ContactViewModel>(employeeId.Trim());
                except = new Result(0, "MSG_SUCCESS", data);
                return Ok(except);
            }
            catch (Exception ex)
            {
                except = new Result(ex);
                return BadRequest(except);
            }
        }


        [HttpPost("GetByUser")]
        public async Task<IActionResult> GetByUser([FromBody] GridRequest request)
        {
            Result? except = null;
            try
            {
                PageView<Hr_Employee_Emergency_Contact_View> data = await _obService.GetContactByUser<Hr_Employee_Emergency_Contact_View>(request);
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
