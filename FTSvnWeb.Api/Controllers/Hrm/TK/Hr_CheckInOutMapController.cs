using FTSvn.Bussiness.Service.Hrm.Leave;
using FTSvn.Bussiness.Service.Hrm.TK;
using FTSvn.Data.Entities.Hrm.TK;
using FTSvn.Data.Repositories.Hrm.TK;
using FTSvnWeb.Api.Attributes;
using FTSvnWeb.Api.Controllers.Sys;
using Main;
using Main.Dtos;
using Main.Extensions;
using Main.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Share.Auth;
using Share.Hrm.Leave;
using Share.Hrm.TK;
using Share.Incosaf;
using Share.Permission;
using Share.Utilities;
using System.Security.Claims;
using static Share.Constants.ApiRoutes;

namespace FTSvnWeb.Api.Controllers.Hrm.TK
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [ApiGroup("HRM")]
    public class Hr_CheckInOutMapController : ObjectControllerBase
    {
        private readonly IHr_Time_Checkinout_MapService _checkIn;
        // Constructor Injection
        public Hr_CheckInOutMapController(FTSMain ftsMain, IHr_Time_Checkinout_MapService checkIn)
            : base(ftsMain)
        {
            _checkIn = checkIn;
        }

        [HttpPost("AddNewGPS")]
        [Permission(Hr_CheckInOutMap.AddNewGPS)]
        public async Task<IActionResult> AddNewGPS(string type)
        {
            Result? except = null;
            try
            {
                string? employeeId = UserContext.employeeId;
                if (string.IsNullOrWhiteSpace(employeeId))
                    throw new InvalidOperationException("MSG_EMPLOYEE_ID_INVALID");
                if (type is not ("" or "in" or "out"))
                    throw new ArgumentException("Invalid CHECK_TYPE");

                var dataModel = await _checkIn.NewRows(
                    new List<HrTimeCheckinoutMapModel> {
                        new() { 
                            IS_ONLINE = true, 
                            CHECK_TYPE = type ?? string.Empty,
                            EMPLOYEE_ID = employeeId,
                            EMPLOYEE_ID_REG = employeeId,
                        }
                    }
                );
                return Ok(dataModel);
            }
            catch (Exception ex)
            {
                except = new Result(ex);
                return BadRequest(except);
            }
        }

        [HttpPost("AddNewInOut")]
        [Permission(Hr_CheckInOutMap.AddNewInOut)]
        public async Task<IActionResult> AddNewInOut(string type)
        {
            Result? except = null;
            try
            {
                string? employeeId = UserContext.employeeId;
                if (string.IsNullOrWhiteSpace(employeeId))
                    throw new InvalidOperationException("MSG_EMPLOYEE_ID_INVALID");
                if (type is not ("" or "in" or "out"))
                    throw new ArgumentException("Invalid CHECK_TYPE");
                
                var dataModel = await _checkIn.NewRows(
                    new List<HrTimeCheckinoutMapModel> {
                        new() {
                            IS_ONLINE = false,
                            CHECK_TYPE = type ?? string.Empty,
                            EMPLOYEE_ID = employeeId,
                            EMPLOYEE_ID_REG = employeeId,
                        }
                    }
                );
                return Ok(dataModel);
            }
            catch (Exception ex)
            {
                except = new Result(ex);
                return BadRequest(except);
            }
        }


        [HttpPost("ResetStep")]
        [Permission(Hr_CheckInOutMap.ResetStep)]
        public async Task<IActionResult> ResetStep([FromBody] HrTimeCheckinoutMapModel data)
        {
            try
            {
                var result = await _checkIn.ResetStep<HrTimeCheckinoutMapModel>(data);
                return Ok(new Result(0, "Update Successful !", result));
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(1, ex.Message));
            }
        }

        [HttpPost("GetReasonErr")]
        [Permission(Hr_CheckInOutMap.GetReasonErr)]
        public async Task<IActionResult> GetReasonErr()
        {
            try
            {
                var result = await _checkIn.GetReasonErrAsync();
                return Ok(new Result(0, "Update Successful !", result));
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(1, ex.Message));
            }
        }

        [HttpPost("ReadByUser")]
        [Permission(Hr_CheckInOutMap.ReadByUser)]
        public async Task<IActionResult> ReadByUser([FromBody] GridRequest request)
        {
            Result? except = null;
            try
            {
                string? employeeId = UserContext.employeeId;
                if (string.IsNullOrWhiteSpace(employeeId))
                    throw new InvalidOperationException("MSG_EMPLOYEE_ID_INVALID");

                /* Ép buộc lấy mã nhân viên theo user Claim */
                request.Param["employee_id"] = employeeId;
                request.Param["employee_id_reg"] = string.Empty;
                request.Param["step_employee_id"] = string.Empty;
                PageView<HrTimeCheckinoutMapModel> dataModel = await _checkIn.GetMobilePaging<HrTimeCheckinoutMapModel>(request);
                return Ok(dataModel);
            }
            catch (Exception ex)
            {
                except = new Result(ex);
                return BadRequest(except);
            }
        }

        [HttpPost("ReadByApprover")]
        [Permission(Hr_CheckInOutMap.ReadByApprover)]
        public async Task<IActionResult> ReadByApprover([FromBody] GridRequest request)
        {
            Result? except = null;
            try
            {
                string? employeeId = UserContext.employeeId;
                if (string.IsNullOrWhiteSpace(employeeId))
                    throw new InvalidOperationException("MSG_EMPLOYEE_ID_INVALID");

                /* Ép buộc lấy mã nhân viên theo user Claim */
                request.Param["employee_id"] = string.Empty;
                request.Param["employee_id_reg"] = string.Empty;
                request.Param["step_employee_id"] = employeeId;
                PageView<HrTimeCheckinoutMapModel> dataModel = await _checkIn.GetMobilePaging<HrTimeCheckinoutMapModel>(request);
                return Ok(dataModel);
            }
            catch (Exception ex)
            {
                except = new Result(ex);
                return BadRequest(except);
            }
        }

        [HttpPost("Create")]
        [Permission(Hr_CheckInOutMap.Create)]
        public async Task<IActionResult> Create([FromBody] HrTimeCheckinoutMapModel data)
        {
            try
            {
                UserContext.action = UserAction.Create;
                
                if (data.IS_ONLINE) {
                    data.DATE_CHECK = DateTime.Today;
                    data.TIME_CHECK = DateTime.Now;
                }
                data.DATE_CREATE = DateTime.Now;
                data.DATE_MODIFILE = DateTime.Now;
                if (data.CHECK_TYPE == "in")
                    data.TIM_CHECK_FULL = data.TIME_CHECK.AddMinutes(-Convert.ToDouble(data.ADJ_MINUTE));
                else if (data.CHECK_TYPE == "out")
                    data.TIM_CHECK_FULL = data.TIME_CHECK.AddMinutes(Convert.ToDouble(data.ADJ_MINUTE));
                else
                    data.TIM_CHECK_FULL = data.TIME_CHECK;
                int result = await _checkIn.Create<HrTimeCheckinoutMapModel>(data);
                return Ok(new Result(0, "Update Successful !", result));
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }

        [HttpPost("Update")]
        [Permission(Hr_CheckInOutMap.Update)]
        public async Task<IActionResult> Update([FromBody] HrTimeCheckinoutMapModel data)
        {
            try
            {
                data.DATE_MODIFILE = DateTime.Now;
                if (data.CHECK_TYPE == "in")
                    data.TIM_CHECK_FULL = data.TIME_CHECK.AddMinutes(-Convert.ToDouble(data.ADJ_MINUTE));
                else if (data.CHECK_TYPE == "out")
                    data.TIM_CHECK_FULL = data.TIME_CHECK.AddMinutes(Convert.ToDouble(data.ADJ_MINUTE));
                else
                    data.TIM_CHECK_FULL = data.TIME_CHECK;

                int result = await _checkIn.Update<HrTimeCheckinoutMapModel>(data);
                return Ok(new Result(0, "Update Successful !", result));
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }

        [HttpPost("Delete")]
        [Permission(Hr_CheckInOutMap.Delete)]
        public async Task<IActionResult> Delete([FromBody] string[] ids)
        {
            try
            {
                int result = await _checkIn.Delete(ids);
                return Ok(new Result(0, "Delete Successful !", result));
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }


        [HttpPost("Submit")]
        [Permission(Hr_CheckInOutMap.Submit)]
        public async Task<IActionResult> Submit([FromBody] SubmitRequest dto)
        {
            try
            {
                var result = await _checkIn.Submit(dto?.ids ?? new string[] { }, dto?.note ?? string.Empty);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }

        [HttpPost("Withdraw")]
        [Permission(Hr_CheckInOutMap.Withdraw)]
        public async Task<IActionResult> Withdraw([FromBody] WithdrawRequest dto)
        {
            try
            {
                var result = await _checkIn.Withdraw(dto?.ids ?? new string[] { }, dto?.note ?? string.Empty);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }


        [HttpPost("Approval")]
        [Permission(Hr_CheckInOutMap.Approval)]
        public async Task<IActionResult> Approval([FromBody] SubmitRequest dto)
        {
            try
            {
                var result = await _checkIn.Approval(dto?.ids ?? new string[] { }, dto?.note ?? string.Empty);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }

        [HttpPost("Cancel")]
        [Permission(Hr_CheckInOutMap.Cancel)]
        public async Task<IActionResult> Cancel([FromBody] SubmitRequest dto)
        {
            try
            {
                var result = await _checkIn.Cancel(dto?.ids ?? new string[] { }, dto?.note ?? string.Empty);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }


    }
}
