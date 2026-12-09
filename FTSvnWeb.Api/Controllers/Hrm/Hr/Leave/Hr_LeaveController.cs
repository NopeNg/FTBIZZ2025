using FTSvn.Bussiness.Service.Hrm.Hr;
using FTSvn.Bussiness.Service.Hrm.Leave;
using FTSvn.Bussiness.Service.JobTran;
using FTSvnWeb.Api.Attributes;
using FTSvnWeb.Api.Controllers.Sys;
using Main;
using Main.Dtos;
using Main.Extensions;
using Main.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Share.Auth;
using Share.Constants;
using Share.Hrm.DM;
using Share.Hrm.Hr;
using Share.Hrm.Leave;
using Share.Utilities;
using System.Data;
using System.Data.Common;
using System.Dynamic;
using System.Text.Json;
using static Share.Constants.ApiRoutes;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace FTSvnWeb.Api.Controllers.Hrm.Hr.Leave
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [ApiGroup("HRM")]
    public class Hr_LeaveController : ObjectControllerBase
    {
        private readonly IHr_Employee_Leave_AboutService _obService;
        private readonly IDm_Hr_Leave_ReasonService _obLeave_ReasonService;
        private readonly IHr_Employee_InfoService _obEmployee_InfoService;
        private readonly FTSMain _ftsMain;
        public record SetValueParam(List<LeaveAboutModel> models, string localNetWork);

        // Constructor Injection
        public Hr_LeaveController(FTSMain ftsMain, IHr_Employee_Leave_AboutService obService, IDm_Hr_Leave_ReasonService obLeave_ReasonService, IHr_Employee_InfoService obEmployee_InfoService)
            : base(ftsMain)
        {
            _ftsMain = ftsMain;
            _obService = obService;
            _obLeave_ReasonService = obLeave_ReasonService;
            _obEmployee_InfoService = obEmployee_InfoService;
        }
        public static List<ExpandoObject> ConvertDataTableToList(DataTable dt)
        {
            var convertedList = new List<ExpandoObject>();
            foreach (DataRow row in dt.Rows)
            {
                IDictionary<string, object> expando = new ExpandoObject()!;
                foreach (DataColumn column in dt.Columns)
                {
                    // Ð?m b?o tên c?t (Key) kh?p v?i tên c?t trong Grid
                    // và giá tr? không ph?i DBNull
                    //expando.Add(column.ColumnName, row[column] is DBNull ? null : row[column]);
                    if (column.ColumnName != null)
                    {
                        var value = row[column] is DBNull ? null : row[column];
                        expando.Add(column.ColumnName, value!);
                    }
                }
                convertedList.Add((ExpandoObject)expando!);
            }
            return convertedList;
        }


        [HttpPost("AddNew")]
        [Permission(Hr_Leave.AddNew)]
        public async Task<IActionResult> AddNew()
        {
            Result? except = null;
            try
            {
                string? employeeId = UserContext.employeeId;
                if (string.IsNullOrWhiteSpace(employeeId))
                    throw new InvalidOperationException(SysErrors.EmployeeIdInvaid);

                var dataModel = await _obService.NewRows(
                    new List<LeaveAboutModel>
                    {
                        new() { EMPLOYEE_ID = employeeId, EMPLOYEE_ID_REG = employeeId }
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

        [HttpPost("Create")]
        [Permission(Hr_Leave.Create)]
        public async Task<IActionResult> Create([FromBody] LeaveAboutModel data)
        {
            try
            {
                UserContext.action = UserAction.Create;
                data.DATE_CREATE = DateTime.Now;
                data.DATE_ADD_NEW = DateTime.Now;
                data.DATE_MODIFILE = DateTime.Now;
                int result = await _obService.Create<LeaveAboutModel>(data);
                return Ok(new Result(0, "Update Successful !", result));
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }

        [HttpPost("Update")]
        [Permission(Hr_Leave.Update)]
        public async Task<IActionResult> Update([FromBody] LeaveAboutModel data)
        {
            try
            {
                data.DATE_MODIFILE = DateTime.Now;
                int result = await _obService.Update<LeaveAboutModel>(data);
                return Ok(new Result(0, "Update Successful !", result));
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }

        [HttpPost("Delete")]
        [Permission(Hr_Leave.Delete)]
        public async Task<IActionResult> Delete([FromBody] string[] ids)
        {
            try
            {
                int result = await _obService.Delete<LeaveAboutModel>(ids);
                return Ok(new Result(0, "Delete Successful !", result));
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }

        [HttpPost("Submit")]
        [Permission(Hr_Leave.Submit)]
        public async Task<IActionResult> Submit([FromBody] SubmitRequest dto)
        {
            try
            {
                var result = await _obService.Submit(dto?.ids ?? new string[] { }, dto?.note ?? string.Empty);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }

        [HttpPost("Withdraw")]
        [Permission(Hr_Leave.Withdraw)]
        public async Task<IActionResult> Withdraw([FromBody] WithdrawRequest dto)
        {
            try
            {
                var result = await _obService.Withdraw(dto?.ids ?? new string[] { }, dto?.note ?? string.Empty);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }


        [HttpPost("ReadByUser")]
        [Permission(Hr_Leave.ReadByUser)]
        public async Task<IActionResult> ReadByUser([FromBody] GridRequest request)
        {
            Result? except = null;
            try
            {
                string? employeeId = UserContext.employeeId;
                if (string.IsNullOrWhiteSpace(employeeId))
                    throw new InvalidOperationException("MSG_EMPLOYEE_ID_INVALID");

                /* Ép bu?c l?y mã nhân viên theo user Claim */
                request.Param["employee_id"] = employeeId;
                request.Param["employee_id_reg"] = string.Empty;
                request.Param["step_employee_id"] = string.Empty;
                PageView<LeaveAboutModel> dataModel = await _obService.GetDataPaging(request);
                return Ok(dataModel);
            }
            catch (Exception ex)
            {
                except = new Result(ex);
                return BadRequest(except);
            }
        }

        [HttpPost("ReadByApprover")]
        [Permission(Hr_Leave.ReadByApprover)]
        public async Task<IActionResult> ReadByApprover([FromBody] GridRequest request)
        {
            Result? except = null;
            try
            {
                string? employeeId = UserContext.employeeId;
                if (string.IsNullOrWhiteSpace(employeeId))
                    throw new InvalidOperationException("MSG_EMPLOYEE_ID_INVALID");

                /* Ép bu?c l?y mã nhân viên theo user Claim */
                request.Param["employee_id"] = string.Empty;
                request.Param["employee_id_reg"] = string.Empty;
                request.Param["step_employee_id"] = employeeId;
                PageView<LeaveAboutModel> dataModel = await _obService.GetDataPaging(request);
                return Ok(dataModel);
            }
            catch (Exception ex)
            {
                except = new Result(ex);
                return BadRequest(except);
            }
        }

        [HttpPost("ResetStep")]
        [Permission(Hr_Leave.ResetStep)]
        public async Task<IActionResult> ResetStep([FromBody] LeaveAboutModel data)
        {
            try
            {
                var result = await _obService.ResetStep<LeaveAboutModel>(data);
                return Ok(new Result(0, string.Empty, result));
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(1, ex.Message));
            }
        }


        [HttpPost("Approval")]
        [Permission(Hr_Leave.Approval)]
        public async Task<IActionResult> Approval([FromBody] SubmitRequest dto)
        {
            try
            {
                var result = await _obService.Approval(dto?.ids ?? new string[] { }, dto?.note ?? string.Empty);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }

        [HttpPost("Cancel")]
        [Permission(Hr_Leave.Cancel)]
        public async Task<IActionResult> Cancel([FromBody] SubmitRequest dto)
        {
            try
            {
                var result = await _obService.Cancel(dto?.ids ?? new string[] { }, dto?.note ?? string.Empty);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }



        //GET: api/Hr_Leave/Get
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            Result? except = null;
            try
            {
                Dictionary<string, object>? parameters = new Dictionary<string, object>()
                {
                    { "Skip", Request.ToInt32("Skip") },
                    { "Take", Request.ToInt32("Take") },
                    { "Employee_Id", Request.ToText("employee_id") },
                    { "PrkeyList", Request.ToText("PrkeyList") },
                    { "Step_Employee_Id", Request.ToText("Step_Employee_Id") },
                    { "Start", Request.ToDateTime("Start") },
                    { "End", Request.ToDateTime("End") },
                    { "Status", Request.ToText("Status") },
                    { "Pr_Org_Id", Request.ToText("Pr_Org_Id") },
                    { "IsManage", Request.ToBoolean("IsManage") },
                    { "IsShowByStep", Request.ToInt32("IsShowByStep") },
                    { "IsNotShowByStep", Request.ToInt32("IsNotShowByStep") },
                    { "diff_cancel", Request.ToBoolean("diff_cancel") },
                    { "diff_approved", Request.ToBoolean("diff_approved") },
                    { "Datefilter", Request.ToText("Datefilter") == "ACP_DATE" ? "ACP_DATE" : "ACP_DAY_START" },
                };
                PageView<LeaveAboutModel> dataModel = await _obService.GetAllPaging<LeaveAboutModel>(parameters);
                return Ok(dataModel);
            }
            catch (Exception ex)
            {
                except = new Result(ex);
                return BadRequest(except);
            }
        }

        //[HttpPost("NewRows")]
        //public override async Task<IActionResult> NewRows([FromBody] Dictionary<string, object> parameters)
        //{
        //    Result? except = null;
        //    try
        //    {
        //        List<LeaveAboutModel> dataModel = new();
        //        if (parameters != null)
        //        {
        //            Dictionary<string, object>? param = parameters.ToPlainObject();
        //            dataModel = await _obService.NewRows<LeaveAboutModel>(param);
        //        }

        //        return Ok(dataModel);
        //    }
        //    catch (Exception ex)
        //    {
        //        except = new Result(ex);
        //        return BadRequest(except);
        //    }
        //}

        //[HttpPost("SetValueNumDay")] public async Task<IActionResult> SetValueNumDay([FromBody] SetValueParam param)
        //{
        //    Result? except = null;
        //    try
        //    {
        //        List<LeaveAboutModel> resultModels = await _obService.SetValueNumDayAsync(param.models!);
        //        return Ok(resultModels);
        //    }
        //    catch (Exception ex)
        //    {
        //        except = new Result(ex);
        //        return BadRequest(except);
        //    }
        //}

        // GET: api/Hr_Leave/Read
        [HttpGet("Read")]
        public override Task<IActionResult> Read()
        {
            Result? except = null;
            try
            {
                DataTable dt = new DataTable();
                //lay cac menu trong sys_menu
                //string sql = $@" SELECT DISTINCT  
                //            Menu.MENU_ID , Menu.MENU_TITLE,'' AS MENU_NAME, Menu.MENU_CODE,
                //      Menu.PROJECT_ID,
                //            Menu.MODULE_ID,
                //            Menu.MENU_LEVEL,
                //            Menu.MENU_ORDER,
                //            Menu.MENU_TYPE,
                //            Menu.CONTROLLER,
                //            Menu.ACTION,
                //            Menu.MENU_ICON,
                //            Menu.PARENT_ID,
                //            Menu.MENU_GROUP,
                //            Menu.SEF_URL,
                //            Menu.ACTIVE,
                //            Menu.MENU_TAG,
                //            Menu.KEYWORD,
                //            Perm.IS_VIEW,
                //      Perm.IS_EXECUTE
                //    FROM    SYS_MENU_WEB Menu
                //    INNER JOIN SEC_PERMISSION_NEW Perm ON Perm.FUNCTION_ID = Menu.MENU_ID 
                //        AND Perm.PERMISSION_TYPE = 'WEB' AND Perm.IS_VIEW = 1
                //        AND Perm.USER_GROUP_ID IN (SELECT DataStr from FUNCSplitToTable(@USER_GROUP_ID))
                //    ORDER BY MENU_LEVEL, MENU_ORDER ";
                //DbCommand cmd = _ftsMain.CreateCommand(sql);
                //_ftsMain.AddParameter(cmd, "@USER_GROUP_ID", DbType.String, user_group);
                //dt = _ftsMain.LoadDataTable(cmd, "SYS_MENU");
                //foreach (DataRow row in dt.Rows)
                //{
                //    DataRow[] isExe = dt.Select($@" MENU_ID = '{row["MENU_ID"]}' AND IS_EXECUTE = 1 ");
                //    if (isExe.Length > 0)
                //    {
                //        row["IS_EXECUTE"] = 1;
                //    }
                //}
                /* l?c các dòng có d? li?u duy nh?t */
                dt = dt.DefaultView.ToTable(true);
                except = new Result(0, "MSG_SUCCESS", JsonConvert.SerializeObject(dt));
            }
            catch (Exception ex)
            {
                except = new Result(ex);
                return Task.FromResult<IActionResult>(BadRequest(except));
            }
            return Task.FromResult<IActionResult>(Ok(except));
        }

        [HttpGet("SysObject")]
        public override Task<IActionResult> SysObject()
        {
            Result? response = null;
            try
            {
                DataSet ds = new DataSet();
                if (ds.Tables.IndexOf("JOB_TRAN_STATUS") < 0)
                {
                    DbCommand cmd = _ftsMain.DbMain.CreateCommand($@"SELECT JOB_TRAN_STATUS_ID, JOB_TRAN_STATUS_NAME, JOB_TRAN_STATUS_NAME_OTHER FROM JOB_TRAN_STATUS WHERE ACTIVE = 1 ");
                    _ftsMain.DbMain.LoadDataSet(cmd, ds, "JOB_TRAN_STATUS");
                }
                if (ds.Tables.IndexOf("JOB_TRAN") < 0)
                {
                    DbCommand cmd = _ftsMain.DbMain.CreateCommand($@"SELECT JOB_TRAN_ID, JOB_TRAN_NAME FROM JOB_TRAN WHERE ACTIVE = 1 AND JOB_TRAN_GROUP_ID = '{Job_Tran_Group.LEAVE_ABOUT}' ");
                    _ftsMain.DbMain.LoadDataSet(cmd, ds, "JOB_TRAN");
                }
                if (ds.Tables.IndexOf("DM_HR_LEAVE_REASON") < 0)
                {
                    DbCommand cmd = _ftsMain.DbMain.CreateCommand($@"SELECT LEAVE_REASON_ID, LEAVE_REASON_NAME, ACTIVE_WEB FROM DM_HR_LEAVE_REASON WHERE ACTIVE = 1 ");
                    _ftsMain.DbMain.LoadDataSet(cmd, ds, "DM_HR_LEAVE_REASON");
                }
                //if (ds.Tables.IndexOf("DM_FROM") < 0)
                //{
                //    ds.Tables.Add(Hr_LOT_Status.Dm_From(_ftsMain).Copy());
                //}
                //if (ds.Tables.IndexOf("DM_TO") < 0)
                //{
                //    ds.Tables.Add(Hr_LOT_Status.Dm_To(_ftsMain).Copy());
                //}
                response = new Result(0, "MSG_SUCCESS", JsonConvert.SerializeObject(ds));
            }
            catch (Exception ex)
            {
                response = new Result(ex);
                return Task.FromResult<IActionResult>(BadRequest(response));
            }
            return Task.FromResult<IActionResult>(Ok(response));
        }

        //GET: api/Dm_Hr_Leave_Reason/Read
        [HttpPost("GetLeaveResason")]
        [Permission(Hr_Leave.GetLeaveResason)]
        public async Task<IActionResult> GetLeaveResason([FromBody] GridRequest request)
        {
            Result? except = null;
            try
            {
                PageView<Dm_Hr_Leave_ReasonModel> data = await _obLeave_ReasonService.GetLeaveResasonForDay<Dm_Hr_Leave_ReasonModel>(request);
                except = new Result(0, "MSG_SUCCESS", data);
                return Ok(except);
            }
            catch (Exception ex)
            {
                except = new Result(ex);
                return BadRequest(except);
            }
        }

        [HttpPost("GetDm_From")]
        [Permission(Hr_Leave.GetDm_From)]
        public async Task<IActionResult> GetDm_From()
        {
            Result? except = null;
            try
            {
                List<Dm_FromModel> data = await _obService.GetDm_From();
                except = new Result(0, "MSG_SUCCESS", data);
                return Ok(except);
            }
            catch (Exception ex)
            {
                except = new Result(ex);
                return BadRequest(except);
            }
        }

        [HttpPost("GetDm_To")]
        [Permission(Hr_Leave.GetDm_To)]
        public async Task<IActionResult> GetDm_To()
        {
            Result? except = null;
            try
            {
                List<Dm_ToModel> data = await _obService.GetDm_To();
                except = new Result(0, "MSG_SUCCESS", data);
                return Ok(except);
            }
            catch (Exception ex)
            {
                except = new Result(ex);
                return BadRequest(except);
            }
        }

        //POST: api/Hr_Leave/GetEmployeeSub
        [HttpPost("GetEmployeeSub")]
        public async Task<IActionResult> GetEmployeeSub([FromBody] GridRequest request)
        {
            try
            {
                PageView<SubEmployee> data = await _obEmployee_InfoService.GetEmployeeSub<SubEmployee>(request);
                return Ok(new Result(0, "MSG_SUCCESS", data));
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }
    }
}
