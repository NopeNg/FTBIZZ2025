using FTSvn.Bussiness.Service.Hrm.DM;
using FTSvn.Bussiness.Service.Hrm.Hr;
using FTSvn.Bussiness.Service.Incosaf;
using FTSvn.Bussiness.Service.Sys;
using FTSvnWeb.Api.Attributes;
using FTSvnWeb.Api.Controllers.Sys;
using Main;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client.NativeInterop;
using Share.Auth;

namespace FTSvnWeb.Api.Controllers.Hrm.Hr.Employee
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [ApiGroup("HRM")]
    [ApiGroup("ICS")]
    public class Hr_Employee_EContractController : ObjectControllerBase
    {
        private readonly IHr_Employee_EContractService _eContractService;
        public Hr_Employee_EContractController(FTSMain ftsMain,
            IHr_Employee_EContractService eContractService
            ) : base(ftsMain)
        {
            _eContractService = eContractService;
        }
        /// <summary>
        /// Lấy danh sách hợp đồng của nhân viên
        /// </summary>
        /// <param name="employee_id">Mã nhân viên</param>
        /// <returns></returns>
        [HttpGet("EmployeeEContract")]
        public async Task<IActionResult> Get_Employee_EContract([FromQuery] string employee_id)
        {
            try
            {
                var data = await _eContractService.GetEmployeeEContractAsync(employee_id);
                if (data != null && data.Count > 0)
                {
                    return Ok(new Result(0, "Success", data));
                }
                return Ok(new Result(1, "Invalid Employee EContract"));
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(1, ex.Message));
            }
        }

    }
}
