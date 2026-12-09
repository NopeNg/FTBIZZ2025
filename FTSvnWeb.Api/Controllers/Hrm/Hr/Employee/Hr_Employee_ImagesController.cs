using FTSvn.Bussiness.Service.Hrm.Hr;
using FTSvnWeb.Api.Attributes;
using FTSvnWeb.Api.Controllers.Sys;
using FTSvnWeb.Api.Models.Sys;
using Main;
using Main.Dtos;
using Main.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Share.Auth;
using Share.Hrm.Hr;

namespace FTSvnWeb.Api.Controllers.Hrm.Hr.Employee
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [ApiGroup("HRM")][ApiGroup("SEC")]
    public class Hr_Employee_ImagesController : ObjectControllerBase
    {
        private readonly IHr_Employee_ImagesService _obService;
        private readonly FTSMain _ftsMain;

        public Hr_Employee_ImagesController(
            FTSMain ftsMain,
            IHr_Employee_ImagesService obService)
            : base(ftsMain)
        {
            _ftsMain = ftsMain;
            _obService = obService;
        }


        [HttpGet("GetPhotoByUser")]
        public async Task<IActionResult> GetPhotoByUser()
        {
            try
            {
                byte[] photo = await _obService.GetPhotoByUser();
                return  File(photo, photo.GetContentType());
            }
            catch (Exception ex) 
            {
                return BadRequest(new Result(ex));
            }
        }

        ///// <summary>
        ///// Lấy danh sách ảnh (Base64) theo mã nhân viên.
        ///// </summary>
        //[HttpGet("{employeeId}/GetByEmployeeImage")]
        //public async Task<IActionResult> GetByEmployeeImageIdAsync([FromRoute] string employeeId)
        //{
        //    Result? except = null;
        //    try
        //    {
        //        if (string.IsNullOrWhiteSpace(employeeId))
        //            return BadRequest(new { message = "EMPLOYEE_ID không được để trống." });

        //        PageView<Hr_Employee_ImagesViewmodel> dataModel =
        //            await _obService.GetByEmployeeImageIdAsync(employeeId.Trim());

        //        return Ok(dataModel);
        //    }
        //    catch (Exception ex)
        //    {
        //        except = new Result(ex);
        //        return BadRequest(except);
        //    }
        //}

        ///// <summary>
        ///// Lưu ảnh nhân viên (Insert hoặc Update tự động).
        ///// Truyền chuỗi Base64 vào các trường ảnh — bỏ trống trường nào để giữ nguyên ảnh cũ.
        ///// </summary>
        //[HttpPost("SaveEmployeeImage")]
        //public async Task<IActionResult> SaveEmployeeImageAsync([FromBody] Hr_Employee_ImagesViewmodel model)
        //{
        //    try
        //    {
        //        if (model == null)
        //            return BadRequest(new { message = "Dữ liệu không được để trống." });

        //        if (string.IsNullOrWhiteSpace(model.EMPLOYEE_ID))
        //            return BadRequest(new { message = "EMPLOYEE_ID không được để trống." });

        //        int affected = await _obService.SaveEmployeeImageAsync(model);

        //        return Ok(new { rowsAffected = affected });
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log toàn bộ exception chain ra để debug
        //        var fullError = new System.Text.StringBuilder();
        //        var current = ex;
        //        int depth = 0;
        //        while (current != null)
        //        {
        //            fullError.AppendLine($"[Level {depth}] {current.GetType().Name}: {current.Message}");
        //            fullError.AppendLine($"StackTrace: {current.StackTrace}");
        //            current = current.InnerException;
        //            depth++;
        //        }

        //        throw new Exception(
        //            $"[Hr_Employee_ImagesService] Lỗi lưu ảnh EMPLOYEE_ID='{model.EMPLOYEE_ID}'.\n{fullError}",
        //            ex);
        //    }
        //}


    }
}
