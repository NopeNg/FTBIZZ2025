using FTSvnWeb.Api.Attributes;
using FTSvnWeb.Api.Models.Sys;
using Main;
using Main.Extensions;
using Main.Utilities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Primitives;
using Newtonsoft.Json;
using Share.Auth;
using Share.Permission;
using System.Data;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace FTSvnWeb.Api.Controllers.Sys
{
    [ApiController]
    [TypeFilter(typeof(TranslateExceptionFilter))]
    public abstract class ObjectControllerBase : ControllerBase
    {
        private readonly FTSMain _ftsMain = null!;

        /// <summary>
        /// Hàm khởi tạo ObjectControllerBase
        /// </summary>
        public ObjectControllerBase() { }
        /// <summary>
        /// Hàm khởi tạo ObjectControllerBase
        /// </summary>
        /// <param name="ftsMain"></param>
        public ObjectControllerBase(FTSMain ftsMain)
        {
            _ftsMain = ftsMain;
        }

        // GET: api/Controller/Read
        [HttpGet("Read")]
        [ApiExplorerSettings(IgnoreApi = true)]
        public virtual Task<IActionResult> Read()
        {
            Result? response = null;
            try
            {
                DataTable dt = new DataTable();
                response = new Result(0, "MSG_SUCCESS", JsonConvert.SerializeObject(dt));
            }
            catch (Exception ex)
            {
                response = new Result(ex);
                return Task.FromResult<IActionResult>(BadRequest(response));
            }
            return Task.FromResult<IActionResult>(Ok(response));
        }

        // POST: api/Controller/NewRowsAsJson
        [HttpPost("NewRowsAsJson")]
        [ApiExplorerSettings(IgnoreApi = true)]
        public virtual async Task<IActionResult> NewRowsAsJson([FromBody] JsonElement json)
        {
            Result? except = null;
            try
            {
                Dictionary<string, object>? parameters = new()
                {
                    { "Employee_Id", json.GetText("employee_id")! },
                    { "Employee_Name", json.GetText("employee_name")! },
                    { "Employee_Id_Reg", json.GetText("Employee_Id_Reg")! },
                    { "IsManage", json.GetBool("IsManage") }
                };
                except = new Result(0, "MSG_SUCCESS", string.Empty);
            }
            catch (Exception ex)
            {
                except = new Result(ex);
                return await Task.FromResult(BadRequest(except));
            }
            //return Ok(except);
            return await Task.FromResult(Ok(except));
        }
        [HttpPost("NewRows")]
        [ApiExplorerSettings(IgnoreApi = true)]
        public virtual async Task<IActionResult> NewRows([FromBody] Dictionary<string, object> parameters)
        {
            await Task.CompletedTask;
            Result? except = null;
            try
            {
                except = new Result(0, "MSG_SUCCESS", string.Empty);
            }
            catch (Exception ex)
            {
                except = new Result(ex);
                return BadRequest(except);
            }
            return Ok(except);
        }

        //[HttpPost("Add")]
        //public virtual Task<IActionResult> Add()
        //{
        //    Ex? except = null;
        //    try
        //    {
        //        DataTable dt = new DataTable();
        //        /* lọc các dòng có dữ liệu duy nhất */
        //        dt = dt.DefaultView.ToTable(true);
        //        except = new Ex(0, "MSG_SUCCESS", JsonConvert.SerializeObject(dt));
        //    }
        //    catch (Exception ex)
        //    {
        //        except = new Ex(ex);
        //        return Task.FromResult<IActionResult>(BadRequest(except));
        //    }
        //    return Task.FromResult<IActionResult>(Ok(except));
        //}

        //[HttpPost("Update")]
        //public virtual Task<IActionResult> Update()
        //{
        //    Ex? except = null;
        //    try
        //    {
        //        DataTable dt = new DataTable();
        //        /* lọc các dòng có dữ liệu duy nhất */
        //        dt = dt.DefaultView.ToTable(true);
        //        except = new Ex(0, "MSG_SUCCESS", JsonConvert.SerializeObject(dt));
        //    }
        //    catch (Exception ex)
        //    {
        //        except = new Ex(ex);
        //        return Task.FromResult<IActionResult>(BadRequest(except));
        //    }
        //    return Task.FromResult<IActionResult>(Ok(except));
        //}

        //[HttpPost("Delete")]
        //public virtual Task<IActionResult> Delete()
        //{
        //    Ex? except = null;
        //    try
        //    {
        //        DataTable dt = new DataTable();
        //        /* lọc các dòng có dữ liệu duy nhất */
        //        dt = dt.DefaultView.ToTable(true);
        //        except = new Ex(0, "MSG_SUCCESS", JsonConvert.SerializeObject(dt));
        //    }
        //    catch (Exception ex)
        //    {
        //        except = new Ex(ex);
        //        return Task.FromResult<IActionResult>(BadRequest(except));
        //    }
        //    return Task.FromResult<IActionResult>(Ok(except));
        //}

        // GET: api/Hr_Leave/SysObject
        [HttpGet("SysObject")]
        [ApiExplorerSettings(IgnoreApi = true)]
        public virtual Task<IActionResult> SysObject()
        {
            Result? response = null;
            try
            {
                DataTable dt = new DataTable();
                response = new Result(0, "MSG_SUCCESS", JsonConvert.SerializeObject(dt));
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
