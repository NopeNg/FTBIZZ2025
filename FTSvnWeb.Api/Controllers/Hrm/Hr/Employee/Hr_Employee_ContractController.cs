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
    [ApiGroup("ICS")]
    public class Hr_Employee_ContractController : ObjectControllerBase
    {
        private readonly IHr_Employee_ContractService _contractService;
        public Hr_Employee_ContractController(FTSMain ftsMain,
            IHr_Employee_ContractService contractService
            ) : base(ftsMain)
        {
            _contractService = contractService;
        }
        /// <summary>
        /// Lấy danh sách hợp đồng của nhân viên
        /// </summary>
        /// <param name="employee_id">Mã nhân viên</param>
        /// <returns></returns>
        [HttpGet("EmployeeContract")]
        public async Task<IActionResult> Get_Employee_Contract([FromQuery] string employee_id)
        {
            try
            {
                var data = await _contractService.GetEmployeeContractAsync(employee_id);
                if (data != null && data.Count > 0)
                {
                    return Ok(new Result(0, "Success", data));
                }
                return Ok(new Result(1, "Invalid Employee Contract"));
            }
            catch (Exception ex)
            {
                return Ok(new Result(ex));
            }
        }


        [HttpPost("GetByUser")]
        public async Task<IActionResult> GetByUser([FromBody] GridRequest request)
        {
            Result? except = null;
            try
            {
                PageView<Hr_Employee_Contract_ViewModel> data = await _contractService.GetContractByUser<Hr_Employee_Contract_ViewModel>(request);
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
