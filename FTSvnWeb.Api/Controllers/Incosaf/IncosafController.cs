using FirebaseAdmin.Messaging;
using FluentFTP;
using FTSvn.Bussiness.Service.Hrm.DM;
using FTSvn.Bussiness.Service.Hrm.Hr;
using FTSvn.Bussiness.Service.Incosaf;
using FTSvn.Bussiness.Service.Sys;
using FTSvn.Data.Entities.Log;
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
using Share.Hrm.TK;
using Share.Incosaf;
using Share.Utilities;
using static Share.Constants.ApiRoutes;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FTSvnWeb.Api.Controllers.Incosaf
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [ApiGroup("ICS")]
    public class IncosafController : ObjectControllerBase
    {
        private readonly IHr_Project_JobService _incosafService;
        private readonly IFtpService _ftp;
        private readonly IDm_JobService _dmJobService;
        private readonly IDm_Address_VersionService _addressVerService;
        private readonly IHr_Employee_ContractService _contractService;


        public IncosafController(FTSMain ftsMain, 
            IHr_Project_JobService incosafService, 
            IFtpService ftp,
            IDm_JobService dmJobService,
            IDm_Address_VersionService addressVerService,
            IHr_Employee_ContractService contractService
            ) : base(ftsMain)
        {
            _incosafService = incosafService;
            _ftp = ftp;
            _dmJobService = dmJobService;
            _addressVerService = addressVerService;
            _contractService = contractService;
        }
        /// <summary>
        /// Danh mục trạng thái hoàn thành, sử lý công việc
        /// </summary>
        /// <returns></returns>
        [HttpPost("GetDm_Progress")]
        public async Task<IActionResult> GetDm_Progress()
        {
            try
            {
                var result = await _incosafService.DM_PROGRESS();
                return Ok(new Result(0, "MSG_SUCCESS", result));
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }

        /// <summary>
        /// Danh mục trạng thái gửi HĐ 
        /// </summary>
        /// <returns></returns>
        [HttpPost("GetDm_SendHD")]
        public async Task<IActionResult> GetDm_SendHD()
        {
            try
            {
                var result = await _incosafService.DM_SENDHD();
                return Ok(new Result(0, "MSG_SUCCESS", result));
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }

        /// <summary>
        /// Lấy danh sách tỉnh/TP
        /// </summary>
        /// <param name="VersionId"></param>
        /// <param name="ProvinceId"></param>
        /// <param name="FilterColumn"></param>
        /// <param name="FilterValue"></param>
        /// <param name="Active"></param>
        /// <param name="Skip"></param>
        /// <param name="Take"></param>
        /// <returns></returns>
        [HttpPost("Get_Dm_Provinces")]
        public async Task<IActionResult> Get_Dm_Provinces([FromBody] GridRequest request)
        {
            try
            {
                PageView<Dm_ProvincesModel> result = await _incosafService.GetProvincesPaging<Dm_ProvincesModel>(request);
                return Ok(new Result(0, "MSG_SUCCESS", result));
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }

        /// <summary>
        /// GET: Get_Dm_Districts ("Lấy danh sách quận/ huyện theo tỉnh/TP")
        /// </summary>
        /// <param name="VersionId"></param>
        /// <param name="ProvinceId"></param>
        /// <param name="DistrictId"></param>
        /// <param name="Skip"></param>
        /// <param name="Take"></param>
        /// <returns></returns>
        [HttpPost("Get_Dm_Districts")]
        public async Task<IActionResult> Get_Dm_Districts([FromBody] GridRequest request)
        {
            try
            {
                PageView<Dm_DistrictsModel> result = await _incosafService.GetDistrictsPaging<Dm_DistrictsModel>(request);
                return Ok(new Result(0, "MSG_SUCCESS", result));
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }

        /// <summary>
        /// Hàm lấy danh sách phường/xã
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("Get_Dm_Communes")]
        public async Task<IActionResult> Get_Dm_Communes([FromBody] GridRequest request)
        {
            try
            {
                string versionId = request.Param.GetValue<string>("VersionId", string.Empty);
                if (versionId == "02")
                {
                    PageView<Dm_Communes_NewModel> result = await _incosafService.GetCommunesNewPaging<Dm_Communes_NewModel>(request);
                    return Ok(new Result(0, "MSG_SUCCESS", result));
                }
                else
                {
                    PageView<Dm_CommunesModel> result = await _incosafService.GetCommunesPaging<Dm_CommunesModel>(request);
                    return Ok(new Result(0, "MSG_SUCCESS", result));
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }

        /// <summary>
        /// Lấy danh sách phòng ban
        /// </summary>
        /// <param name="Employee_Id"></param>
        /// <returns></returns>
        [HttpGet("Get_List_Pr_Organization_Per")]
        public async Task<IActionResult> Get_List_Pr_Organization_Per([FromQuery] string? Employee_Id = null)
        {
            try
            {
                var result = await _incosafService.GetListPrOrganizationPerAsync(Employee_Id ?? string.Empty);
                return Ok(new Result(0, "MSG_SUCCESS", result));
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }

        [HttpPost("GetEmployeeFilter")]
        public async Task<IActionResult> GetEmployeeFilter([FromBody] GridRequest request)
        {
            try
            {
                PageView<EmployeeICS> result = await _incosafService.GetEmployeeFilterAsync<EmployeeICS>(request);
                return Ok(new Result(0, "MSG_SUCCESS", result));
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }
        /// <summary>
        /// Get_Dm_Job: Lấy danh mục công việc
        /// </summary>
        /// <param name="Skip"></param>
        /// <param name="Take"></param>
        /// <returns></returns>
        [HttpPost("Get_Dm_Job")]
        public async Task<IActionResult> Get_Dm_Job([FromBody] GridRequest request)
        {
            try
            {
                PageView<Dm_JobModel> result = await _dmJobService.GetJobsPaging<Dm_JobModel>(request);
                return Ok(new Result(0, "MSG_SUCCESS", result));
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }

        [HttpGet("Get_Address_Versions")]
        public async Task<IActionResult> GetAddressVersions()
        {
            try
            {
                var result = await _addressVerService.GetAddressVersionsAsync();
                return Ok(new Result(0, "MSG_SUCCESS", result));
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }


        // GET: api/Incosaf/Get_List_Custommer
        [HttpGet("Get_List_Custommer")]
        public async Task<IActionResult> Get_List_Custommer([FromQuery] int Skip = 0,[FromQuery] int Take = 50,[FromQuery] string? Find = null,[FromQuery] string? Org_Short_Name = null)
        {
            try
            {
                var result = await _incosafService.GetListCustommerAsync(Skip, Take, Find ?? string.Empty, Org_Short_Name ?? string.Empty);
                return Ok(new Result(0, "MSG_SUCCESS", result));
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }
        // GET: api/Incosaf/Get_List_Contract
        [HttpGet("Get_List_Contract")]
        public async Task<IActionResult> Get_List_Contract([FromQuery] int Skip = 0,[FromQuery] int Take = 50,[FromQuery] string? Find = null,[FromQuery] int Customer_Id = 0)
        {
            try
            {
                var result = await _incosafService.GetListContractAsync(Skip, Take, Find ?? string.Empty, Customer_Id);
                return Ok(new Result(0, "MSG_SUCCESS", result));
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }
        // GET: api/Incosaf/Get_List_Employee_Check_Approved
        [HttpGet("Get_List_Employee_Check_Approved")]
        public async Task<IActionResult> Get_List_Employee_Check_Approved([FromQuery] string? Job_Tran_Id = null,[FromQuery] string? Employee_Id = null)
        {
            try
            {
                var result = _incosafService.GetEmployeeCheckApprovedAsync(Job_Tran_Id ?? "HRM_JOB", Employee_Id ?? string.Empty);
                return Ok(new Result(0, "MSG_SUCCESS", result));
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }
        // GET: api/Incosaf/Get_Project_Info
        // Lấy danh sách công việc/kế hoạch dự án
        [HttpGet("Get_Project_Info")]
        public async Task<IActionResult> HrProjectInfo([FromQuery] string? find = null,[FromQuery] string? employee_id = null,[FromQuery] DateTime? start_date = null,[FromQuery] DateTime? end_date = null,[FromQuery] int Skip = 0,[FromQuery] int Take = 50,[FromQuery] string? Pr_Organization_Id = null,[FromQuery] bool IsViewAll = false)
        {
            try
            {
                DateTime sDate = start_date ?? DateTime.Today.AddDays(-10);
                DateTime eDate = end_date ?? DateTime.Today.AddDays(10);
                var result = await _incosafService.GetProjectInfoAsync(find ?? string.Empty,employee_id ?? string.Empty,sDate,eDate,Skip,Take,Pr_Organization_Id ?? string.Empty,IsViewAll);
                return Ok(new Result(0, "MSG_SUCCESS", result));
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }
        // GET: api/Incosaf/Get_List_Employee
        // Lấy danh sách nhân viên đang làm việc (DLV) có phân trang
        [HttpGet("Get_List_Employee")]
        public async Task<IActionResult> Get_List_Employee([FromQuery] int Skip = 0, [FromQuery] int Take = 50)
        {
            try
            {
                var result = await _incosafService.GetEmployeesAsync(Skip, Take);
                return Ok(new Result(0, "MSG_SUCCESS", result));
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }

        [HttpPost("AddNew")]
        public async Task<IActionResult> AddNew()
        {
            Result? except = null;
            try
            {
                var dataModel = await _incosafService.NewRows<Hr_Project_JobModel>();
                return Ok(dataModel);
            }
            catch (Exception ex)
            {
                except = new Result(ex);
                return BadRequest(except);
            }
        }

        // 9. GET: api/Incosaf/Get_Job_TranSaction
        [HttpGet("Get_Job_TranSaction")]
        public async Task<IActionResult> Get_Job_TranSaction([FromQuery] string? Job_Tran_Id = null,[FromQuery] DateTime? Start_Date = null,[FromQuery] DateTime? End_Date = null,[FromQuery] int Skip = 0,[FromQuery] int Take = 50)
        {
            try
            {
                DateTime sDate = Start_Date ?? new DateTime(1900, 1, 1);
                DateTime eDate = End_Date ?? new DateTime(2099, 12, 31);
                var result = await _incosafService.GetJobTransactionAsync(Job_Tran_Id ?? string.Empty,sDate,eDate,Skip,Take);
                return Ok(new Result(0, "MSG_SUCCESS", result));
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }
        
        /// <summary>
        /// Hàm thêm mới
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] Hr_Project_JobModel data)
        {
            try
            {
                _incosafService.isValidateUpdate = true;
                int result = await _incosafService.Create<Hr_Project_JobModel>(data);
                return Ok(new Result(0, "Update Successful !", data));
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(1, ex.Message));
            }
        }

        /// <summary>
        /// Hàm sửa chữa
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [HttpPost("Update")]
        public async Task<IActionResult> Update([FromBody] Hr_Project_JobModel data)
        {
            try
            {
                _incosafService.isValidateUpdate = true;
                int result = await _incosafService.Update<Hr_Project_JobModel>(data);
                return Ok(new Result(0, "Update Successful !", result));
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(1, ex.Message));
            }
        }
        
        /// <summary>
        /// Hàm xóa công việc
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [HttpPost("Delete")]
        public async Task<IActionResult> Delete([FromBody] string[] ids)
        {
            try
            {
                _incosafService.isValidateUpdate = false;
                int result = await _incosafService.Delete(ids);
                return Ok(new Result(0, "Delete Successful !", result));
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(1, ex.Message));
            }
        }

        /// <summary>
        /// Hàm gửi kế hoạch công việc
        /// </summary>
        /// <param name="dtos"></param>
        /// <returns></returns>
        [HttpPost("SendReport")]
        public async Task<IActionResult> SendReport([FromBody] List<SendReportDto> dtos)
        {
            try
            {
                _incosafService.isValidateUpdate = false;
                var result = await _incosafService.SendReportAsync(dtos);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }

        /// <summary>
        /// Hàm Gửi Hợp đồng
        /// </summary>
        /// <param name="dtos"></param>
        /// <returns></returns>
        [HttpPost("SendContract")]
        public async Task<IActionResult> SendContractPost([FromBody] List<SendContractDto> dtos)
        {
            try
            {
                _incosafService.isValidateUpdate = false;
                var result = await _incosafService.SendContractAsync(dtos);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }

        /// <summary>
        /// Hàm Check In/Out bắt đầu và kết thúc công việc
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("CheckInOut")]
        public async Task<IActionResult> CheckInOut([FromBody] CheckInOutDto dto)
        {
            try
            {
                _incosafService.isValidateUpdate = false;
                var result = await _incosafService.CheckInOutAsync(dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }

        /// <summary>
        /// Hàm phê duyệt dự án công việc - Chưa dùng tới có thể sửa sau
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("Approval")]
        public async Task<IActionResult> Approval([FromBody] ApprovalDto dto)
        {
            try
            {
                _incosafService.isValidateUpdate = false;
                var result = await _incosafService.ApprovalAsync(dto?.ids ?? new string[] {}, dto?.note ?? string.Empty);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }

        /// <summary>
        /// Hàm Hủy dự án công việc - Chưa dùng tới có thể sửa sau
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("Cancel")]
        public async Task<IActionResult> Cancel([FromBody] CancelDto dto)
        {
            try
            {
                _incosafService.isValidateUpdate = false;
                var result = await _incosafService.CancelAsync(dto?.ids ?? new string[] { }, dto?.note ?? string.Empty);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }

        /// <summary>
        /// Hàm Tải lên file attach ftp
        /// </summary>
        /// <param name="frkey"></param>
        /// <param name="tranId"></param>
        /// <param name="files"></param>
        /// <returns></returns>
        [HttpPost("Upload")]
        public async Task<IActionResult> Upload([FromForm] string frkey, [FromForm] string tranId, [FromForm] IFormFileCollection files)
        {
            try
            {
                var rs = await _ftp.AttachAsync(frkey, tranId, files);
                var result = new Result(0, _incosafService.TranslateSys("MSG_UPLOAD_FTP_SUCCESS", "Upload Ftp thành công"),
                    rs.Attachs.Select(x => new
                    {
                        FrkeyRef = x.FR_KEY_REFERENCE,
                        TranId = x.JOB_TRAN_ID,
                        FileName = x.FILE_NAME,
                        FilePath = x.FILE_NAME_PATH,
                    }).ToList()
                );

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }
        /// <summary>
        /// Lấy ds file Attach ftp
        /// </summary>
        /// <param name="frkey"></param>
        /// <param name="tranId"></param>
        /// <returns></returns>
        [HttpPost("GetAttach")]
        public async Task<IActionResult> GetAttach([FromForm] string frkey, [FromForm] string tranId)
        {
            try
            {
                var filelist = await _ftp.GetAttachAsync(frkey, tranId, ApiRoutes.Incosaf.ViewAttach, ApiRoutes.Incosaf.DownloadAttach);
                return Ok(new Result(0, string.Empty, filelist));
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }
        /// <summary>
        /// Tải xem file Chỉ 50 người được "thò tay" vào ổ cứng cùng lúc
        /// </summary>
        private static readonly SemaphoreSlim _fileViewSemaphore = new SemaphoreSlim(50, 50); 
        /// <summary>
        /// Hàm xem file ftp
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost("ViewAttach/{id}")]
        public async Task<IActionResult> ViewAttach(string id)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(_ftp.FtpLocalFolder))
                {
                    bool entered = await _fileViewSemaphore.WaitAsync(TimeSpan.FromSeconds(15));
                    if (!entered)
                    {
                        // Server quá tải, trả về 503 Service Unavailable
                        return StatusCode(503, "Số lượng người truy cập quá tải. Vui lòng thử lại lúc khác");
                    }
                    
                    try
                    {
                        var ls = await _ftp.DownloadLocalAttachAsync(id);
                        if (ls.fileInfo == null)
                        {
                            // Gặp lỗi file không tồn tại -> Return lỗi ngay tại đây, KHÔNG BAO GIỜ CHẠY XUỐNG DƯỚI
                            return BadRequest(new Result(1, _incosafService.TranslateSys(SysErrors.FileNotFound)));
                        }
                        Response.Headers.Append("Content-Disposition", $"inline; filename={Path.GetFileName(ls.fileInfo.FullName)}");
                        /* PhysicalFile bắt buộc nằm trong Controller để Range hoạt động */
                        return PhysicalFile(ls.fileInfo.FullName, ls.fileInfo.GetContentType(), enableRangeProcessing: true);
                    }
                    catch (Exception ex)
                    {
                        // Gặp ngoại lệ -> Return lỗi ngay tại đây, CHẮC CHẮN KHÔNG RỚT XUỐNG FTP
                        return BadRequest(new Result(ex));

                        // Hoặc nếu bạn muốn trả về một file lỗi / file rỗng dạng byte:
                        // return File(new byte[0], "application/octet-stream");
                    }
                    finally
                    {
                        _fileViewSemaphore.Release();
                    }
                }
                // Nhánh 2: Tải từ Ftp
                var rs = await _ftp.DownloadAttachAsync(id);
                /* Đăng ký 1 đối tượng cần giải phòng tài nguyên khi kết thúc */
                HttpContext.Response.RegisterForDispose(rs.client);
                return File(rs.FileStream, rs.ContentType);
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }

        /// <summary>
        /// Giới hạn Tải file Chỉ 25 người được tải nặng cùng lúc
        /// </summary>
        private static readonly SemaphoreSlim _fileDownloadSemaphore = new SemaphoreSlim(25, 25);
        /// <summary>
        /// Hàm tải file ftp
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost("DownloadAttach/{id}")]
        public async Task<IActionResult> DownloadAttach(string id)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(_ftp.FtpLocalFolder))
                {
                    bool entered = await _fileDownloadSemaphore.WaitAsync(TimeSpan.FromSeconds(15));
                    if (!entered)
                    {
                        // Server quá tải, trả về 503 Service Unavailable
                        return StatusCode(503, "Số lượng người truy cập quá tải. Vui lòng thử lại lúc khác");
                    }

                    try
                    {
                        var ls = await _ftp.DownloadLocalAttachAsync(id);
                        if (ls.fileInfo == null)
                        {
                            // Gặp lỗi file không tồn tại -> Return lỗi ngay tại đây, KHÔNG BAO GIỜ CHẠY XUỐNG DƯỚI
                            return BadRequest(new Result(1, _incosafService.TranslateSys(SysErrors.FileNotFound)));
                        }
                        Response.Headers.Append("Content-Disposition", $"attachment; filename={Path.GetFileName(ls.fileInfo.FullName)}");
                        /* PhysicalFile bắt buộc nằm trong Controller để Range hoạt động */
                        return PhysicalFile(ls.fileInfo.FullName, ls.fileInfo.GetContentType(), ls.FileName, enableRangeProcessing: true);
                    }
                    catch (Exception ex)
                    {
                        // Gặp ngoại lệ -> Return lỗi ngay tại đây, CHẮC CHẮN KHÔNG RỚT XUỐNG FTP
                        return BadRequest(new Result(ex));
                    }
                    finally
                    {
                        _fileDownloadSemaphore.Release();
                    }
                }

                var rs = await _ftp.DownloadAttachAsync(id);
                /* Đăng ký 1 đối tượng cần giải phòng tài nguyên khi kết thúc */
                HttpContext.Response.RegisterForDispose(rs.client);
                return File(rs.FileStream, rs.ContentType, rs.FileName);
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }
        
        /// <summary>
        /// Hàm Xóa file trong FTP và database
        /// </summary>
        /// <param name="items"></param>
        /// <returns></returns>
        [HttpPost("DeleteAttach")]
        public async Task<IActionResult> DeleteAttach(string[] ids)
        {
            try
            {
                _incosafService.isValidateUpdate = false;
                var allResults = await _incosafService.DeleteAttachAsync(ids);
                return Ok(new Result(0, string.Empty, allResults));
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }

        //[HttpGet("TestProjectInfo")]
        //public async Task<IActionResult> TestProjectInfo(string id)
        //{
        //    try
        //    {
        //        var result = await _incosafService.TestProjectInfo(id);

        //        return Ok(new { result.a, result.b });
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex.Message);
        //    }
        //}

        [HttpGet("TestFtpListing")]
        public IActionResult TestFtpListing()
        {
            var logs = new List<string>();

            try
            {
                var result = _ftp.TestFtpConnect();
                if (!result.success)
                {
                    return StatusCode(500, new
                    {
                        result.success,
                        result.message,
                        result.error,
                        result.inner_error,
                        result.count,
                        result.items,
                        result.ftp_logs
                    });
                }
                return Ok(new
                {
                    result.success,
                    result.message,
                    result.error,
                    result.inner_error,
                    result.count,
                    result.items,
                    result.ftp_logs
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }

}

