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
    [ApiGroup("HRM")][ApiGroup("SEC")]
    public class Hr_Employee_CertificationController : ObjectControllerBase
    {
        private readonly IHr_Employee_CertificationService _obService;
        private readonly IHr_CertificationService _certificationService;


        public Hr_Employee_CertificationController(
            FTSMain ftsMain,
            IHr_CertificationService certificationService,
            IHr_Employee_CertificationService obService) : base(ftsMain)
        {
            _obService = obService;
            _certificationService = certificationService;
        }

        /// <summary>
        /// Lấy danh sách chứng chỉ của nhân viên
        /// </summary>
        /// <param name="employee_id">Mã nhân viên</param>
        /// <returns></returns>
        [HttpGet("EmployeeCertification")]
        public async Task<IActionResult> Get_Employee_Certification([FromQuery] string employee_id)
        {
            try
            {
                var data = await _certificationService.GetEmployeeCertificationAsync(employee_id);
                if (data != null && data.Count > 0)
                {
                    return Ok(new Result(0, "Success", data));
                }
                return Ok(new Result(1, "Invalid Employee Certificate"));
            }
            catch (Exception ex)
            {
                return Ok(new Result(ex));
            }
        }

        /// <summary>
        /// Hàm xem File chứng chỉ
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost("ViewAttach/{id}")]
        public async Task<IActionResult> ViewAttach(string id)
        {
            try
            {
                var rs = await _certificationService.DownloadAttachAsync(id);
                /* Đăng ký 1 đối tượng cần giải phòng tài nguyên khi kết thúc */
                HttpContext.Response.RegisterForDispose(rs.client);
                return File(rs.FileStream, rs.ContentType);
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }

        [HttpPost("GetByUser")]
        public async Task<IActionResult> GetByUser([FromBody] GridRequest request)
        {
            Result? except = null;
            try
            {
                PageView<Hr_Employee_CertificationViewModel> data = await _obService.GetCertificationByUser<Hr_Employee_CertificationViewModel>(request);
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