using FTSvn.Bussiness.Service.JobTran;
using FTSvnWeb.Api.Attributes;
using FTSvnWeb.Api.Controllers.Sys;
using FTSvnWeb.Api.Models.Sys;
using Main;
using Main.Dtos;
using Main.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Share.Auth;
using Share.JobTran;
using System.Data;
using System.Data.Common;
using System.Dynamic;
using System.Text.Json;
using System.Text.Json.Serialization;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace FTSvnWeb.Api.Controllers.JobTran
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [ApiGroup("HRM")]
    public class Job_Tran_StatusController : ObjectControllerBase
    {
        private readonly IJobStatusService _obService;
        private readonly FTSMain _ftsMain;

        // Constructor Injection
        public Job_Tran_StatusController(FTSMain ftsMain, IJobStatusService obService) 
            : base(ftsMain)
        {
            _ftsMain = ftsMain;
            _obService = obService;
        }

        //GET: api/Hr_Leave/Get
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            Result? except = null;
            try
            {
                int Skip = Request.ToInt32("Skip");
                int Take = Request.ToInt32("Take");
                PageView<JobTranStatusModel> dataModel = new();
                Dictionary<string, object>? parameters = new Dictionary<string, object>()
                {
                    { "Skip", Skip },
                    { "Take", Take },
                    { "PrkeyList", Request.ToText("PrkeyList") },
                };
                if (Skip == 0 && Take == 0)
                {
                    dataModel = await _obService.GetAllData<JobTranStatusModel>(parameters);
                }
                else
                {
                    dataModel = await _obService.GetAllPaging<JobTranStatusModel>(parameters);
                }
                return Ok(dataModel);
            }
            catch (Exception ex)
            {
                except = new Result(ex);
                return BadRequest(except);
            }
        }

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
                /* lọc các dòng có dữ liệu duy nhất */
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

        [HttpPost("Add")]
        public Task<IActionResult> Add([FromBody] JsonElement jsonElement)
        {
            Result? except = null;
            try
            {
                DataTable dt = new DataTable();
                /* lọc các dòng có dữ liệu duy nhất */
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

        [HttpPost("Update")]
        public Task<IActionResult> Update([FromBody] JsonElement jsonElement)
        {
            Result? except = null;
            try
            {
                DataTable dt = new DataTable();
                /* lọc các dòng có dữ liệu duy nhất */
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

        [HttpDelete("Delete")]
        public Task<IActionResult> Delete(string value)
        {
            Result? except = null;
            try
            {
                DataTable dt = new DataTable();
                /* lọc các dòng có dữ liệu duy nhất */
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

    }
}
