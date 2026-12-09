using Azure.Core;
using FTSvn.Bussiness.Service;
using FTSvnWeb.Api.Attributes;
using FTSvnWeb.Api.Models.Sys;
using Main;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Share.Auth;
using System.Data;
using System.Data.Common;
using static System.Runtime.InteropServices.JavaScript.JSType;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace FTSvnWeb.Api.Controllers.Sys
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [ApiGroup("HRM")]
    public class NavMenuController : ControllerBase
    {
        private readonly FTSMain _ftsMain;

        // Constructor Injection
        public NavMenuController(FTSMain ftsMain)
        {
            _ftsMain = ftsMain;
        }

        // POST: api/NavMenu/Get
        [HttpGet]
        public Task<IActionResult> Get(string user_group)
        {
            Result? except = null;
            try
            {
                //string PROJECT_ID = ConfigurationManager.AppSettings["PROJECT_ID"].ToString();
                //string Module_List = this.Session.GetItem<string>("MODULE_LIST");
                //string MODULE_LIST = (Module_List == null || Module_List == string.Empty) ? ConfigurationManager.AppSettings["MODULE_LIST"].ToString() : Module_List;
                //MODULE_LIST = MODULE_LIST + ", SYS_REPORT";
                //this.Session.SetItem<string>("MODULE_LIST", MODULE_LIST);
                //string listuser = string.Join(",", this.FTSMain.UserInfo.ListUserGroupID
                //    .Split(',').Where(x => !string.IsNullOrEmpty(x)).Distinct());
                //lay cac menu trong sys_menu
                string sql = $@" SELECT DISTINCT  
                            Menu.MENU_ID , Menu.MENU_TITLE,'' AS MENU_NAME, Menu.MENU_CODE,
		                    Menu.PROJECT_ID,
                            Menu.MODULE_ID,
                            Menu.MENU_LEVEL,
                            Menu.MENU_ORDER,
                            Menu.MENU_TYPE,
                            Menu.CONTROLLER,
                            Menu.ACTION,
                            Menu.MENU_ICON,
                            Menu.PARENT_ID,
                            Menu.MENU_GROUP,
                            Menu.SEF_URL,
                            Menu.ACTIVE,
                            Menu.MENU_TAG,
                            Menu.KEYWORD,
                            Perm.IS_VIEW,
		                    Perm.IS_EXECUTE
                    FROM    SYS_MENU_WEB Menu
                    INNER JOIN SEC_PERMISSION_NEW Perm ON Perm.FUNCTION_ID = Menu.MENU_ID 
                        AND Perm.PERMISSION_TYPE = 'WEB' AND Perm.IS_VIEW = 1
                        AND Perm.USER_GROUP_ID IN (SELECT DataStr from FUNCSplitToTable(@USER_GROUP_ID))
                    ORDER BY MENU_LEVEL, MENU_ORDER ";
                DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
                _ftsMain.DbMain.AddParameter(cmd, "@USER_GROUP_ID", DbType.String, user_group);
                DataTable dt = _ftsMain.DbMain.LoadDataTable(cmd, "SYS_MENU");
                foreach (DataRow row in dt.Rows)
                {
                    DataRow[] isExe = dt.Select($@" MENU_ID = '{row["MENU_ID"]}' AND IS_EXECUTE = 1 ");
                    if (isExe.Length > 0)
                    {
                        row["IS_EXECUTE"] = 1;
                    }
                }
                /* lọc các dòng có dữ liệu duy nhất */
                dt = dt.DefaultView.ToTable(true);
                except = new Result(0, "MSG_SUCCESS", JsonConvert.SerializeObject(dt));
            }
            catch (Exception ex) { 
                except = new Result(ex);
                return Task.FromResult<IActionResult>(BadRequest(except));
            }
            return Task.FromResult<IActionResult>(Ok(except));
        }
    }
}
