using FTSvn.Bussiness.Cache;
using FTSvn.Bussiness.Service.JobTran;
using FTSvn.Bussiness.Service.Sys;
using FTSvn.Data.Entities.Hrm.TK;
using FTSvn.Data.Entities.Incosaf;
using FTSvn.Data.Entities.JobTran;
using FTSvn.Data.Entities.Log;
using FTSvn.Data.Repositories.Auth;
using FTSvn.Data.Repositories.Incosaf;
using FTSvn.Data.Repositories.JobTran;
using Main;
using Main.Dtos;
using Main.Extensions;
using Main.Interfaces;
using Main.Utilities;
using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Newtonsoft.Json;
using Share.Auth;
using Share.Constants;
using Share.Hrm.DM;
using Share.Hrm.Hr;
using Share.Hrm.TK;
using Share.Incosaf;
using Share.JobTran;
using Share.Utilities;
using System.Data;
using System.Data.Common;
using System.Security.Cryptography;

namespace FTSvn.Bussiness.Service.Incosaf
{
    public class Hr_Project_JobService : Service<Hr_Project_Job>, IHr_Project_JobService
    {
        private readonly IHr_Project_JobRepository _repo;
        private readonly IJob_TransactionRepository _tranRepo;
        private readonly ISec_User_Device_SessionRepository _susRepo;
        private readonly IPushService _push;
        private readonly IFtpService _ftp;

        /// <summary>
        /// Thao tác bắt buộc kiểm tra khi ấn nút: "Lưu" hoặc "Cập nhật" (isValidateUpdate == true).
        /// Các thao tác Checkinout, submit, sendHD, SendBC ..., tính năng khác không được chạy (isValidateUpdate == false)
        /// </summary>
        public bool isValidateUpdate { get; set; } = true;
        public Hr_Project_JobService(IHr_Project_JobRepository repository,
            IMapper mapper,
            IJob_TransactionRepository tranRepo,
            ISec_User_Device_SessionRepository susRepo,
            IPushService push,
            IFtpService ftp) : base(repository, mapper)
        {
            _repo = repository;
            _tranRepo = tranRepo;
            _susRepo = susRepo;
            _push = push;
            _ftp = ftp;
        }
        public async Task<PageView<TView>> GetProvincesPaging<TView>(GridRequest request) where TView : class, new()
        {
            string versionId = request.Param.GetValue<string>("VersionId", string.Empty);
            request.Table = (versionId == "02") ? "DM_PROVINCES_NEW" : "DM_PROVINCES";

            PageView<TView> pageEntity = await _repo.GetProvincesPagingAsync<TView>(request);
            return pageEntity;
        }
        public async Task<PageView<TView>> GetDistrictsPaging<TView>(GridRequest request) where TView : class, new()
        {
            PageView<TView> pageEntity = await _repo.GetDistrictsPagingAsync<TView>(request);
            return pageEntity;
        }
        public async Task<PageView<TView>> GetCommunesPaging<TView>(GridRequest request) where TView : class, new()
        {
            string versionId = request.Param.GetValue<string>("VersionId", string.Empty);
            request.Table = "DM_COMMUNES";
            return await _repo.GetCommunesPagingAsync<TView>(request);
        }
        public async Task<PageView<TView>> GetCommunesNewPaging<TView>(GridRequest request) where TView : class, new()
        {
            string versionId = request.Param.GetValue<string>("VersionId", string.Empty);
            request.Table = "DM_COMMUNES_NEW";
            return await _repo.GetCommunesNewPagingAsync<TView>(request);
        }
        public async Task<List<Dm_Pr_Hr_OrganizationModel>> GetListPrOrganizationPerAsync(string employeeId)
        {
            return await _repo.GetListPrOrganizationPerAsync(employeeId);
        }
        public async Task<PageView<TView>> GetEmployeeFilterAsync<TView>(GridRequest request) where TView : class, new()
        {
            string pr_org_id = request.Param.GetValue<string>("pr_org_id", string.Empty);
            string list_child_org_id = await PrOrgCache.GetListChildPrOrg(pr_org_id);
            request.Param["list_child_org_id"] = list_child_org_id;

            request.Table = "HR_EMPLOYEE_INFO";
            return await _repo.GetEmployeeFilterAsync<TView>(request);
        }
        public async Task<List<Dm_Progress>> DM_PROGRESS()
        {
            List<Dm_Progress> listData = new List<Dm_Progress>();
            listData.AddRange(new List<Dm_Progress> {
                new() { ID = Job_Progress.I, NAME = SysTranslateCache.TranslateSys("VN","DM_PROGRESS_" + Job_Progress.I, "Chưa TH")},
                new() { ID = Job_Progress.II, NAME = SysTranslateCache.TranslateSys("VN","DM_PROGRESS_" + Job_Progress.II, "Đang TH")},
                new() { ID = Job_Progress.III, NAME = SysTranslateCache.TranslateSys("VN","DM_PROGRESS_" + Job_Progress.III, "Đã xong")},
                new() { ID = Job_Progress.IV, NAME = SysTranslateCache.TranslateSys("VN","DM_PROGRESS_" + Job_Progress.IV, "Chậm TĐ")},
            });
            return listData;
        }

        public async Task<List<Dm_SendHD>> DM_SENDHD()
        {
            List<Dm_SendHD> listData = new List<Dm_SendHD>();
            listData.AddRange(new List<Dm_SendHD> {
                new() { ID = Job_Progress.SEND, NAME = SysTranslateCache.TranslateSys("VN","DM_SENDHD_" + Job_Progress.SEND, "SEND")},
                new() { ID = Job_Progress.RECEIVED, NAME = SysTranslateCache.TranslateSys("VN","DM_SENDHD_" + Job_Progress.RECEIVED, "RECEIVED")}
            });
            return listData;
        }

        public async Task<List<List_CustommerModel>> GetListCustommerAsync(int skip, int take, string find, string orgShortName)
        {
            return await _repo.GetListCustommerAsync(skip, take, find, orgShortName);
        }
        public async Task<List<Hr_Project_JobModel>> GetProjectInfoAsync(string find, string employeeId, DateTime startDate, DateTime endDate, int skip, int take, string prOrganizationId, bool isViewAll)
        {
            return await _repo.GetProjectInfoAsync(find, employeeId, startDate, endDate, skip, take, prOrganizationId, isViewAll);
        }
        public async Task<List<List_ContractModel>> GetListContractAsync(int skip, int take, string find, int customerId)
        {
            return await _repo.GetListContractAsync(skip, take, find, customerId);
        }
        public Job_item GetEmployeeCheckApprovedAsync(string jobTranId, string employeeId)
        {
            return GetManager(jobTranId, employeeId);
        }
        
        
        public async Task<List<Job_TransactionModel>> GetJobTransactionAsync(string jobTranId, DateTime startDate, DateTime endDate, int skip, int take)
        {
            return await _repo.GetJobTransactionAsync(jobTranId, startDate, endDate, skip, take);
        }
        public async Task<List<EmployeeICS>> GetEmployeesAsync(int skip = 0, int take = 0)
        {
            var parameters = new Dictionary<string, object>
            {
                { "Skip", skip },
                { "Take", take <= 0 ? 50 : take }
            };
            return await _repo.GetEmployeesAsync(parameters);
        }
        public override async Task<TView> NewRow<TView>(Dictionary<string, object>? data = null)
        {
            Hr_Project_JobModel row = new()
            {
                EMPLOYEE_ID = UserContext.employeeId,
                EMPLOYEE_NAME = UserContext.employeeName,
                EMPLOYEE_ID_HEAD = UserContext.employeeId,
                JOB_PROGRESS = "I",
                JOB_TRAN_ID = Dm_Job_Tran.HRM_JOB,
                CONTRACT_DATE = null,
                CONTRACT_VALUE = null,
                PR_ORGANIZATION_ID = UserContext.prOrgId,
                ORGANIZATION_ID = UserContext.orgId,
                JOB_TRAN_STATUS_ID = string.Empty,
                ADDRESS_VERSION_ID = _systemVar.list.GetValue<string>("DEFAULT_ADDRESS_VERSION"),
                JOB_DATE_CREATE = DateTime.Now,
                JOB_DATE_MODIFIED = DateTime.Now,
                JOB_DAY_START_PLAN = DateTime.Now,
                JOB_DAY_END_PLAN = DateTime.Now,
            };

            Job_item item = GetManager(row.JOB_TRAN_ID, row.EMPLOYEE_ID);
            if(item != null)
            {
                row.EMPLOYEE_ID_CHECK = item.Employee_Id_Check;
                row.EMPLOYEE_ID_APPROVED = item.Employee_Id_Finish;
                row.LIST_EMPLOYEE_ID_CHECK = item.List_Employee_Id_Check;
                row.LIST_EMPLOYEE_ID_APPROVED = item.List_Employee_Id_Approved;
            }

            return await Task.FromResult(row.Adapt<TView>());
        }

        public Job_item GetManager(string id, string employeeid)
        {
            Job_item item = new Job_item();
            if (employeeid == null)
                employeeid = UserContext.employeeId;
            /* người ktra của những chứng từ cũ */
            string id_check = string.Empty;
            /* người duyệt của những chứng từ cũ */
            string id_approved = string.Empty;

            /* lấy dữ liệu của phòng ban mới nhất hiện tại */
            DataTable tblorganization = _repo.GetJobOrg(employeeid);

            foreach (DataRow row in tblorganization.Rows)
            {
                if (row.RowState != DataRowState.Deleted)
                {
                    item = GetChecker(employeeid, id, (string)row["PR_ORGANIZATION_ID"]);

                    row["TIME_CHECK"] = DateTime.Now;
                    row["DATE_CHECK"] = DateTime.Today;
                    row["EMPLOYEE_ID_CHECK"] = item.Employee_Id_Check;
                    row["EMPLOYEE_ID_APPROVED"] = item.Employee_Id_Finish;
                    row["EMPLOYEE_NAME_CHECK"] = item.Employee_Name_Check;  // + "-" + this.GetEmployee_Name(item.Employee_Id_Check);
                    row["EMPLOYEE_NAME_APPROVED"] = item.Employee_Name_Finish; // + "-" + this.GetEmployee_Name(item.Employee_Id_Finish);
                    row["LIST_EMPLOYEE_ID_CHECK"] = item.List_Employee_Id_Check;
                    row["LIST_EMPLOYEE_ID_APPROVED"] = item.List_Employee_Id_Approved;
                    row["IS_CHECK_APPROVAL"] = item.Is_Check_Approval;
                }
            }

            #region lấy Danh sách người ktra
            item.DM_CHECKER = _repo.GetEmplyeeIds(id_check + "," + item.Employee_Id_Check + "," + item.List_Employee_Id_Check, "DM_CHECKER");
            #endregion
            #region lấy Danh sách người duyệt
            item.DM_APPROVER = _repo.GetEmplyeeIds(id_approved + "," + item.Employee_Id_Finish + "," + item.List_Employee_Id_Approved, "DM_APPROVER");
            #endregion
            #region Lấy danh sách người transfer
            item.DM_ASSIGN = _repo.GetEmplyeeIds((employeeid + "," +
                         id_check + "," +
                         id_approved + "," +
                         item.Employee_Id_Check + "," +
                         item.List_Employee_Id_Check + "," +
                         item.Employee_Id_Finish + "," +
                         item.List_Employee_Id_Approved + ","), "DM_ASSIGN");
            #endregion
            return item;
        }
        /* Lấy người ktra, người duyệt và thông tin liên quan */
        public Job_item GetChecker(string employee_id, string job_tran_id, string pr_org_id)
        {
            DataRow? row = null;
            DataTable? dt = null;
            string sql = string.Empty;
            Job_item item = new Job_item();

            dt = _repo.GetConfigSpecial(job_tran_id, employee_id);
            if (dt.Rows.Count != 0)
            {
                /* Đánh dấu trường hợp đặc biệt phân cho 1 người cụ thể */
                item.Is_special = true;
            }
            else
            {
                /* nếu không có TH phân riêng biệt thì load dữ liệu phân theo phòng ban nhân viên */
                dt = _repo.GetConfigOrg(job_tran_id, pr_org_id);
            }

            if (dt.Rows.Count > 0)
            {
                row = dt.Rows[0];
                item.Is_Zalo = Convert.ToBoolean(row["IS_ZALO"]);
                item.Is_Send_Email = Convert.ToBoolean(row["IS_SEND_EMAIL"]);
                item.Is_Line_Manage = Convert.ToBoolean(row["IS_LINE_MANAGER"]);
                item.Is_Check_Approval = Convert.ToBoolean(row["IS_CHECK_APPROVAL"]);
                item.Employee_Id_Check = row["EMPLOYEE_ID_CHECK"]?.ToString()?.Trim() ?? string.Empty;
                item.Employee_Name_Check = row["EMPLOYEE_NAME_CHECK"]?.ToString()?.Trim() ?? string.Empty;
                item.Employee_Id_Finish = row["EMPLOYEE_ID_FINISH"]?.ToString()?.Trim() ?? string.Empty;
                item.Employee_Name_Finish = row["EMPLOYEE_NAME_FINISH"]?.ToString()?.Trim() ?? string.Empty;
                item.List_Employee_Id_Check = row["LIST_EMPLOYEE_ID_CHECK"]?.ToString()?.Trim() ?? string.Empty;
                item.List_Employee_Id_Approved = row["LIST_EMPLOYEE_ID_APPROVED"]?.ToString()?.Trim() ?? string.Empty;
                item.Job_Tran_Status_Id_Finish = row["JOB_TRAN_STATUS_ID_FINISH"]?.ToString()?.Trim() ?? string.Empty;
            }

            if (row == null || item.Is_Line_Manage || string.IsNullOrEmpty(item.Employee_Id_Finish))
            {
                //Lấy người quản lý trực tiếp
                dt = _repo.GetConfigLine(employee_id);
                if (dt.Rows.Count > 0)
                {
                    if (string.IsNullOrEmpty(item.Employee_Id_Check))
                    {
                        item.Employee_Id_Check = dt.Rows[0]["LINE_MANAGER_ID"]?.ToString() ?? string.Empty;
                        item.Employee_Name_Check = dt.Rows[0]["LINE_MANAGER_NAME"]?.ToString() ?? string.Empty;
                    }
                    if (string.IsNullOrEmpty(item.Employee_Id_Finish))
                    {
                        item.Employee_Id_Finish = dt.Rows[0]["LINE_MANAGER_ID"]?.ToString() ?? string.Empty;
                        item.Employee_Name_Finish = dt.Rows[0]["LINE_MANAGER_NAME"].ToString() ?? string.Empty;
                    }
                }
            }
            return item;
        }

        private string MsgCongviec(Hr_Project_JobModel project, Job_TransactionModel history, Dictionary<string, string> InfoEmployees)
        {
            if (project == null && history == null)
                throw new Exception(TranslateSys("MSG_PROJECT_HISTORY_INVALID", "Tham số project & history null "));
            if (project == null)
                throw new Exception(TranslateSys("MSG_PROJECT_INVALID", "Tham số project null"));
            if (history == null)
                throw new Exception(TranslateSys("MSG_HISTORY_INVALID", "Tham số history null"));

            string Msg = string.Empty;
            string employeeName = project.EMPLOYEE_NAME;
            if (string.IsNullOrWhiteSpace(project.EMPLOYEE_NAME))
            {
                employeeName = project.EMPLOYEE_ID;
            }
            //throw new Exception(TranslateSys("MSG_EMPLOYEE_NAME_INVALID", ""));

            string Address = "không rõ địa điểm";
            List<string> ListAddress = new List<string>()
            {
                project.PROVINCE_NAME,
                project.DISTRICT_NAME,
                project.COMMUNES_NAME
            };

            ListAddress = ListAddress.Where(r => !string.IsNullOrWhiteSpace(r)).Distinct().ToList();

            if(ListAddress == null || ListAddress.Count == 0)
            {
                Address = "không rõ địa điểm";
            }
            else
            {
                Address = "tại " + string.Join(" - ", ListAddress);
            }
            string employeeNamesJoin = string.Join(",",
                (project.LIST_EMPLOYEE_ID_JOIN ?? string.Empty)
                    .Split(',')
                    .Select(id => id.Trim())
                    .Select(id => InfoEmployees != null && InfoEmployees.TryGetValue(id, out var name) ? name : null)
                    .Where(name => !string.IsNullOrEmpty(name))
            );
            employeeNamesJoin = string.IsNullOrWhiteSpace(employeeNamesJoin) ? string.Empty : (", cùng với " + employeeNamesJoin);

            Msg = string.Empty;
            if (history.JOB_TRAN_STATUS_ID == Job_Tran_Status_Const.APPROVED)
            {
                Msg = String.Format("{0}, {1}, {2}, từ ngày {3} đến ngày {4} {5}\r\n {6}", 
                    employeeName, 
                    project.JOB_NAME, 
                    Address,
                    project.JOB_DAY_START_PLAN.ToString("dd/MM/yyyy"), 
                    project.JOB_DAY_END_PLAN.ToString("dd/MM/yyyy"),
                    employeeNamesJoin,
                    "Trạng thái duyệt: Đã duyệt!");
            }
            else if (history.JOB_TRAN_STATUS_ID == Job_Tran_Status_Const.CANCEL)
            {
                Msg = String.Format("{0}, {1}, {2}, từ ngày {3} đến ngày {4} {5}\r\n {6}", 
                    employeeName, 
                    project.JOB_NAME, 
                    Address,
                    project.JOB_DAY_START_PLAN.ToString("dd/MM/yyyy"), 
                    project.JOB_DAY_END_PLAN.ToString("dd/MM/yyyy"),
                    employeeNamesJoin,
                    "Trạng thái duyệt: Hủy duyệt!");
            }
            else
            {
                if (string.IsNullOrEmpty(history.EMPLOYEE_ID_TRANSF))
                {
                    if(project.JOB_DAY_START_PLAN.Date == project.JOB_DAY_END_PLAN.Date)
                    {
                        Msg = String.Format("{0},\r\n {1}, {2} từ ngày {3} {4}", 
                            employeeName, 
                            project.JOB_NAME, 
                            Address,
                            project.JOB_DAY_START_PLAN.ToString("dd/MM/yyyy"),
                            employeeNamesJoin);
                    }
                    else
                    {
                        Msg = String.Format("{0},\r\n {1}, {2} từ ngày {3} đến ngày {4} {5}", 
                            employeeName, 
                            project.JOB_NAME, 
                            Address,
                            project.JOB_DAY_START_PLAN.ToString("dd/MM/yyyy"), 
                            project.JOB_DAY_END_PLAN.ToString("dd/MM/yyyy"),
                            employeeNamesJoin);
                    }
                }
                else
                {
                    if(project.JOB_DAY_START_PLAN.Date == project.JOB_DAY_END_PLAN.Date)
                    {
                        Msg = String.Format("{0},\r\n {1}, {2}, {3} từ ngày {4} {5}\r\n {6}",
                            employeeName, 
                            project.JOB_NAME, 
                            Address, 
                            project.CUS_NAME,
                            project.JOB_DAY_START_PLAN.ToString("dd/MM/yyyy"),
                            employeeNamesJoin,
                            history.JOB_COMMENT);
                    }
                    else
                    {
                        Msg = String.Format("{0},\r\n {1}, {2}, {3} từ ngày {4} đến ngày {5} {6}\r\n {7}", 
                            employeeName, 
                            project.JOB_NAME, 
                            Address, 
                            project.CUS_NAME,
                            project.JOB_DAY_START_PLAN.ToString("dd/MM/yyyy"), 
                            project.JOB_DAY_END_PLAN.ToString("dd/MM/yyyy"),
                            employeeNamesJoin,
                            history.JOB_COMMENT);
                    }
                    
                }
            }
            return Msg;
        }

        public async Task SendPushICS(List<Hr_Project_JobModel> projects, List<Job_TransactionModel> historys)
        {
            try
            {
                /* Lấy mã nhân viên phòng ban */
                string prOrgIds = string.Join(",", projects.Select(x => x.PR_ORGANIZATION_ID?.Trim()).Where(x => !string.IsNullOrEmpty(x)).Distinct());
                var dictPr = await _repo.GetEmplyeeIds(prOrgIds);
                string[] OrgerId = dictPr.Values.SelectMany(x => x).Distinct().ToArray();

                var CheckerIds = projects.SelectMany(x => (x.LIST_EMPLOYEE_ID_CHECK ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries))
                    .Select(x => x.Trim())
                    .Where(x => !string.IsNullOrEmpty(x)).Distinct();
                var employeeIds = historys
                    .SelectMany(x => new[]
                    {
                        x.EMPLOYEE_ID,
                        x.EMPLOYEE_ID_ASSIGN,
                        x.EMPLOYEE_ID_TRANSF,
                        x.EMPLOYEE_ID_APPROVED,
                        x.EMPLOYEE_ID_ASSIGN_LIST
                    })
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .SelectMany(x => x!.Split(',', StringSplitOptions.RemoveEmptyEntries))
                    .Select(x => x.Trim())
                    .Where(x => !string.IsNullOrEmpty(x)).Distinct();

                /* Gộp cả 3 chuỗi lại */
                string[] eArray = new[] { UserContext.employeeId }.Concat(OrgerId).Concat(CheckerIds).Concat(employeeIds)
                    .Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToArray();

                Dictionary<string, string> InfoEmployees = await _repo.GetEmplyeeNames(eArray);
                Dictionary<string, string[]> InfoFids = await _susRepo.GetFids(eArray);

                foreach (var row in projects)
                {
                    if (row.JOB_TRAN_ID == Dm_Job_Tran.HRM_JOB)
                    {
                        try
                        {
                            string[] rowArray = new string[] { UserContext.employeeId };

                            var item = historys.Where(x => x.FR_KEY_REFERENCE == row.JOB_ID && x.JOB_TRAN_ID == row.JOB_TRAN_ID && x.JOB_TRAN_STATUS_ID == row.JOB_TRAN_STATUS_ID)
                                .OrderByDescending(x => x.JOB_TRAN_DATE)
                                .FirstOrDefault();
                            if(item != null)
                            {
                                if (item.JOB_TRAN_STATUS_ID == Job_Tran_Status_Const.CHECK || item.JOB_TRAN_STATUS_ID == string.Empty)
                                {
                                    string[] emInPrOrg = dictPr.TryGetValue(row.PR_ORGANIZATION_ID, out var values) ? values : Array.Empty<string>();
                                    string[] emInCheck = row.LIST_EMPLOYEE_ID_CHECK?.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToArray() ?? Array.Empty<string>();
                                    string[] emInHistory = new string[]
                                    {
                                        item.EMPLOYEE_ID ?? string.Empty,
                                        item.EMPLOYEE_ID_ASSIGN ?? string.Empty,
                                        item.EMPLOYEE_ID_TRANSF ?? string.Empty,
                                        item.EMPLOYEE_ID_APPROVED ?? string.Empty
                                    }
                                    .Concat(item.EMPLOYEE_ID_ASSIGN_LIST?.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()) ?? Enumerable.Empty<string>())
                                    .Where(x => !string.IsNullOrWhiteSpace(x))
                                    .Distinct(StringComparer.OrdinalIgnoreCase)
                                    .ToArray();

                                    rowArray = rowArray.Concat(emInPrOrg).Concat(emInCheck).Concat(emInHistory).Where(x => !string.IsNullOrWhiteSpace(x))
                                        .Distinct(StringComparer.OrdinalIgnoreCase)
                                        .ToArray();
                                }

                                /* Tìm Mã thiết bị gửi thông báo */
                                List<string> Fids = rowArray
                                    .SelectMany(key =>
                                        InfoFids.TryGetValue(key, out var fids)
                                            ? fids
                                            : Array.Empty<string>())
                                    .Where(x => !string.IsNullOrWhiteSpace(x))
                                    .Distinct(StringComparer.OrdinalIgnoreCase)
                                    .ToList();

                                string Msg = MsgCongviec(row, item, InfoEmployees);
                                PushResultFid result = await _push.SendMulticastFid(
                                    new PushNotify() { 
                                        Title = "THÔNG BÁO",
                                        DeepLink = "ftsvn://jobIncosaf",
                                        Body = Msg,
                                        Fids = Fids
                                    }
                                );
                                if(result.FailureCount > 0 && result.FailedFids != null && result.FailedFids.Count > 0)
                                {
                                  await this.ErrorLogging(new Error_Log { ERROR_ID = "Fid", ERROR_TRAN = row.JOB_TRAN_ID, ERROR_MESSAGE = JsonConvert.SerializeObject(result.FailedFids) });
                                }
                            }
                        }
                        catch (Exception er)
                        {
                            await this.ErrorLogging(new Error_Log { ERROR_ID = "Fid", ERROR_TRAN = row.JOB_TRAN_ID, ERROR_MESSAGE = er.Message });
                        }
                    }
                    
                }
            }
            catch (Exception ex)
            {
                await this.ErrorLogging(new Error_Log { ERROR_ID = "Fid", ERROR_TRAN = "SendPushICS", ERROR_MESSAGE = ex.Message });
            }
        }
        
        private void setValueDate(Hr_Project_JobModel m)
        {
            if (m.JOB_DAY_START_PLAN is { } dtsp)
            {
                m.JOB_DAY_START_PLAN = new DateTime(dtsp.Year, dtsp.Month, dtsp.Day, dtsp.Hour, dtsp.Minute, 0);
            }
            if (m.JOB_DAY_END_PLAN is { } dtep)
            {
                m.JOB_DAY_END_PLAN = new DateTime(dtep.Year, dtep.Month, dtep.Day, dtep.Hour, dtep.Minute, 0);
            }
            if (m.TIME_CHECK_IN is { } tin)
            {
                m.TIME_CHECK_IN = new DateTime(tin.Year, tin.Month, tin.Day, tin.Hour, tin.Minute, 0);
            }
            if (m.TIME_CHECK_OUT is { } tout)
            {
                m.TIME_CHECK_OUT = new DateTime(tout.Year, tout.Month, tout.Day, tout.Hour, tout.Minute, 0);
            }
            if (m.JOB_DAY_START is { } ts)
            {
                m.JOB_DAY_START = new DateTime(ts.Year, ts.Month, ts.Day, ts.Hour, ts.Minute, 0);
            }
            if (m.JOB_DAY_END is { } te)
            {
                m.JOB_DAY_END = new DateTime(te.Year, te.Month, te.Day, te.Hour, te.Minute, 0);
            }
        }

        protected override async Task Rules<TModel>(IRuleContext context)
        {

            if (context is RuleContext<TModel, Hr_Project_Job> ctx)
            {
                var request = ctx.Request;  // List<HrTimeCheckinoutMapModel>
                var entities = ctx.Entities; // List<TEntity>
                var state = ctx.State;       // RowState

                if (state is RowState.Added or RowState.Modified)
                {
                    // 1. ĐIỀU KIỆN CHẶN LƯU
                    foreach (var item in request)
                    {
                        if (item is Hr_Project_JobModel m)
                        {
                            if (string.IsNullOrWhiteSpace(m.JOB_NAME))
                                throw new ArgumentException(this.TranslateSys("MSG_JOB_NAME_INVALID", "Bạn chưa nhập tên công việc!"));

                            if (string.IsNullOrWhiteSpace(m.PROVINCE_ID))
                                throw new ArgumentException(this.TranslateSys("MSG_PROVINCE_ID_INVALID", "Bạn chưa chọn Tỉnh/TP!"));

                            if (m.JOB_DAY_START_PLAN.Year == 1 || m.JOB_DAY_START_PLAN == DateTime.MinValue)
                                throw new ArgumentException(this.TranslateSys("MSG_JOB_DAY_START_PLAN_INVALID", "Bạn chưa chọn ngày bắt đầu kế hoạch!"));

                            if (m.JOB_DAY_END_PLAN.Year == 1 || m.JOB_DAY_END_PLAN == DateTime.MinValue)
                                throw new ArgumentException(this.TranslateSys("MSG_JOB_DAY_END_PLAN_INVALID", "Bạn chưa nhập hoặc nhập sai định dạng ngày kết thúc dự kiến"));

                            if (m.JOB_DAY_START_PLAN > m.JOB_DAY_END_PLAN)
                                throw new ArgumentException(this.TranslateSys("MSG_JOB_START_GREATER_THAN_END", "Ngày kết thúc dự kiến không được trước ngày bắt đầu dự kiến"));

                            if (isValidateUpdate)
                            {
                                /* Vì chưa có chức năng duyệt lên tạm thời bỏ qua qui trình duyệt */
                                if (string.IsNullOrWhiteSpace(m.EMPLOYEE_ID_CHECK))
                                    throw new ArgumentException(this.TranslateSys("MSG_EMPLOYEE_ID_CHECK_INVALID", "Bạn chưa chọn người kiểm tra!"));

                                if (string.IsNullOrWhiteSpace(m.EMPLOYEE_ID_APPROVED))
                                    throw new ArgumentException(this.TranslateSys("MSG_EMPLOYEE_ID_APPROVED_INVALID", "Bạn chưa chọn người Duyệt!"));

                                if (m.JOB_TRAN_STATUS_ID is Job_Tran_Status_Const.APPROVED or Job_Tran_Status_Const.CHECK)
                                    throw new ArgumentException(this.TranslateSys("MSG_JT_STATUS_NO_EDIT", "Trạng thái này không được sửa!"));

                                if ((m.JOB_DAY_START_PLAN.Date - DateTime.Today).Days < -1)
                                {
                                    if (string.IsNullOrWhiteSpace(m.JOB_TRAN_STATUS_ID) || m.JOB_TRAN_STATUS_ID == Job_Tran_Status_Const.CHECK)
                                        throw new ArgumentException(
                                            this.TranslateSys("MSG_VALIDATE_TODAY_BEFORE_1H", "Ngày bắt đầu dự kiến không được trước ngày hiện hành quá 1 ngày!")
                                        );
                                }
                            }


                        }
                    }
                }
                else if (state is RowState.Deleted)
                {
                    // 2. CHẶN KHI XÓA
                    if (request == null || request.Count == 0)
                    {
                        throw new ArgumentException(this.TranslateSys("MSG_MUST_SELECT_ROW", "Yêu cầu chọn dòng để thao tác"));
                    }

                    foreach (var item in request)
                    {
                        if (item is Hr_Project_JobModel m)
                        {
                            if (!string.Equals(m.EMPLOYEE_ID, UserContext.employeeId, StringComparison.OrdinalIgnoreCase))
                            {
                                throw new Exception(this.TranslateSys("MSG_NO_PERMISSION_DELETE", "Bạn không có quyền xóa!"));
                            }
                            if (m.JOB_TRAN_STATUS_ID is Job_Tran_Status_Const.APPROVED or Job_Tran_Status_Const.CANCEL or Job_Tran_Status_Const.CHECK)
                            {
                                throw new Exception(this.TranslateSys("MSG_HRM_JOB_CANNOT_DELETE", "Trạng thái đã duyệt(APPROVED) hoặc hủy(CANCEL), trạng thái đã gửi báo cáo (CHECK) không được phép xóa"));

                                //throw new Exception(this.TranslateSys("MSG_CANNOT_DELETE_STATUS_" + m.JOB_TRAN_STATUS_ID, "Trạng thái "+ m.JOB_TRAN_STATUS_ID + " không được phép xóa"));
                            }

                        }
                    }
                }

                // 3. Điều kiện bổ sung trong CREATE và UPDATE
                if (state is RowState.Added)
                {
                    string prefix = _systemVar.list.GetValue<string>("PREFIX_PROJECT_JOB_KEY");
                    // 3.1 Tạo mã JOB_ID tự động
                    foreach (var item in request)
                    {
                        if (item is Hr_Project_JobModel m)
                        {
                            m.JOB_DATE_CREATE = DateTime.Now;
                            m.JOB_DATE_MODIFIED = DateTime.Now;
                            this.setValueDate(m);

                            if (string.IsNullOrWhiteSpace(m.JOB_ID) || m.JOB_ID is "yyyyyy")
                            {
                                var nextKey = Convert.ToInt32(_repo.GetPr_key()).ToString("000000");
                                m.JOB_ID = $"{prefix}{nextKey}";
                            }
                        }
                    }
                }
                else if (state is RowState.Modified)
                {
                    // 3.2 Xử lý cập nhật tiến độ công việc khi sửa
                    foreach (var item in request)
                    {
                        if (item is Hr_Project_JobModel m)
                        {
                            m.JOB_DATE_MODIFIED = DateTime.Now;
                            this.setValueDate(m);

                            var isCheckoutDone = !string.IsNullOrWhiteSpace(m.ADRRESS_MAP_CHECKOUT);
                            var isCheckinDone = !string.IsNullOrWhiteSpace(m.ADRRESS_MAP_CHECKIN);
                            /* 1. (Đã checkout) HOẶC (Đã checkin và ấn nút hoàn thành công việc) -> Chuyển trạng thái: Đã xong (III) */
                            if (isCheckoutDone || (isCheckinDone && m.JOB_IS_SUCCESS == true))
                            {
                                m.JOB_PROGRESS = Job_Progress.III;
                            }
                            /* 2. Ngày kết thúc vượt quá ngày dự kiến VÀ chưa CheckOut -> Chậm tiến độ (IV) */
                            if (m.JOB_DAY_END is { } dayEnd && m.JOB_DAY_END_PLAN is { } dayEndPlan)
                            {
                                if (dayEnd > dayEndPlan && !isCheckoutDone)
                                {
                                    m.JOB_PROGRESS = Job_Progress.IV;
                                }
                            }
                        }
                    }
                }
            }
            
        }

        public override async Task<int> Create<TCreate>(List<TCreate> request)
        {
            bool _hasError = false;
            Exception? except = null;

            using DbTransaction tran = await _repository.BeginTransactionAsync();
            try
            {
                List<Job_TransactionModel> historys = new();
                await Rules<TCreate>(new RuleContext<TCreate, Hr_Project_Job>
                {
                    Request = request,
                    State = RowState.Added
                });

                foreach (var req in request)
                {
                    if (req is Hr_Project_JobModel m)
                    {
                        var rowtran = new Job_TransactionModel()
                        {
                            PR_KEY = Guid.CreateVersion7(),
                            FR_KEY = Guid.Empty,
                            FR_KEY_REFERENCE = m.JOB_ID,
                            EMPLOYEE_ID = m.EMPLOYEE_ID,
                            JOB_TRAN_ID = m.JOB_TRAN_ID,
                            CONFIRM_STATUS_ID = Job_Tran_Status_Const.CHECK,
                            JOB_TRAN_STATUS_ID = m.JOB_TRAN_STATUS_ID,
                            JOB_COMMENT = m.JOB_CONTENT,
                            EMPLOYEE_ID_TRANSF = UserContext.employeeId,
                            EMPLOYEE_ID_ASSIGN = m.EMPLOYEE_ID_CHECK,
                            EMPLOYEE_ID_APPROVED = m.EMPLOYEE_ID_APPROVED,
                            EMPLOYEE_ID_ASSIGN_LIST = String.Format("{0},{1},{2},{3}", 
                                m.EMPLOYEE_ID ?? string.Empty, 
                                m.LIST_EMPLOYEE_ID_JOIN ?? string.Empty, 
                                m.EMPLOYEE_ID_CHECK ?? string.Empty, 
                                m.EMPLOYEE_ID_APPROVED ?? string.Empty),
                        };
                        historys.Add(rowtran);
                    }
                }

                var entities = _mapper.Map<List<Hr_Project_Job>>(request);
                if (entities == null || entities.Count == 0)
                    throw new Exception("MSG_ENTITY_NULL");

                var entitiesTrans = _mapper.Map<List<Job_Transaction>>(historys);
                if (entitiesTrans == null || entitiesTrans.Count == 0)
                    throw new Exception("MSG_ENTITY_NULL");

                int result = await _repository.Insert(entities, tran);
                int resultTran = await _tranRepo.Insert(entitiesTrans, tran);
                /* Commit & Gửi thông báo */
                await _repository.CommitTransactionAsync(tran);
                {
                    var projects = request.Adapt<List<Hr_Project_JobModel>>();
                    await SendPushICS(projects, historys);
                }

                return result;
            }
            catch (Exception ex)
            {
                _hasError = true;
                except = ex;
                await _repository.RollbackTransactionAsync(tran);
                throw;
            }
            finally
            {
                await this.ActionLogging((_hasError ? ActionType.ADD_ERR : ActionType.ADD), request, except);
            }
        }

        public override async Task<int> Delete(params string[] ids)
        {
            Exception? except = null;
            bool _hasError = false;

            var cleanIds = ids?.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToArray();
            if (cleanIds == null || cleanIds.Length == 0)
            {
                throw new Exception("MSG_ID_NULL");
            }
            string listprkey = string.Join(",", cleanIds);
            var historys = await _tranRepo.GetDataByFrKeyRef(listprkey, Dm_Job_Tran.HRM_JOB);
            string[] idhistory = historys?.Where(x => x.PR_KEY != Guid.Empty)
                .Select(x => x.PR_KEY!.ToString()!)
                .ToArray() ?? Array.Empty<string>();

            using DbTransaction tran = await _repository.BeginTransactionAsync();
            try
            {
                var rsAt = new List<FileDeleteResult>();
                int result = await _repository.Delete(cleanIds, tran);
                if (idhistory.Length > 0)
                {
                    int rshis = await _tranRepo.Delete(idhistory, tran);
                }
                if (result > 0)
                {
                    rsAt = await _ftp.DeleteAttachByFrKey(listprkey, Dm_Job_Tran.HRM_JOB, tran);
                }
                await _repository.CommitTransactionAsync(tran);

                var itemsWithFile = rsAt.Where(x => x.IsDeleted && !string.IsNullOrWhiteSpace(x.FilePath))
                    .Select(x => new FileDeleteRequest { Id = x.Id, FilePath = x.FilePath })
                    .ToList();

                if (itemsWithFile.Any())
                {
                    // Bỏ await đi, thêm _ = là Xóa ngầm
                    _ = _ftp.DeleteAsync(itemsWithFile);
                }

                return result;
            }
            catch (Exception ex)
            {
                _hasError = true;
                except = ex;
                await _repository.RollbackTransactionAsync(tran);
                throw;
            }
            finally
            {
                await this.ActionLogging((_hasError ? ActionType.DELETE_ERR : ActionType.DELETE), cleanIds!, except);
            }
        }

        public async Task<Result> SendReportAsync(List<SendReportDto> dtos)
        {
            Exception? except = null;
            bool _hasError = false;
            try
            {
                string[]? ids = dtos?.Select(x => x?.JOB_ID ?? string.Empty)
                    .Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToArray();

                if (dtos == null || dtos.Count == 0 || ids == null || ids.Length == 0)
                {
                    throw new Exception(this.TranslateSys("MSG_NO_DATA_FOUND", "Không tìm thấy dòng dữ liệu nào"));
                }
                var listData = await _repository.GetByIdlist<Hr_Project_JobModel>(ids);
                if (listData == null || listData.Count == 0)
                {
                    throw new Exception(this.TranslateSys("MSG_NO_DATA_FOUND", "Không tìm thấy dòng dữ liệu nào"));
                }
                var historys = new List<Job_TransactionModel>() { };

                using DbTransaction tran = await _repository.BeginTransactionAsync();
                try
                {
                    bool hasStatus = listData.Any(x => !string.IsNullOrWhiteSpace(x.JOB_TRAN_STATUS_ID));
                    if (hasStatus)
                    {
                        throw new Exception(this.TranslateSys("MSG_PLAN_JOB_HAS_SUBMIT", "Tìm thấy Kế hoạch đã được gửi trước đó."));
                    }
                    await Rules<Hr_Project_JobModel>(new RuleContext<Hr_Project_JobModel, Hr_Project_Job>
                    {
                        Request = listData,
                        State = RowState.Modified
                    });
                    foreach (var data in listData)
                    {
                        if (string.IsNullOrWhiteSpace(data.JOB_TRAN_STATUS_ID))
                        {
                            data.JOB_TRAN_STATUS_ID = Job_Tran_Status_Const.CHECK;

                            var his = new Job_TransactionModel()
                            {
                                PR_KEY = Guid.CreateVersion7(),
                                FR_KEY = Guid.Empty,
                                FR_KEY_REFERENCE = data.JOB_ID,
                                EMPLOYEE_ID = data.EMPLOYEE_ID ?? string.Empty,
                                JOB_TRAN_ID = data.JOB_TRAN_ID,
                                CONFIRM_STATUS_ID = Job_Tran_Status_Const.CHECK,
                                JOB_TRAN_STATUS_ID = Job_Tran_Status_Const.CHECK,
                                EMPLOYEE_ID_TRANSF = UserContext.employeeId,
                                EMPLOYEE_ID_ASSIGN = data.EMPLOYEE_ID_CHECK ?? string.Empty,
                                EMPLOYEE_ID_APPROVED = data.EMPLOYEE_ID_APPROVED ?? string.Empty,
                                EMPLOYEE_ID_ASSIGN_LIST = String.Format("{0},{1},{2},{3}", data.EMPLOYEE_ID ?? string.Empty, data.LIST_EMPLOYEE_ID_JOIN ?? string.Empty, data.EMPLOYEE_ID_CHECK ?? string.Empty, data.EMPLOYEE_ID_APPROVED ?? string.Empty),
                                JOB_COMMENT = string.IsNullOrWhiteSpace(data.JOB_CONTENT) ? "Nộp kế hoạch" : data.JOB_CONTENT,
                                TYPE_PLAN = "HRM_JOB_1"
                            };
                            historys.Add(his);
                        }
                    }

                    var entitiesJob = _mapper.Map<List<Hr_Project_Job>>(listData);
                    if (entitiesJob == null || entitiesJob.Count == 0)
                        throw new Exception(this.TranslateSys("MSG_ENTITY_NULL", "entity null"));

                    var entitiesHis = _mapper.Map<List<Job_Transaction>>(historys);
                    if (entitiesHis == null || entitiesHis.Count == 0)
                        throw new Exception(this.TranslateSys("MSG_ENTITY_NULL", "entity null"));

                    int result = await _repository.Update(entitiesJob, tran);
                    int resultHis = await _tranRepo.Insert(entitiesHis, tran);

                    await _repository.CommitTransactionAsync(tran);

                    return new Result(0,
                        this.TranslateSys("MSG_SEND_REPORT_SUCCESS", "Nộp kế hoạch thành công"),
                        listData.Select(x => new Dictionary<string, object>
                        {
                            ["JOB_ID"] = x.JOB_ID,
                            ["JOB_TRAN_STATUS_ID"] = x.JOB_TRAN_STATUS_ID
                        }).ToList()
                    );
                }
                catch (Exception ex)
                {
                    _hasError = true;
                    except = ex;
                    await _repository.RollbackTransactionAsync(tran);
                    throw;
                }
                finally
                {
                    await this.ActionLogging((_hasError ? ActionType.EDIT_ERR : ActionType.EDIT), dtos, except);
                }
            }
            catch (Exception) 
            {
                throw;
            }
        }

        public async Task<Result> SendContractAsync(List<SendContractDto> dtos)
        {
            Exception? except = null;
            bool _hasError = false;

            string[]? ids = dtos?.Select(x => x?.JOB_ID ?? string.Empty)
                .Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToArray();

            if (dtos == null || dtos.Count == 0 || ids == null || ids.Length == 0)
            {
                throw new Exception(this.TranslateSys("MSG_NO_DATA_FOUND", "Không tìm thấy dòng dữ liệu nào"));
            }

            var listData = await _repository.GetByIdlist<Hr_Project_JobModel>(ids);
            if (listData == null || listData.Count == 0)
            {
                throw new Exception(this.TranslateSys("MSG_NO_DATA_FOUND", "Không tìm thấy dòng dữ liệu nào"));
            }

            using DbTransaction tran = await _repository.BeginTransactionAsync();
            try
            {
                bool hasCusEmpty = listData.Any(x => string.IsNullOrWhiteSpace(x.CUS_ID));
                if (hasCusEmpty)
                {
                    throw new Exception(this.TranslateSys("MSG_CUS_ID_INVALID", "Tìm thấy dòng chưa nhập khách hàng"));
                }

                foreach (var data in listData)
                {
                    data.STATUS_CONTRACT = Job_Progress.SEND;
                }
                await Rules<Hr_Project_JobModel>(new RuleContext<Hr_Project_JobModel, Hr_Project_Job>
                {
                    Request = listData,
                    State = RowState.Modified
                });

                var entities = _mapper.Map<List<Hr_Project_Job>>(listData);
                if (entities == null || entities.Count == 0)
                    throw new Exception(this.TranslateSys("MSG_ENTITY_NULL", "entity null"));

                int result = await _repository.Update(entities, tran);

                await _repository.CommitTransactionAsync(tran);

                return new Result(0,
                    this.TranslateSys("MSG_SEND_CONTRACT_SUCCESS", "Nộp Hơp đồng thành công"),
                    listData.Select(x => new Dictionary<string, object>
                    {
                        ["JOB_ID"] = x.JOB_ID,
                        ["STATUS_CONTRACT"] = x.STATUS_CONTRACT
                    }).ToList()
                );
            }
            catch (Exception ex)
            {
                _hasError = true;
                except = ex;
                await _repository.RollbackTransactionAsync(tran);
                throw;
            }
            finally
            {
                await this.ActionLogging((_hasError ? ActionType.EDIT_ERR : ActionType.EDIT), dtos, except);
            }
        }
        public async Task<Result> CheckInOutAsync(CheckInOutDto dto)
        {
            Exception? except = null;
            bool _hasError = false;

            if (dto == null || string.IsNullOrWhiteSpace(dto.JOB_ID))
            {
                throw new Exception(this.TranslateSys("MSG_NO_DATA_FOUND", "Không tìm thấy dòng dữ liệu nào"));
            }
            if (dto.TYPE != "in" && dto.TYPE != "out")
            {
                throw new Exception(this.TranslateSys("MSG_TYPE_CHECK_INVALID", "Sai loại checkinout"));
            }
            var listData = await _repository.GetByIdlist<Hr_Project_JobModel>(dto.JOB_ID);
            if (listData == null || listData.Count == 0)
            {
                throw new Exception(this.TranslateSys("MSG_NO_DATA_FOUND", "Không tìm thấy dòng dữ liệu nào"));
            }

            try
            {
                var data = listData[0];
                if (data.JOB_TRAN_STATUS_ID == Job_Tran_Status_Const.APPROVED)
                {
                    throw new Exception(this.TranslateSys("MSG_JOB_TRAN_STATUS_APPROVED", "Trạng Thái Đã duyệt không được thao tác"));
                }
                dynamic? dataResponse = null;
                if (dto.TYPE == "in")
                {
                    data.TIME_CHECK_IN = DateTime.Now;
                    data.JOB_DAY_START = data.TIME_CHECK_IN;
                    data.ADRRESS_MAP_CHECKIN = dto.ADRRESS_MAP;
                    data.IMG_CHECKIN = dto.IMG_CHECK;
                    if (string.IsNullOrWhiteSpace(data.ADRRESS_MAP_CHECKOUT))
                    {
                        /* Nếu chưa check out, check in thì chuyển trạng thái Đang TH */
                        data.JOB_PROGRESS = Job_Progress.II;
                    }
                    dataResponse = new { data.JOB_ID, dto.TYPE, data.TIME_CHECK_IN, data.ADRRESS_MAP_CHECKIN, data.JOB_PROGRESS };
                }
                else if (dto.TYPE == "out")
                {
                    data.TIME_CHECK_OUT = DateTime.Now;
                    data.JOB_DAY_END = data.TIME_CHECK_OUT;
                    data.ADRRESS_MAP_CHECKOUT = dto.ADRRESS_MAP;
                    data.IMG_CHECKOUT = dto.IMG_CHECK;
                    /* check out thì chuyển trạng thái Đã xong */
                    data.JOB_PROGRESS = Job_Progress.III;
                    dataResponse = new { data.JOB_ID, dto.TYPE, data.TIME_CHECK_OUT, data.ADRRESS_MAP_CHECKOUT, data.JOB_PROGRESS };
                }
                await Rules<Hr_Project_JobModel>(new RuleContext<Hr_Project_JobModel, Hr_Project_Job>
                {
                    Request = listData,
                    State = RowState.Modified
                });

                var entity = _mapper.Map<Hr_Project_Job>(data);
                if (entity == null)
                    throw new Exception(this.TranslateSys("MSG_ENTITY_NULL", "entity null"));

                int result = await _repository.Update(entity);

                return new Result(0, this.TranslateSys($"MSG_CHECK_{dto.TYPE.ToUpper()}_SUCCESS", $"Check {dto.TYPE} thành công"), dataResponse);
            }
            catch (Exception ex)
            {
                _hasError = true;
                except = ex;
                throw;
            }
            finally
            {
                await this.ActionLogging((_hasError ? ActionType.EDIT_ERR : ActionType.EDIT), dto, except);
            }
        }
        public async Task<Result> ApprovalAsync(string[] ids, string note)
        {
            Exception? except = null;
            bool _hasError = false;

            ids = ids?.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToArray() ?? new string[] {};
            if (ids == null || ids.Length == 0)
            {
                throw new Exception(this.TranslateSys("MSG_NO_DATA_FOUND", "Không tìm thấy dòng dữ liệu nào"));
            }
            var listData = await _repository.GetByIdlist<Hr_Project_JobModel>(ids);
            if (listData == null || listData.Count == 0)
            {
                throw new Exception(this.TranslateSys("MSG_NO_DATA_FOUND", "Không tìm thấy dòng dữ liệu nào"));
            }

            string listprkey = string.Join(",", ids);
            var historys = await _tranRepo.GetDataByFrKeyRef(listprkey, Dm_Job_Tran.HRM_JOB);


            using DbTransaction tran = await _repository.BeginTransactionAsync();
            try
            {
                bool hasStatus = listData.Any(x => !string.IsNullOrWhiteSpace(x.JOB_TRAN_STATUS_ID));
                if (hasStatus)
                {
                    throw new Exception(this.TranslateSys("MSG_PLAN_JOB_HAS_SUBMIT", "Tìm thấy Kế hoạch đã được gửi trước đó."));
                }

                await Rules<Hr_Project_JobModel>(new RuleContext<Hr_Project_JobModel, Hr_Project_Job>
                {
                    Request = listData,
                    State = RowState.Modified
                });

                foreach (var data in listData)
                {
                    if (data.JOB_TRAN_STATUS_ID == Job_Tran_Status_Const.APPROVED)
                        throw new Exception(this.TranslateSys("MSG_TRANSACTION_HAS_BEEN_APPROVED", @$"Tồn tại đơn trước ""Đã duyệt"" trước đó. "));
                    if (data.EMPLOYEE_ID_APPROVED == UserContext.employeeId)
                        throw new Exception(this.TranslateSys("MSG_TRANSACTION_NOT_HAVE_PERMISSION", "Bạn không có quyền duyệt giao dịch này"));

                        data.JOB_TRAN_STATUS_ID = Job_Tran_Status_Const.APPROVED;
                        data.EMPLOYEE_ID_APPROVED = UserContext.employeeId;

                    var his = new Job_TransactionModel()
                        {
                            PR_KEY = Guid.CreateVersion7(),
                            FR_KEY = Guid.Empty,
                            FR_KEY_REFERENCE = data.JOB_ID,
                            EMPLOYEE_ID = data.EMPLOYEE_ID,
                            JOB_TRAN_ID = data.JOB_TRAN_ID,
                            CONFIRM_STATUS_ID = Job_Tran_Status_Const.CHECKED,
                            JOB_TRAN_STATUS_ID = Job_Tran_Status_Const.APPROVED,
                            EMPLOYEE_ID_TRANSF = UserContext.employeeId,
                            EMPLOYEE_ID_ASSIGN = data.EMPLOYEE_ID,
                            EMPLOYEE_ID_APPROVED = data.EMPLOYEE_ID_APPROVED,
                            EMPLOYEE_ID_ASSIGN_LIST = String.Format("{0},{1},{2},{3}", data.EMPLOYEE_ID, data.LIST_EMPLOYEE_ID_JOIN, data.EMPLOYEE_ID_CHECK, data.EMPLOYEE_ID_APPROVED),
                            JOB_COMMENT = note ?? string.Empty,
                            TYPE_PLAN = "HRM_JOB_1",
                            JOB_TRAN_DATE = DateTime.Now,
                        };
                        historys.Add(his);
                        historys.Where(h => h.FR_KEY_REFERENCE == data.JOB_ID).ToList()
                            .ForEach(h => h.CONFIRM_STATUS_ID = Job_Tran_Status_Const.CHECKED);

                }
                var entitiesJob = _mapper.Map<List<Hr_Project_Job>>(listData);
                if (entitiesJob == null || entitiesJob.Count == 0)
                    throw new Exception(this.TranslateSys("MSG_ENTITY_NULL", "entity null"));

                var entitiesHis = _mapper.Map<List<Job_Transaction>>(historys);
                if (entitiesHis == null || entitiesHis.Count == 0)
                    throw new Exception(this.TranslateSys("MSG_ENTITY_NULL", "entity null"));

                int result = await _repository.Update(entitiesJob, tran);
                int resultHis = await _tranRepo.Insert(entitiesHis, tran);

                await _repository.CommitTransactionAsync(tran);
                {
                    await SendPushICS(listData, historys);
                }
                return new Result(0,
                    this.TranslateSys("MSG_SEND_REPORT_SUCCESS", "Nộp kế hoạch thành công"),
                    listData.Select(x => new Dictionary<string, object>
                    {
                        ["JOB_ID"] = x.JOB_ID,
                        ["JOB_TRAN_STATUS_ID"] = x.JOB_TRAN_STATUS_ID,
                        ["EMPLOYEE_ID_CHECK"] = x.EMPLOYEE_ID_CHECK,
                        ["EMPLOYEE_ID_APPROVED"] = x.EMPLOYEE_ID_APPROVED
                    }).ToList()
                );
            }
            catch (Exception ex)
            {
                _hasError = true;
                except = ex;
                await _repository.RollbackTransactionAsync(tran);
                throw;
            }
            finally
            {
                await this.ActionLogging((_hasError ? ActionType.EDIT_ERR : ActionType.EDIT), listData, except);
            }
        }
        public async Task<Result> CancelAsync(string[] ids, string note)
        {
            Exception? except = null;
            bool _hasError = false;

            ids = ids?.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToArray() ?? new string[] { };
            if (ids == null || ids.Length == 0)
            {
                throw new Exception(this.TranslateSys("MSG_NO_DATA_FOUND", "Không tìm thấy dòng dữ liệu nào"));
            }
            var listData = await _repository.GetByIdlist<Hr_Project_JobModel>(ids);
            if (listData == null || listData.Count == 0)
            {
                throw new Exception(this.TranslateSys("MSG_NO_DATA_FOUND", "Không tìm thấy dòng dữ liệu nào"));
            }

            string listprkey = string.Join(",", ids);
            var historys = await _tranRepo.GetDataByFrKeyRef(listprkey, Dm_Job_Tran.HRM_JOB);


            using DbTransaction tran = await _repository.BeginTransactionAsync();
            try
            {
                bool hasStatus = listData.Any(x => !string.IsNullOrWhiteSpace(x.JOB_TRAN_STATUS_ID));
                if (hasStatus)
                {
                    throw new Exception(this.TranslateSys("MSG_PLAN_JOB_HAS_SUBMIT", "Tìm thấy Kế hoạch đã được gửi trước đó."));
                }

                await Rules<Hr_Project_JobModel>(new RuleContext<Hr_Project_JobModel, Hr_Project_Job>
                {
                    Request = listData,
                    State = RowState.Modified
                });

                foreach (var data in listData)
                {
                    if (data.JOB_TRAN_STATUS_ID == Job_Tran_Status_Const.CANCEL)
                        throw new Exception(this.TranslateSys("MSG_TRANSACTION_HAS_BEEN_CANCELED", "Tồn tại đơn trước đó đã được: Hủy Duyệt "));
                    if (data.EMPLOYEE_ID_APPROVED == UserContext.employeeId)
                        throw new Exception(this.TranslateSys("MSG_TRANSACTION_NOT_HAVE_PERMISSION", "Bạn không có quyền duyệt giao dịch này"));

                    data.JOB_TRAN_STATUS_ID = Job_Tran_Status_Const.CANCEL;
                    data.EMPLOYEE_ID_APPROVED = UserContext.employeeId;

                    var his = new Job_TransactionModel()
                    {
                        PR_KEY = Guid.CreateVersion7(),
                        FR_KEY = Guid.Empty,
                        FR_KEY_REFERENCE = data.JOB_ID,
                        EMPLOYEE_ID = data.EMPLOYEE_ID,
                        JOB_TRAN_ID = data.JOB_TRAN_ID,
                        CONFIRM_STATUS_ID = Job_Tran_Status_Const.CHECKED,
                        JOB_TRAN_STATUS_ID = Job_Tran_Status_Const.CANCEL,
                        EMPLOYEE_ID_TRANSF = UserContext.employeeId,
                        EMPLOYEE_ID_ASSIGN = data.EMPLOYEE_ID,
                        EMPLOYEE_ID_APPROVED = data.EMPLOYEE_ID_APPROVED,
                        EMPLOYEE_ID_ASSIGN_LIST = String.Format("{0},{1},{2},{3}", data.EMPLOYEE_ID, data.LIST_EMPLOYEE_ID_JOIN, data.EMPLOYEE_ID_CHECK, data.EMPLOYEE_ID_APPROVED),
                        JOB_COMMENT = note ?? string.Empty,
                        TYPE_PLAN = "HRM_JOB_1",
                        JOB_TRAN_DATE = DateTime.Now,
                    };
                    historys.Add(his);
                    historys.Where(h => h.FR_KEY_REFERENCE == data.JOB_ID).ToList()
                        .ForEach(h => h.CONFIRM_STATUS_ID = Job_Tran_Status_Const.CHECKED);

                }
                var entitiesJob = _mapper.Map<List<Hr_Project_Job>>(listData);
                if (entitiesJob == null || entitiesJob.Count == 0)
                    throw new Exception(this.TranslateSys("MSG_ENTITY_NULL", "entity null"));

                var entitiesHis = _mapper.Map<List<Job_Transaction>>(historys);
                if (entitiesHis == null || entitiesHis.Count == 0)
                    throw new Exception(this.TranslateSys("MSG_ENTITY_NULL", "entity null"));

                int result = await _repository.Update(entitiesJob, tran);
                int resultHis = await _tranRepo.Insert(entitiesHis, tran);

                await _repository.CommitTransactionAsync(tran);
                {
                    await SendPushICS(listData, historys);
                }
                return new Result(0,
                    this.TranslateSys("MSG_SEND_REPORT_SUCCESS", "Nộp kế hoạch thành công"),
                    listData.Select(x => new Dictionary<string, object>
                    {
                        ["JOB_ID"] = x.JOB_ID,
                        ["JOB_TRAN_STATUS_ID"] = x.JOB_TRAN_STATUS_ID,
                        ["EMPLOYEE_ID_CHECK"] = x.EMPLOYEE_ID_CHECK,
                        ["EMPLOYEE_ID_APPROVED"] = x.EMPLOYEE_ID_APPROVED
                    }).ToList()
                );
            }
            catch (Exception ex)
            {
                _hasError = true;
                except = ex;
                await _repository.RollbackTransactionAsync(tran);
                throw;
            }
            finally
            {
                await this.ActionLogging((_hasError ? ActionType.EDIT_ERR : ActionType.EDIT), listData, except);
            }
        }

        public async Task<List<FileDeleteResult>> DeleteAttachAsync(string[] ids)
        {
            Exception? except = null;
            bool _hasError = false;

            var cleanIds = ids?.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToArray();
            if (cleanIds == null || cleanIds.Length == 0)
            {
                throw new Exception("MSG_ID_NULL");
            }

            using DbTransaction tran = await _repository.BeginTransactionAsync();
            try
            {
                var rsAt = new List<FileDeleteResult>();
                rsAt = await _ftp.DeleteAttachByIds(cleanIds, tran);

                await _repository.CommitTransactionAsync(tran);

                var itemsWithFile = rsAt.Where(x => x.IsDeleted && !string.IsNullOrWhiteSpace(x.FilePath))
                    .Select(x => new FileDeleteRequest { Id = x.Id, FilePath = x.FilePath })
                    .ToList();

                if (itemsWithFile.Any())
                {
                    // Bỏ await đi, thêm _ = là Xóa ngầm
                    _ = _ftp.DeleteAsync(itemsWithFile);
                }
                return rsAt;
            }
            catch (Exception ex)
            {
                _hasError = true;
                except = ex;
                await _repository.RollbackTransactionAsync(tran);
                throw;
            }
            finally
            {
                await this.ActionLogging((_hasError ? ActionType.DELETE_ERR : ActionType.DELETE), cleanIds!, except);
            }
        }

        public async Task<(List<Hr_Project_JobModel> a, List<Hr_Project_JobModel> b)> TestProjectInfo(string id)
            => await _repo.TestProjectInfo(id);

    }
}

