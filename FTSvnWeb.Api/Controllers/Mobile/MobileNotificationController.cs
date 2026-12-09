using FTSvn.Bussiness.Service.Hrm;
using FTSvnWeb.Api.Attributes;
using FTSvnWeb.Api.Controllers.Sys;
using Main;
using Main.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Share.Auth;
using Share.Hrm.Hr;
using Share.Permission;
using System.Security.Claims;

namespace FTSvnWeb.Api.Controllers.Mobile
{
    [Authorize]
    [Route("api/mobile/notification")]
    [ApiController]
    [ApiGroup("HRM")]
    public class MobileNotificationController : ObjectControllerBase
    {
        private readonly IHr_NotificationService _obService;
        private readonly IPermissionCacheService _cacheService;

        public record NotificationParam(
            int Page,
            int PageSize,
            int? Month,   
            int? Year   
        );
        public MobileNotificationController(
            FTSMain ftsMain, 
            IHr_NotificationService obService, 
            IPermissionCacheService cacheService)
            : base(ftsMain)
        {
            _obService = obService;
            _cacheService = cacheService;
        }
        [HttpPost("GetAll")]
        public async Task<IActionResult> GetAll([FromBody] NotificationParam param)
        {
            Result? except = null;
            try
            {
                string? user_id = User.FindFirstValue("user_id");
                if (string.IsNullOrWhiteSpace(user_id))
                    throw new NotImplementedException("MSG_USER_INVALID");

                string? employeeId = await _cacheService.GetEmployeeId(user_id);
                if (string.IsNullOrWhiteSpace(employeeId))
                    throw new Exception("MSG_EMPLOYEE_INVALID");

                int skip = (param.Page - 1) * param.PageSize;
                if (skip < 0) skip = 0;
                int take = param.PageSize;

                var parameters = new Dictionary<string, object>()
                {
                    { "Skip",        skip },
                    { "Take",        take },
                    { "Employee_Id", employeeId }
                };
                if (param.Month.HasValue) parameters["Month"] = param.Month.Value;
                if (param.Year.HasValue)  parameters["Year"]  = param.Year.Value;

                PageView<Hr_NotificationModel> result = await _obService.GetAllPaging<Hr_NotificationModel>(parameters);
                return Ok(new Result(0, "MSG_SUCCESS", result));
            }
            catch (Exception ex)
            {
                except = new Result(ex);
                return BadRequest(except);
            }
        }
        [HttpGet("GetTop")]
        public async Task<IActionResult> GetTop()
            {
                Result? except = null;
                try
                {
                    string? user_id = User.FindFirstValue("user_id");
                    if (string.IsNullOrWhiteSpace(user_id))
                        throw new NotImplementedException("MSG_USER_INVALID");
                    string? employeeId = await _cacheService.GetEmployeeId(user_id);
                    if (string.IsNullOrWhiteSpace(employeeId))
                        throw new Exception("MSG_EMPLOYEE_INVALID");
                    var parameters = new Dictionary<string, object>()
            {
                { "Skip", 0 },
                { "Take", 5 },
                { "Employee_Id", employeeId }
            };
                    PageView<Hr_NotificationModel> result = await _obService.GetAllPaging<Hr_NotificationModel>(parameters);
                    return Ok(new Result(0, "MSG_SUCCESS", result));
                }
                catch (Exception ex)
                {
                    except = new Result(ex);
                    return BadRequest(except);
                }
            }

        [HttpPost("GetNewsByYearMonth")]
        public async Task<IActionResult> GetNewsByYearMonth([FromBody] NotificationParam param)
        {
            Result? except = null;
            try
            {
                string? user_id = User.FindFirstValue("manh.pham");
                if (string.IsNullOrWhiteSpace(user_id))
                    throw new NotImplementedException("MSG_USER_INVALID");
                string? employeeId = await _cacheService.GetEmployeeId(user_id);
                if (string.IsNullOrWhiteSpace(employeeId))
                    throw new Exception("MSG_EMPLOYEE_INVALID");
                if (!param.Month.HasValue || param.Month < 1 || param.Month > 12)
                    throw new Exception("MSG_MONTH_INVALID");
                if (!param.Year.HasValue || param.Year < 2000 || param.Year > 2100)
                    throw new Exception("MSG_YEAR_INVALID");
                int skip = (param.Page - 1) * param.PageSize;
                if (skip < 0) skip = 0;
                int take = param.PageSize;
                var parameters = new Dictionary<string, object>()
                {
                    { "Skip", skip },
                    { "Take", take },
                    { "Month", param.Month.Value },
                    { "Year", param.Year.Value },
                    { "Employee_Id", employeeId }
                };
                PageView<Hr_NotificationModel> result = await _obService.GetAllPaging<Hr_NotificationModel>(parameters);
                return Ok(new Result(0, "MSG_SUCCESS", result));
            }
            catch (Exception ex)
            {
                except = new Result(ex);
                return BadRequest(except);
            }
        }
        [HttpGet("GetTopImageLinks")]
        public async Task<IActionResult> GetTopImageLinks()
        {
            Result? except = null;
            try
            {
                string? user_id = User.FindFirstValue("user_id");
                if (string.IsNullOrWhiteSpace(user_id))
                    throw new NotImplementedException("MSG_USER_INVALID");
                string? employeeId = await _cacheService.GetEmployeeId(user_id);
                if (string.IsNullOrWhiteSpace(employeeId))
                    throw new Exception("MSG_EMPLOYEE_INVALID");
                // Gọi trực tiếp hàm đã tối ưu truy vấn SQL ở tầng Service/Repository
                List<string> result = await _obService.GetTopImageLinksAsync(employeeId);
                return Ok(new Result(0, "MSG_SUCCESS", result));
            }
            catch (Exception ex)
            {
                except = new Result(ex);
                return BadRequest(except);
            }
        }


    }
}
