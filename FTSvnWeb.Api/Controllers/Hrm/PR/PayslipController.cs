using FTSvn.Bussiness.Cache;
using FTSvn.Bussiness.Service.Hrm.PR;
using FTSvnWeb.Api.Attributes;
using FTSvnWeb.Api.Controllers.Sys;
using Main;
using Main.Dtos;
using Main.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Share.Auth;
using Share.Hrm.Hr;
using Share.Hrm.PR;
using Share.Permission;
using System.Security.Claims;

namespace FTSvnWeb.Api.Controllers.Hrm.PR
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [ApiGroup("HRM")]
    public class PayslipController : ObjectControllerBase
    {
        private readonly IPr_Employee_Salary_NewService _obService;

        // Constructor Injection
        public PayslipController(FTSMain ftsMain, IPr_Employee_Salary_NewService obService) 
            : base(ftsMain)
        {
            _obService = obService;
        }

        //GET: api/Payslip/Get
        [HttpGet("GetPaylipsYearByUser")]
        public async Task<IActionResult> GetPaylipsYearByUser(int year, string? tkType)
        {
            Result? except = null;
            try
            {
                string? user_id = User.FindFirstValue("user_id");
                if(string.IsNullOrWhiteSpace(user_id))
                    throw new NotImplementedException("MSG_USER_INVALID");
                string? employeeId = await PermissionCache.GetEmployeeId(user_id);

                var response = await _obService.GetPaylipsYear(year, employeeId, tkType);
                return Ok(new Result { Id = 0, Data = new { response.ApiTransmitUrl, response.Payslips } });
            }
            catch (Exception ex)
            {
                except = new Result(ex);
                return BadRequest(except);
            }
        }
    }
}
