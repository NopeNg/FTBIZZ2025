//using AutoMapper;
using Azure.Core;
using FTSvn.Bussiness.Cache;
using FTSvn.Bussiness.Service.JobTran;
using FTSvn.Data.Entities.Hrm.Leave;
using FTSvn.Data.Entities.Hrm.TK;
using FTSvn.Data.Entities.JobTran;
using FTSvn.Data.Repositories.Hrm.Hr;
using FTSvn.Data.Repositories.Hrm.Leave;
using FTSvn.Data.Repositories.JobTran;
using Main;
using Main.Dtos;
using Main.Extensions;
using Main.Interfaces;
using Main.Systems;
using Main.Utilities;
using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Share.Auth;
using Share.Constants;
using Share.Extensions;
using Share.Hrm.DM;
using Share.Hrm.Leave;
using Share.Hrm.TK;
using Share.Incosaf;
using Share.JobTran;
using Share.Utilities;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Net.NetworkInformation;
using static Org.BouncyCastle.Asn1.Cmp.Challenge;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FTSvn.Bussiness.Service.Hrm.Leave
{
    public class Hr_Employee_Leave_AboutService : Service<Hr_Employee_Leave_About>, IHr_Employee_Leave_AboutService
    {
        //private readonly WebDbContext _context;
        private readonly IHr_Employee_Leave_AboutRepository _about;
        private readonly IHr_Employee_LeaveRepository _leave;
        private readonly IHr_Employee_LeaveService _leaveService;
        private readonly IJob_TransactionRepository _historyRepo;
        private readonly IJT_FrKey_StepRepository _jtfrkey;
        private readonly IJob_Tran_StepRepository _jsStep;
        private readonly IDm_Hrm_WorkdayRepository _hrmWorkday;
        private readonly IDm_Hr_Holiday_InfoRepository _holiday;
        private readonly IHr_Employee_Info_ViewRepository _repoEView;
        private readonly IJT_FrKey_StepService _jt_FrStep;
        private readonly int sysDayStart;
        private readonly int sysMonthStart;
        private readonly int isFixEnd;
        public Hr_Employee_Leave_AboutService(IMapper mapper,
            IHr_Employee_Leave_AboutRepository leaveAbout,
            IHr_Employee_LeaveRepository leave,
            IHr_Employee_LeaveService leaveService,
            IJob_TransactionRepository historyRepo,
            IJT_FrKey_StepRepository jtfrkey,
            IJob_Tran_StepRepository jsStep,
            IDm_Hrm_WorkdayRepository hrmWorkday,
            IDm_Hr_Holiday_InfoRepository holiday,
            IHr_Employee_Info_ViewRepository repoEView,
            IJT_FrKey_StepService jt_FrStep)
            : base(leaveAbout, mapper)
        {
            _about = leaveAbout;
            _leave = leave;
            _leaveService = leaveService;
            _historyRepo = historyRepo;
            _jtfrkey = jtfrkey;
            _jsStep = jsStep;
            _hrmWorkday = hrmWorkday;
            _holiday = holiday;
            _repoEView = repoEView;
            _jt_FrStep = jt_FrStep;
            sysDayStart = _systemVar.list.GetValue<int>("DAY_START_PERIOD_PR", 1);
            sysMonthStart = _systemVar.list.GetValue<int>("MONTH_START_PERIOD_PR", 1);
            isFixEnd = _systemVar.list.GetValue<int>("IS_PR_FIXDAYEND", 0);
        }

        public async Task<List<Dm_FromModel>> GetDm_From()
        {
            List<Dm_FromModel> listData = new List<Dm_FromModel>();
            listData.AddRange(new List<Dm_FromModel> {
                new() { ID = 0, NAME = Translate("DM_FROM", "DM_FROM_0", "Buổi sáng")},
                new() { ID = 1, NAME = Translate("DM_FROM", "DM_FROM_1", "Buổi chiều")},
            });
            return listData;
        }
        public async Task<List<Dm_ToModel>> GetDm_To()
        {
            List<Dm_ToModel> listData = new List<Dm_ToModel>();
            listData.AddRange(new List<Dm_ToModel> {
                new() { ID = 0, NAME = Translate("DM_TO", "DM_TO_0", "Hết chiều")},
                new() { ID = 1, NAME = Translate("DM_TO", "DM_TO_1", "Hết sáng")},
            });
            return listData;
        }

        // --- HÀM CREATE ---
        public override async Task<int> Create<TCreate>(TCreate? request) where TCreate : class
        {
            if(request == null)
                throw new ArgumentNullException(nameof(request));
            // 1. Logic Nghiệp vụ: Chuyển DTO (request) sang Business Model
            var LeaveAbout = _mapper.Map<Hr_Employee_Leave_About>(request);

            // 2. Gọi Repository: Thực hiện thao tác DB, ẩn Context/ADO.NET
            // Logic đặt DateCreate nằm trong MappingProfile hoặc có thể đặt ở đây
            //LeaveAbout.DateCreate = DateTime.Now;

            return await _about.Insert(LeaveAbout);
        }

        // --- HÀM DELETE ---
        //public override async Task<int> Delete(params string[] ids)
        //{
        //    // Logic nghiệp vụ (nếu có)

        //    // Gọi Repository để xóa (Repository sẽ lo việc tìm và xóa Entity)
        //    return await _about.Delete(ids);
        //}
        ///// <summary>
        ///// Thay đổi loại mã nghiệp vụ theo quy trình
        ///// </summary>
        ///// <param name="row">Đơn từ chế độ</param>
        ///// <param name="isWrong">mặc định là true sẽ lấy dữ liệu người duyêt, false là bỏ qua nếu không có sự thay đổi quy trình</param>
        //public void SetJobTran(LeaveAboutModel row, bool isAddNew = true)
        //{
        //    bool isWrong = isAddNew;
        //    //if (this.DataSet.Tables.IndexOf("DM_LEAVE_REASON_SETUP") < 0)
        //    //{
        //    //    this.FTSMain.TableManager.LoadTable(this.DataSet, "DM_LEAVE_REASON_SETUP", " 1=1 ");
        //    //}
        //    //DataRow[] JobtranReason = this.DataSet.Tables["DM_LEAVE_REASON_SETUP"].Select(" JOB_TRAN_ID <> '' AND JOB_TRAN_ID IS NOT NULL ");
        //    //Dictionary<string, string> keyValues = new Dictionary<string, string>();

        //    //if (JobtranReason.Length > 0)
        //    //{
        //    //    keyValues = JobtranReason.AsEnumerable()
        //    //    .Select(r => new KeyValuePair<string, string>(
        //    //        r["LEAVE_REASON_ID"].ToString(),
        //    //        r["JOB_TRAN_ID"].ToString()))
        //    //    .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
        //    //}
        //    //if (keyValues.ContainsKey(row["LEAVE_REASON_ID"].ToString()))
        //    //{
        //    //    string value = keyValues[row["LEAVE_REASON_ID"].ToString()];
        //    //    if (row["JOB_TRAN_ID"].ToString() != value)
        //    //    {
        //    //        isWrong = true;
        //    //        row["JOB_TRAN_ID"] = value;
        //    //    }
        //    //}
        //    //else
        //    //{
        //    //    decimal numDay = Convert.ToDecimal(row["ACP_NUM_DAY"]);
        //    //    /* Lấy lại phân quyền nếu số ngày nghỉ 0 < a < n */
        //    //    decimal NUM_DAY_LEAVE_ADAY = 0;
        //    //    try
        //    //    {
        //    //        NUM_DAY_LEAVE_ADAY = Convert.ToDecimal(this.FTSMain.SystemVars.GetSystemVars("NUM_DAY_LEAVE_ADAY"));
        //    //    }
        //    //    catch (Exception) { }

        //    //    /* Lấy lại phân quyền nếu nghỉ n ngày trở lên */
        //    //    decimal NUM_DAY_LEAVE = 0;
        //    //    try
        //    //    {
        //    //        NUM_DAY_LEAVE = Convert.ToDecimal(this.FTSMain.SystemVars.GetSystemVars("NUM_DAY_LEAVE"));
        //    //    }
        //    //    catch (Exception) { }
        //    //    if (NUM_DAY_LEAVE > 0)
        //    //    {
        //    //        decimal acp_num_day = Convert.ToDecimal(numDay);
        //    //        if (acp_num_day >= NUM_DAY_LEAVE)
        //    //        {
        //    //            if (row["JOB_TRAN_ID"].ToString() != Dm_Job_Tran.EMPLOYEE_LEAVE_NDAY)
        //    //            {
        //    //                isWrong = true;
        //    //                row["JOB_TRAN_ID"] = Dm_Job_Tran.EMPLOYEE_LEAVE_NDAY;
        //    //            }
        //    //        }
        //    //        else
        //    //        {
        //    //            if (NUM_DAY_LEAVE_ADAY > 0 && NUM_DAY_LEAVE_ADAY < NUM_DAY_LEAVE)
        //    //            {
        //    //                if (acp_num_day >= NUM_DAY_LEAVE_ADAY && acp_num_day < NUM_DAY_LEAVE)
        //    //                {
        //    //                    if (row["JOB_TRAN_ID"].ToString() != Dm_Job_Tran.EMPLOYEE_LEAVE_ADAY)
        //    //                    {
        //    //                        isWrong = true;
        //    //                        row["JOB_TRAN_ID"] = Dm_Job_Tran.EMPLOYEE_LEAVE_ADAY;
        //    //                    }
        //    //                }
        //    //                else
        //    //                {
        //    //                    if (row["JOB_TRAN_ID"].ToString() != Dm_Job_Tran.EMPLOYEE_LEAVE)
        //    //                    {
        //    //                        isWrong = true;
        //    //                        row["JOB_TRAN_ID"] = Dm_Job_Tran.EMPLOYEE_LEAVE;
        //    //                    }
        //    //                }
        //    //            }
        //    //            else
        //    //            {
        //    //                if (row["JOB_TRAN_ID"].ToString() != Dm_Job_Tran.EMPLOYEE_LEAVE)
        //    //                {
        //    //                    isWrong = true;
        //    //                    row["JOB_TRAN_ID"] = Dm_Job_Tran.EMPLOYEE_LEAVE;
        //    //                }
        //    //            }
        //    //        }
        //    //    }
        //    //    else
        //    //    {
        //    //        if (row["JOB_TRAN_ID"].ToString() != Dm_Job_Tran.EMPLOYEE_LEAVE)
        //    //        {
        //    //            isWrong = true;
        //    //            row["JOB_TRAN_ID"] = Dm_Job_Tran.EMPLOYEE_LEAVE;
        //    //        }
        //    //    }
        //    //}
        //    if (isWrong && row.JOB_TRAN_STATUS_ID != Job_Tran_Status_Const.APPROVED)
        //    {
        //        this.SetManager(row);
        //    }
        //}
        /// <summary>
        /// Set thay đổi phân quyền Job_Tran_Config
        /// </summary>
        /// <param name="row">dữ liệu Leave_About</param>
        /// <param name="job_tran_id"></param>
        /// <param name="employee_id"></param>
        /// <param name="status_id"></param>
        public async void SetManager(LeaveAboutModel row)
        {
            row.STEP_ID = 0;
            if (row.JOB_TRAN_STATUS_ID != Job_Tran_Status_Const.DRAFT)
            {
                row.JOB_TRAN_STATUS_ID = row.JOB_TRAN_STATUS_ID != Job_Tran_Status_Const.DRAFT
                    ? Job_Tran_Status_Const.CHECK
                    : row.JOB_TRAN_STATUS_ID;
            }
            IDictionary<string, object?> newrow = row.ToDictionary();
            ArgsStep argsStep = await _jsStep.GetManage(
                new ArgsStep { 
                    tableName = _about.TableName, 
                    applyRow = newrow! 
                }
            );
            #region Update vào bảng JOB_TRAN_FRKEY_STEP
            Guid fr_key_step = await _jtfrkey.RenderFrkeyStep(
                new JT_FrKey_Step { 
                    FR_KEY_STEP = Guid.NewGuid(),
                    JOB_TRAN_ID = argsStep.JOB_TRAN_ID, 
                    EMPLOYEE_ID = argsStep.EMPLOYEE_ID,
                    LIST_VIEW = argsStep.LIST_VIEW,
                    LIST_STEP = argsStep.LIST_STEP,
                }
            );
            if(argsStep != null && argsStep.applyInfo != null)
            {
                argsStep.applyInfo.FR_KEY_STEP = fr_key_step;
            }

            #endregion

            if (argsStep != null && argsStep.applyInfo != null)
            {
                row.EMPLOYEE_ID = argsStep.applyInfo.EMPLOYEE_ID;
                row.EMPLOYEE_NAME = argsStep.applyInfo.EMPLOYEE_NAME;
                row.POSITION_ID = argsStep.applyInfo.POSITION_ID;
                row.POSITION_NAME = argsStep.applyInfo.POSITION_NAME;
                row.PR_ORGANIZATION_ID = argsStep.applyInfo.PR_ORGANIZATION_ID;
                row.PR_ORGANIZATION_NAME = argsStep.applyInfo.PR_ORGANIZATION_NAME;
                row.EMPLOYEE_ID_CHECK = argsStep.applyInfo.EMPLOYEE_ID_CHECK;
                //row.EMPLOYEE_ID_CHECK_NAME = argsStep.applyInfo.EMPLOYEE_NAME_CHECK;
                row.EMPLOYEE_ID_APPROVED = argsStep.applyInfo.EMPLOYEE_ID_APPROVED;
                //row.EMPLOYEE_ID_APPROVED_NAME = argsStep.applyInfo.EMPLOYEE_NAME_APPROVED;
                if (!string.IsNullOrEmpty(argsStep.applyInfo.EMPLOYEE_ID_CHECK))
                {
                    row.NEXT_EMPLOYEE_ID = argsStep.applyInfo.EMPLOYEE_ID_CHECK;
                    row.NEXT_EMPLOYEE_NAME = argsStep.applyInfo.EMPLOYEE_NAME_CHECK;
                }
                else
                {
                    if (!string.IsNullOrEmpty(argsStep.applyInfo.EMPLOYEE_ID_APPROVED))
                    {
                        row.NEXT_EMPLOYEE_ID = argsStep.applyInfo.EMPLOYEE_ID_APPROVED;
                        row.NEXT_EMPLOYEE_NAME = argsStep.applyInfo.EMPLOYEE_NAME_APPROVED;
                    }
                }
                row.FR_KEY_STEP = argsStep.applyInfo.FR_KEY_STEP;
                row.STEP_ID = 0;
            }
        }
        //public override async Task<List<TView>> NewRows<TView>(Dictionary<string, object>? parameters = null)
        //{
        //    List<LeaveAboutModel> rows = new();
        //    string mStatus_defaul = _systemVar.list.GetValue<string>("HR_EMPLOYEE_LEAVE_STATUS", Hr_Employee_Leave_Status.Wait);

        //    if (parameters != null && parameters.Count > 0)
        //    {
        //        bool isAddNewTran = parameters.TryGetValue("isAddNewTran", out object? value) && value is bool b ? b : false;
        //        string localNetWork = parameters.TryGetValue("localNetWork", out var loc) && loc is not null 
        //            ? loc.ToString() ?? string.Empty 
        //            : string.Empty;
        //        LeaveAboutModel row = new LeaveAboutModel()
        //        {
        //            PR_KEY = Guid.NewGuid(),
        //            EMPLOYEE_ID = parameters.TryGetValue("employee_id", out object? ev) && ev is not null 
        //                ? ev.ToString() ?? string.Empty 
        //                : string.Empty,
        //            EMPLOYEE_NAME = parameters.TryGetValue("employee_name", out object? env) && env is not null 
        //                ? env.ToString() ?? string.Empty 
        //                : string.Empty,
        //            STATUS = mStatus_defaul,
        //            PR_ORGANIZATION_ID = parameters.GetValue("pr_org_id", string.Empty),
        //            PR_ORGANIZATION_NAME = parameters.GetValue("pr_org_name", string.Empty),
        //            POSITION_ID = parameters.GetValue("pos_id", string.Empty),
        //            POSITION_NAME = parameters.GetValue("pos_name", string.Empty),
        //            PR_KEY_CANCEL = Guid.Empty,
        //            ACP_EMPLOYEE_ID = parameters.GetValue("acp_employee_id", string.Empty),
        //            LOT1 = 0,
        //            LOT2 = 0,
        //            RQ_DAY_START = DateTime.Today,
        //            RQ_END_START = DateTime.Today,
        //            ACP_DAY_START = DateTime.Today,
        //            ACP_DAY_END = DateTime.Today,
        //            ACP_DATE = DateTime.Today,
        //            EMPLOYEE_ID_REG = parameters.GetValue("employee_id_reg", string.Empty),
        //            STEP_ID = 0,
        //            JOB_TRAN_STATUS_ID = Job_Tran_Status_Const.DRAFT,
        //            JOB_TRAN_ID = (isAddNewTran) ? Dm_Job_Tran.EMPLOYEE_LEAVE : string.Empty,
        //        };
        //        rows.Add(row);

        //        string employeeIdTeam = string.Empty;
        //        string?[] employeeIdList = rows.Select(x => x.EMPLOYEE_ID).Where(id => !string.IsNullOrEmpty(id)).Distinct().ToArray();
        //        if (employeeIdList != null && employeeIdList.Length > 0)
        //        {
        //            employeeIdTeam = string.Join("','", employeeIdList);
        //            DateTime MinDate = rows.Min(x => x.ACP_DAY_START);
        //            DateTime MaxDate = rows.Max(x => x.ACP_DAY_END);
        //            List<Hr_Employee_Leave> leaves = await _leave.GetByEmplist<Hr_Employee_Leave>(
        //                new Dictionary<string, object>
        //                {
        //                    { "employee_id_list", employeeIdTeam },
        //                    { "StartDate", MinDate },
        //                    { "EndDate", MaxDate },
        //                }
        //            );
        //            var leaveMap = leaves.ToDictionary(
        //                x => (x.EMPLOYEE_ID, x.LEAVE_DATE, x.LOT)
        //            );
        //            List<Hr_Employee_Leave> leavedel = new();
        //            foreach (LeaveAboutModel item in rows)
        //            {
        //                if (!string.IsNullOrEmpty(item.LEAVE_REASON_ID))
        //                {
        //                    this.SetValueNumDay(item, leaveMap, ref leavedel);

        //                    if (isAddNewTran)
        //                    {
        //                        this.SetJobTran(item);
        //                    }
        //                }
        //            }
        //        }
        //    }
        //    return await Task.FromResult(rows.Adapt<List<TView>>());
        //}
        public override TView NewRow<TView>(TView data)
        {
            string mStatus_defaul = _systemVar.list.GetValue<string>("HR_EMPLOYEE_LEAVE_STATUS", Hr_Employee_Leave_Status.Wait);
            var item = base.NewRow<TView>(data);
            if (item is LeaveAboutModel m)
            {
                m.PR_KEY = Guid.CreateVersion7();
                m.STATUS = mStatus_defaul;
                m.PR_KEY_CANCEL = Guid.Empty;
                m.LOT1 = 0;
                m.LOT2 = 0;
                m.RQ_DAY_START = DateTime.Today;
                m.RQ_END_START = DateTime.Today;
                m.ACP_DAY_START = DateTime.Today;
                m.ACP_DAY_END = DateTime.Today;
                m.ACP_DATE = DateTime.Today;
                m.STEP_ID = 0;
                m.JOB_TRAN_STATUS_ID = Job_Tran_Status_Const.DRAFT;
                m.JOB_TRAN_ID = Dm_Job_Tran.EMPLOYEE_LEAVE;
                m.YEAR_PERIOD = Functions.PeriodYear(m.ACP_DAY_START, sysDayStart, sysMonthStart, isFixEnd);
                m.MONTH_PERIOD = Functions.PeriodMonth(m.ACP_DAY_START, sysDayStart, sysMonthStart, isFixEnd);
            }
            return item;
        }
        public async Task<List<LeaveAboutModel>> NewRows(List<LeaveAboutModel> listData)
        {
            var rows = base.NewRows(listData, data => 
            { 
                return this.NewRow(data); 
            });
            /* Gán thông tin nhân viên */
            await _repoEView.SetHrInfo<LeaveAboutModel>(rows, (r, emp) =>
            {
                if (r is LeaveAboutModel m)
                {
                    m.EMPLOYEE_NAME = emp.EMPLOYEE_NAME;
                    m.PR_ORGANIZATION_ID = emp.PR_ORGANIZATION_ID;
                    m.PR_ORGANIZATION_NAME = emp.PR_ORGANIZATION_NAME;
                    m.POSITION_ID = emp.POSITION_ID;
                    m.POSITION_NAME = emp.POSITION_NAME;
                }
            });
            var models = new RowModel<LeaveAboutModel>([IdField], rows);
            /* Tính số ngày */
            var leaveModel = await _leaveService.SetValueNumDayAsync(models.ToEntries());
            /* Gán quy trình duyệt */
            await this.GetStepsAsync(_jt_FrStep, rows, (r, s) =>
            {
                if (r is LeaveAboutModel m && !string.IsNullOrWhiteSpace(m.LEAVE_REASON_ID))
                {
                    m.STEP_ID = 0;
                    m.FR_KEY_STEP = s.FrKeyStep;
                    m.EMPLOYEE_ID_CHECK = s.employeeIdCheck;
                    m.EMPLOYEE_ID_CHECK_NAME = s.employeeNameCheck;
                    m.EMPLOYEE_ID_APPROVED = s.employeeIdApproved;
                    m.EMPLOYEE_ID_APPROVED_NAME = s.employeeNameApproved;
                    m.NEXT_EMPLOYEE_ID = s.nextEmployeeId;
                    m.NEXT_EMPLOYEE_NAME = s.nextEmployeeName;
                    m.LIST_VIEW = s.listView;
                    m.LIST_STEP = s.listStep;
                }

            });
            return rows;
        }

        public async Task<PageView<LeaveAboutModel>> GetDataPaging(GridRequest request)
        {
            PageView<LeaveAboutModel> pageEntity = await _about.GetDataByUserAsync(request);
            return pageEntity;
        }

        protected override async Task Rules<TModel>(IRuleContext context)
        {
            if (context is RuleContext<LeaveAboutModel, Hr_Employee_Leave_About> ctx)
            {
                var request = ctx.Request;  // List<LeaveAboutModel>
                var entities = ctx.Entities; // List<TEntity>
                var entityDict = ctx.EntityDict;
                var state = ctx.State;       // RowState

                //var jsonData = request.Select(m => new
                //{
                //    m.PR_KEY,
                //    m.EMPLOYEE_ID,
                //    m.IS_ONLINE,
                //    m.CHECK_TYPE,
                //    DATE_CHECK = m.DATE_CHECK.ToString("yyyy-MM-dd"),
                //    TIME_CHECK = m.TIME_CHECK.ToString("yyyy-MM-dd HH:mm:ss"),
                //    m.YEAR_PERIOD,
                //    m.MONTH_PERIOD,
                //    m.JOB_TRAN_STATUS_ID,
                //    RowState = state.ToString()
                //}).ToList();

                // Hàm check điều kiện 3 trong 1.
                // 1. Check số lượng đơn BS/Ngày.
                // 2. Check số lượng đơn BS/Tháng.
                // 3. Check trùng thời gian TIME_CHECK 2 loại đơn: chấm công và Bổ sung
                //var errorValidate = await ValidateTimeCheckInOut(jsonData);
                //if (errorValidate.Count > 0)
                //{
                //    var firstError = errorValidate.First().Value;
                //    throw new Exception(firstError.errorMsg).AppendErrors(errorValidate);
                //}
                //int RegBackDate = _systemVar.list.GetValue<int>("REG_BACK_DATE_CHECK_INOUT_MAP", 0);
                //int AddHourIn = _systemVar.list.GetValue<int>("CHECK_EDIT_IN", 0);
                //int AddHourOut = _systemVar.list.GetValue<int>("CHECK_EDIT_OUT", 0);
                //int IsLockTK = _systemVar.list.GetValue<int>("BLOCK_CREATE_WHEN_PERIOD_LOCKED", 0); /* Khóa kỳ công */

                foreach (var item in request)
                {
                    var entity = entityDict.GetValueOrDefault(item.PR_KEY.ToString());

                    if (state is RowState.Added or RowState.Modified)
                    {
                        if (item is LeaveAboutModel m)
                        {
                            if (string.IsNullOrWhiteSpace(m.EMPLOYEE_ID))
                            {
                                throw new Exception(TranslateSys("MSG_EMPLOYEE_ID_INVAID", "Mã nhân viên chưa xác định"));
                            }
                            if (string.IsNullOrWhiteSpace(m.PR_ORGANIZATION_ID))
                            {
                                throw new Exception(TranslateSys("MSG_PR_ORGANIZATION_ID_INVAID", "Mã phòng ban chưa xác định"));
                            }
                            if (string.IsNullOrWhiteSpace(m.POSITION_ID))
                            {
                                throw new Exception(TranslateSys("MSG_POSITION_ID_INVAID", "Mã chức vụ chưa xác định"));
                            }
                            if (string.IsNullOrWhiteSpace(m.EMPLOYEE_ID_APPROVED))
                            {
                                throw new Exception(TranslateSys("MSG_APPROVER_INVAID", "Người duyệt chưa được xác định"));
                            }
                            //if (m.TIME_CHECK.Year <= 1970)
                            //{
                            //    throw new Exception(TranslateSys("MSG_TIME_CHECK_INVAID", "Giờ chấm chưa được xác định"));
                            //}
                            //if (state is RowState.Added)
                            //{
                            //    var rs = checkinADJ(m);
                            //    if (!rs.result)
                            //    {
                            //        Exception adjex = new Exception("MSG_LOCK_CHECK_IN_ADJ");
                            //        adjex.Data.Add("LOCK_ADJ", rs.timein_Adj.ToString("HH:mm"));
                            //        throw adjex;
                            //    }
                            //}
                            //else if (state is RowState.Modified)
                            //{
                            //    if (m.IS_ONLINE)
                            //    {
                            //        throw new Exception(SysErrors.GpsUpdateNotAllowed);
                            //    }
                            //    else
                            //    {
                            //        if (entity != null && entity.JOB_TRAN_STATUS_ID != Job_Tran_Status_Const.DRAFT && entity.JOB_TRAN_STATUS_ID != Job_Tran_Status_Const.WITHDRAW)
                            //        {
                            //            throw new Exception(TranslateSys(SysErrors.InvalidStatusForUpdate) + ":" + entity.JOB_TRAN_STATUS_ID);
                            //        }
                            //    }
                            //}
                            if (UserContext.platformApi is PlatformApi.Mobile or PlatformApi.Web or PlatformApi.Api)
                            {
                                //if (!m.IS_ONLINE)
                                //{
                                //    /* Kiểm tra đơn BS được phép đăng ký về quá khứ */
                                //    if (RegBackDate != 0)
                                //    {
                                //        DateTime RegbackTime = DateTime.Today.AddDays(-RegBackDate);
                                //        if (RegbackTime > m.DATE_CHECK)
                                //        {
                                //            throw new Exception(TranslateSys("MSG_REG_BACK_DATE_VIOLATE", "Vi phạm số ngày được phép đăng ký về quá khứ"));
                                //        }
                                //    }
                                //    /* Kiểm tra thời điểm được phép đăng ký BS */
                                //    int AddHour = 0;
                                //    if (m.CHECK_TYPE == "in")
                                //    {
                                //        AddHour = AddHourIn;
                                //    }
                                //    else if (m.CHECK_TYPE == "out")
                                //    {
                                //        AddHour = AddHourOut;
                                //    }

                                //    if (AddHour != 0)
                                //    {
                                //        DateTime time_check = m.TIM_CHECK_FULL;
                                //        if (time_check.AddHours(AddHour) <= DateTime.Now)
                                //        {
                                //            throw new Exception(TranslateSys("MSG_CHECK_EDIT_INOUT", "Vi phạm thời gian được phép đăng ký"));
                                //        }
                                //    }
                                //}

                                ///* IsLockTK == 1 :Bật tính năng khóa kỳ công thì không cho tạo đơn */
                                //if (IsLockTK == 1)
                                //{
                                //    /* Chưa bốc tính năng từ bản cũ sang. Viết tại đây */

                                //}

                            }

                        }

                    }
                    else if (state is RowState.Deleted)
                    {
                        if (item is LeaveAboutModel m)
                        {
                            if (m.JOB_TRAN_STATUS_ID != Job_Tran_Status_Const.DRAFT && m.JOB_TRAN_STATUS_ID != Job_Tran_Status_Const.WITHDRAW)
                            {
                                throw new Exception(TranslateSys(SysErrors.InvalidStatusForUpdate) + ":" + m.JOB_TRAN_STATUS_ID);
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
                foreach (var req in request)
                {
                    if (req is LeaveAboutModel m)
                    {
                        m.DATE_ADD_NEW = DateTime.Now;
                        m.DATE_CREATE = DateTime.Now;
                        m.DATE_MODIFILE = DateTime.Now;
                    }
                }

                await Rules<TCreate>(new RuleContext<TCreate, LeaveAboutModel>
                {
                    Request = request,
                    State = RowState.Added
                });

                var entities = _mapper.Map<List<Hr_Employee_Leave_About>>(request);
                if (entities == null || entities.Count == 0)
                    throw new Exception("MSG_ENTITY_NULL");

                int result = await _repository.Insert(entities, tran);

                /* Commit & Gửi thông báo */
                await _repository.CommitTransactionAsync(tran);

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
            //string listprkey = string.Join(",", cleanIds);
            var listData = await _repository.GetByIdlist<LeaveAboutModel>(cleanIds);
            if (listData == null || listData.Count == 0)
            {
                throw new Exception(SysErrors.RowsNull);
            }
            cleanIds = listData.Where(x => x.PR_KEY != Guid.Empty)
                .Select(x => x.PR_KEY!.ToString()!)
                .ToArray() ?? Array.Empty<string>();

            await Rules<LeaveAboutModel>(new RuleContext<LeaveAboutModel, Hr_Employee_Leave_About>
            {
                Request = listData,
                State = RowState.Deleted
            });

            var historys = await _historyRepo.GetDataByJsonData(listData);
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
                    int rshis = await _historyRepo.Delete(idhistory, tran);
                }
                if (result > 0)
                {
                    // Load ds FileAtach cần xóa (Cái này chưa viết bổ sung sau)
                    //rsAt = await _ftp.DeleteAttachByFrKey(listprkey, Dm_Job_Tran.HRM_JOB, tran);
                }
                await _repository.CommitTransactionAsync(tran);

                var itemsWithFile = rsAt.Where(x => x.IsDeleted && !string.IsNullOrWhiteSpace(x.FilePath))
                    .Select(x => new FileDeleteRequest { Id = x.Id, FilePath = x.FilePath })
                    .ToList();

                if (itemsWithFile.Any())
                {
                    // Xóa file attach (Cái này chưa viết bổ sung sau)
                    //_ = _ftp.DeleteAsync(itemsWithFile);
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



        // --- HÀM GET ALL ---
        public override async Task<List<TView>> GetAll<TView>(Dictionary<string, object>? parameters = null)
        {
            // 1. Gọi Repository để lấy Business Model
            var entities = await _about.GetAll<TView>();

            // 2. Chuyển Business Model sang DTO để trả về client
            return _mapper.Map<List<TView>>(entities);
        }

        // --- HÀM GET BY ID ---
        public override async Task<TView> GetById<TView>(string id)
        {
            // 1. Gọi Repository để lấy Business Model
            var entity = await _about.GetById<TView>(id);

            if (entity == null)
                throw new Exception("MSG_ENTITY_NULL");

            // 2. Chuyển Business Model sang DTO (Model)
            return _mapper.Map<TView>(entity);
        }

        // --- HÀM GET ALL PAGING ---
        public override async Task<PageView<TView>> GetAllPaging<TView>(Dictionary<string, object>? parameters = null)
        {
            // Tầng Service không nên thực hiện logic phân trang và filter,
            // mà nên ủy quyền cho Repository

            // 1. Gọi Repository để lấy dữ liệu phân trang (đã được lọc)
            PageView<TView> pagedData = await _about.GetAllPagingAsync<TView>(parameters);

            // 2. Chuyển đổi Items (List<Hr_Employee_Leave_About>) thành List<LeaveAboutModel>
            //PageView<LeaveAboutModel> PageViewModel = new PageView<LeaveAboutModel>()
            //{
            //    Total = pagedData.Total,
            //    Items = _mapper.Map<List<LeaveAboutModel>>(pagedData.Items),
            //};
            return pagedData;
        }

        // --- HÀM UPDATE ---
        public override async Task<int> Update<TUpdate>(TUpdate? request) where TUpdate : class
        {
            LeaveAboutModel req = request as LeaveAboutModel ?? new LeaveAboutModel();
            // 1. Logic nghiệp vụ (có thể gọi GetById để kiểm tra tính hợp lệ)
            var rows = await _about.GetById<LeaveAboutModel>(req.PR_KEY.ToString());
            if (rows == null)
                throw new Exception("MSG_ENTITY_NULL");

            // 2. Dùng Mapper để cập nhật các thuộc tính từ DTO vào Business Model hiện tại
            Hr_Employee_Leave_About entity = new();
            _mapper.Map(request, entity);
            // 3. Gọi Repository để thực hiện UPDATE
            return await _about.Update(entity);
        }

        // THÊM TRIỂN KHAI CHO HÀM BỊ THIẾU
        public async Task<decimal> GetTotalSpending()
        {
            // Ví dụ: Gọi Repository để lấy tất cả
            var entity = await _about.GetAll<LeaveAboutModel>();

            // Logic tính toán: Ví dụ tính tổng trường Money
            decimal totalSpending = entity.Sum(b => b.ACP_NUM_DAY);

            return totalSpending;
        }
        public override async Task<TView> ResetStep<TView>(TView row)
        {
            if (row != null)
            {
                if (row is LeaveAboutModel item)
                {
                    item.YEAR_PERIOD = Functions.PeriodYear(item.ACP_DAY_START, sysDayStart, sysMonthStart, isFixEnd);
                    item.MONTH_PERIOD = Functions.PeriodMonth(item.ACP_DAY_START, sysDayStart, sysMonthStart, isFixEnd);
                    List<LeaveAboutModel> rows = [item];
                    var models = new RowModel<LeaveAboutModel>([IdField], rows);
                    /* Tính số ngày */
                    var leaveModel = await _leaveService.SetValueNumDayAsync(models.ToEntries());
                    /* Gán quy trình duyệt */
                    await this.GetStepsAsync(_jt_FrStep, rows, (r, s) =>
                    {
                        if (r is LeaveAboutModel m && !string.IsNullOrWhiteSpace(m.LEAVE_REASON_ID))
                        {
                            m.STEP_ID = 0;
                            m.FR_KEY_STEP = s.FrKeyStep;
                            m.EMPLOYEE_ID_CHECK = s.employeeIdCheck;
                            m.EMPLOYEE_ID_CHECK_NAME = s.employeeNameCheck;
                            m.EMPLOYEE_ID_APPROVED = s.employeeIdApproved;
                            m.EMPLOYEE_ID_APPROVED_NAME = s.employeeNameApproved;
                            m.NEXT_EMPLOYEE_ID = s.nextEmployeeId;
                            m.NEXT_EMPLOYEE_NAME = s.nextEmployeeName;
                            m.LIST_VIEW = s.listView;
                            m.LIST_STEP = s.listStep;
                        }
                    });
                }
            }
            return row ?? new TView();
        }

        #region Nhân Gửi đơn hoặc Rút đơn
        public async Task<Result> Submit(string[] ids, string note)
        {
            Exception? except = null;
            bool _hasError = false; 
            var listSubmit = new List<LeaveAboutModel>();

            ids = ids?.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToArray() ?? new string[] { };
            if (ids == null || ids.Length == 0)
                throw new Exception(SysErrors.IdsInvaid);

            if (string.IsNullOrWhiteSpace(UserContext.employeeId))
                throw new Exception(SysErrors.UserEmployeeInvalid);

            var models = await _repository.GetModelByIdlist<LeaveAboutModel>(ids);
            if (models == null || models.Count == 0)
                throw new Exception(SysErrors.RowsNull);

            var Rows = models.ToEntries();
            bool hasNoPerSubmit = Rows.Any(x =>
                (x.Item.EMPLOYEE_ID != UserContext.employeeId && x.Item.EMPLOYEE_ID_REG != UserContext.employeeId) ||
                (x.Item.JOB_TRAN_STATUS_ID is not (null or "" or Job_Tran_Status_Const.DRAFT or Job_Tran_Status_Const.WITHDRAW))
            );
            if (hasNoPerSubmit)
            {
                string errorId = SysErrors.HasNoPerSubmit;
                string errorMsg = TranslateSys(SysErrors.HasNoPerSubmit);
                var errorDict = Rows
                    .Where(x =>
                        (x.Item.EMPLOYEE_ID != UserContext.employeeId && x.Item.EMPLOYEE_ID_REG != UserContext.employeeId) ||
                        (x.Item.JOB_TRAN_STATUS_ID is not (null or "" or Job_Tran_Status_Const.DRAFT))
                    )
                    .ToDictionary(
                        x => x.Item.PR_KEY.ToString(), // Thay x.Id bằng khóa chính (Guid) của Job_TransactionModel
                        x => new ErrorInfo
                        {
                            errorId = errorId,
                            errorMsg = errorMsg
                        }
                    );
                throw new Exception(errorMsg).AppendErrors(errorDict);
            }
            var listData = models.GetList();
            var historyModels = new RowModel<Job_TransactionModel>(["PR_KEY"], new List<Job_TransactionModel>());
            {
                historyModels.AddIndex(["FR_KEY_REFERENCE", "JOB_TRAN_ID"]);
            }
            
            using DbTransaction tran = await _repository.BeginTransactionAsync();
            try
            {
                await Rules<LeaveAboutModel>(new RuleContext<LeaveAboutModel, Hr_Employee_Leave_About>
                {
                    Request = listData,
                    State = RowState.Modified
                });

                foreach (var r in Rows)
                {
                    r.Set("JOB_TRAN_STATUS_ID", Job_Tran_Status_Const.CHECK);
                    r.Set("STEP_ID", 0);
                    r.Set("STEP_EMPLOYEE_ID", string.Empty);
                    if (r.Item.LEAVE_TYPE != nameof(UserAction.WebImport) && UserContext.action == UserAction.WebImport)
                    {
                        r.Set("LEAVE_TYPE", nameof(UserAction.WebImport));
                    }

                    historyModels.AddSubmit(r.Item, x => {
                        x.JOB_COMMENT = r.Item.COMMENTS;
                        x.EMPLOYEE_ID_ASSIGN_LIST = new string[] { 
                            r.Item.EMPLOYEE_ID, 
                            r.Item.STEP_EMPLOYEE_ID, 
                            r.Item.NEXT_EMPLOYEE_ID, 
                            r.Item.EMPLOYEE_ID_CHECK, 
                            r.Item.EMPLOYEE_ID_APPROVED,
                            r.Item.SUB_EMPLOYEE_ID,
                            r.Item.LIST_VIEW
                        }.ToUniqueString();
                    });

                }

                /* Chỉ lấy ra dòng bị sửa đổi trước khi Update để gửi tin nhắn Email */
                listSubmit = models.ToUpserted();
                int resultTime = await _repository.UpdateData(models, tran);
                int resultHis = await _historyRepo.UpdateData(historyModels, tran);

                await _repository.CommitTransactionAsync(tran);
                if (resultTime > 0)
                {
                    await SendPushAsync(listSubmit, historyModels.ToList(), m => new PushTemplate
                    {
                        FcmTemplate = (UserContext.action == UserAction.WebImport) ? "MSG_LEAVE_IMPORT_SUBMIT" : "MSG_EMPLOYEE_LEAVE_CHECK"
                    });
                }
                return new Result(0, TranslateSys(SysErrors.MsgSuccess),
                    listSubmit.Select(x => new Dictionary<string, object>
                    {
                        ["PR_KEY"] = x.PR_KEY,
                        ["JOB_TRAN_STATUS_ID"] = x.JOB_TRAN_STATUS_ID,
                        ["NEXT_EMPLOYEE_ID"] = x.NEXT_EMPLOYEE_ID,
                        ["NEXT_EMPLOYEE_NAME"] = x.NEXT_EMPLOYEE_NAME,
                        ["STEP_EMPLOYEE_ID"] = x.STEP_EMPLOYEE_ID,
                        ["STEP_EMPLOYEE_NAME"] = x.STEP_EMPLOYEE_NAME,
                        ["EMPLOYEE_ID_APPROVED"] = x.EMPLOYEE_ID_APPROVED,
                        ["EMPLOYEE_ID_APPROVED_NAME"] = x.EMPLOYEE_ID_APPROVED_NAME,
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
                await this.ActionLogging((_hasError ? ActionType.EDIT_ERR : ActionType.EDIT), listSubmit, except);
            }
        }
        public async Task<Result> Withdraw(string[] ids, string note)
        {
            Exception? except = null;
            bool _hasError = false;
            var listWithdraw = new List<LeaveAboutModel>();

            ids = ids?.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToArray() ?? new string[] { };
            if (ids == null || ids.Length == 0)
                throw new Exception(SysErrors.IdsInvaid);

            if (string.IsNullOrWhiteSpace(UserContext.employeeId))
                throw new Exception(SysErrors.UserEmployeeInvalid);

            var models = await _repository.GetModelByIdlist<LeaveAboutModel>(ids);
            if (models == null || models.Count == 0)
                throw new Exception(SysErrors.RowsNull);

            var Rows = models.ToEntries();
            bool HasNoPerWithdraw = Rows.Any(x => 
                (x.Item.EMPLOYEE_ID != UserContext.employeeId && x.Item.EMPLOYEE_ID_REG != UserContext.employeeId) ||
                (x.Item.JOB_TRAN_STATUS_ID != Job_Tran_Status_Const.CHECK && x.Item.JOB_TRAN_STATUS_ID != Job_Tran_Status_Const.CHECKED)
            );
            if (HasNoPerWithdraw)
            {
                string errorId = SysErrors.HasNoPerWithdraw;
                string errorMsg = TranslateSys(SysErrors.HasNoPerWithdraw);
                var errorDict = Rows
                    .Where(x => x.Item.EMPLOYEE_ID != UserContext.employeeId && x.Item.EMPLOYEE_ID_REG != UserContext.employeeId)
                    .ToDictionary(
                        x => x.Item.PR_KEY.ToString(), // Thay x.Id bằng khóa chính (Guid) của Job_TransactionModel
                        x => new ErrorInfo
                        {
                            errorId = errorId,
                            errorMsg = errorMsg
                        }
                    );
                throw new Exception(errorMsg).AppendErrors(errorDict);
            }
            var listData = models.GetList();
            var modelsHistory = await _historyRepo.GetModelByJsonData(models.GetList());

            using DbTransaction tran = await _repository.BeginTransactionAsync();
            try
            {
                await Rules<LeaveAboutModel>(new RuleContext<LeaveAboutModel, Hr_Employee_Leave_About>
                {
                    Request = listData,
                    State = RowState.Modified
                });

                foreach (var r in Rows)
                {
                    r.Set("JOB_TRAN_STATUS_ID", Job_Tran_Status_Const.WITHDRAW);
                    r.Set("STEP_ID", 0);
                    r.Set("STEP_EMPLOYEE_ID", string.Empty);
                    r.Set("EMAIL_STEP_ID", 0);
                    r.Set("DATE_MODIFILE", DateTime.Now);

                    List<FrKey_Step>? dtStep = null;
                    try { dtStep = JsonConvert.DeserializeObject<List<FrKey_Step>>(r.Item.LIST_STEP); } catch { }

                    var validSteps = dtStep?.Where(x => x.STEP_ID > 0)
                        .OrderBy(x => x.STEP_ID)
                        .ThenByDescending(x => x.IS_DEFAUT)
                        .ToList();
                    if (validSteps != null && validSteps.Any())
                    {
                        // 2. Ưu tiên lấy đúng nhân viên đang khớp, nếu không có thì fallback lấy thằng đầu tiên
                        var targetStep = validSteps.FirstOrDefault(x => x.STEP_EMPLOYEE_ID == r.Item.EMPLOYEE_ID_CHECK)
                                         ?? validSteps.First();
                        r.Item.EMPLOYEE_ID_CHECK = targetStep.STEP_EMPLOYEE_ID;
                        r.Item.NEXT_EMPLOYEE_ID = targetStep.STEP_EMPLOYEE_ID;
                    }
                    else
                    {
                        r.Item.NEXT_EMPLOYEE_ID = r.Item.EMPLOYEE_ID_CHECK;
                    }

                    modelsHistory.AddWithdraw(r.Item, x => {
                        if (r.Item.LEAVE_TYPE == nameof(UserAction.WebImport))
                        {
                            x.TYPE_PLAN = r.Item.LEAVE_TYPE;
                        }
                        x.JOB_COMMENT = note;
                        x.EMPLOYEE_ID_ASSIGN_LIST = new string[] { 
                            r.Item.EMPLOYEE_ID, 
                            r.Item.STEP_EMPLOYEE_ID, 
                            r.Item.NEXT_EMPLOYEE_ID, 
                            r.Item.EMPLOYEE_ID_CHECK, 
                            r.Item.EMPLOYEE_ID_APPROVED,
                            r.Item.SUB_EMPLOYEE_ID,
                            r.Item.LIST_VIEW
                        }.ToUniqueString();
                    });
                }

                /* Chỉ lấy ra dòng bị sửa đổi trước khi Update để gửi tin nhắn Email */
                listWithdraw = models.ToUpserted();
                /* Update Đơn chế độ */
                int resultTime = await _repository.UpdateData(models, tran);
                /* Update lịch sử đơn */
                int resultHis = await _historyRepo.UpdateData(modelsHistory, tran);

                await _repository.CommitTransactionAsync(tran);
                if (resultTime > 0)
                {
                    if (UserContext.action != UserAction.WebImport)
                    {
                        await SendPushAsync(listWithdraw, modelsHistory.ToList(), m => new PushTemplate
                        {
                            FcmTemplate = "MSG_EMPLOYEE_LEAVE_WITHDRAW"
                        });
                    }
                }
                return new Result(0, TranslateSys(SysErrors.MsgSuccess),
                    listWithdraw.Select(x => new Dictionary<string, object>
                    {
                        ["PR_KEY"] = x.PR_KEY,
                        ["JOB_TRAN_STATUS_ID"] = x.JOB_TRAN_STATUS_ID,
                        ["NEXT_EMPLOYEE_ID"] = x.NEXT_EMPLOYEE_ID,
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
                await this.ActionLogging((_hasError ? ActionType.EDIT_ERR : ActionType.EDIT), listWithdraw, except);
            }
        }
        #endregion

        #region Người duyệt đơn xử lý đơn
        public async Task<Result> Approval(string[] ids, string note)
        {
            Exception? except = null;
            bool _hasError = false;
            var listApprove = new List<LeaveAboutModel>();

            ids = ids?.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToArray() ?? new string[] { };
            if (ids == null || ids.Length == 0)
                throw new Exception(SysErrors.IdsInvaid);

            if (string.IsNullOrWhiteSpace(UserContext.employeeId))
                throw new Exception(SysErrors.UserEmployeeInvalid);
            
            var models = await _about.GetModelApprovalAsync(ids);
            var Rows = models.ToEntries();
            if (models == null || models.Count == 0)
                throw new Exception(SysErrors.RowsNull);

            var modelsHistory = await _historyRepo.GetModelByJsonData(models.GetList());
            using DbTransaction tran = await _repository.BeginTransactionAsync();
            try
            {
                //await Rules<LeaveAboutModel>(new RuleContext<LeaveAboutModel, Hr_Employee_Leave_About>
                //{
                //    Request = listData,
                //    State = RowState.Modified
                //});
                /* Khởi tạo Lấy cache lần đầu */
                bool IsApprovedFromCancel = await JobTranCache.IsApprovedFromCancel(Dm_Job_Tran.EMPLOYEE_LEAVE);

                foreach (var r in Rows)
                {
                    bool hasApproveFromCancel = r.Item.JOB_TRAN_STATUS_ID == Job_Tran_Status_Const.CANCEL 
                        && JobTranCache.GetSetting(r.Item.JOB_TRAN_ID).IsApprovedFromCancel;
                    bool isValidStatus = r.Item.JOB_TRAN_STATUS_ID is Job_Tran_Status_Const.CHECK or Job_Tran_Status_Const.CHECKED;

                    if (!isValidStatus && !hasApproveFromCancel)
                    {
                        /* không đổi => loại khỏi update */
                        r.SetUnchanged();
                        continue;
                    }
                    bool isApprove = r.Item.TryApprovalStep(UserContext.employeeId, step =>
                    {
                        r.Set("DATE_MODIFILE", DateTime.Now);
                        r.Set("ACP_EMPLOYEE_ID", UserContext.employeeId);
                        r.Set("RQ_DAY_START", r.Item.ACP_DAY_START);
                        r.Set("RQ_END_START", r.Item.ACP_DAY_END);
                    });
                    if (!isApprove)
                    {
                        r.SetUnchanged();
                        continue;
                    }

                    r.SetModified();
                    modelsHistory.AddApprove(r.Item, x =>
                    {
                        //x.TYPE_PLAN = "0";
                        if (r.Item.LEAVE_TYPE == nameof(UserAction.WebImport))
                        {
                            r.Set("LEAVE_TYPE", r.Item.LEAVE_TYPE);
                            x.TYPE_PLAN = r.Item.LEAVE_TYPE;
                        }
                        x.JOB_COMMENT = note;
                        x.EMPLOYEE_ID_ASSIGN_LIST = new string[] { 
                            r.Item.EMPLOYEE_ID, 
                            r.Item.STEP_EMPLOYEE_ID, 
                            r.Item.NEXT_EMPLOYEE_ID, 
                            r.Item.EMPLOYEE_ID_CHECK, 
                            r.Item.EMPLOYEE_ID_APPROVED,
                            r.Item.SUB_EMPLOYEE_ID,
                            r.Item.LIST_VIEW,
                        }.ToUniqueString();
                    });
                }
                
                /* Nếu không có đơn nào sửa đổi => không có quyền duyệt đơn.  */
                if(!Rows.Any(x => x.State == RowState.Modified))
                {
                    throw new Exception(SysErrors.HasNoPerApproval);
                }
                /* Đơn Modified: là đơn có quyền duyệt.      | => Ngầm duyệt đơn này.
                 * Đơn Unchange: là đơn không có quyền duyệt | => Ngầm bỏ qua đơn này
                 */

                /* Update bảng Leave */
                int rsLeave = await _leaveService.ApproveLeave(models, tran);

                /* Chỉ lấy ra dòng bị sửa đổi trước khi Update để gửi tin nhắn Email */
                listApprove = models.ToUpserted();
                /* Update bảng About */
                int resultTime = await _repository.UpdateData(models, tran);

                /* Update bảng Job_Transaction */
                int resultHis = await _historyRepo.UpdateData(modelsHistory, tran);

                await _repository.CommitTransactionAsync(tran);

                if (resultTime > 0)
                {
                    if (UserContext.action != UserAction.WebImport)
                    {
                        await SendPushAsync(listApprove, modelsHistory.ToList(), m =>
                        {
                            if (m.JOB_TRAN_STATUS_ID == Job_Tran_Status_Const.APPROVED)
                                return new PushTemplate { FcmTemplate = "MSG_EMPLOYEE_LEAVE_APPROVED" };
                            else if (m.JOB_TRAN_STATUS_ID == Job_Tran_Status_Const.CHECKED)
                                return new PushTemplate { FcmTemplate = "MSG_EMPLOYEE_LEAVE_CHECKED" };
                            else 
                                return new PushTemplate();
                        });
                    }
                }
                return new Result(0, TranslateSys(SysErrors.MsgSuccess),
                    listApprove.Select(x => new Dictionary<string, object>
                    {
                        ["PR_KEY"] = x.PR_KEY,
                        ["JOB_TRAN_STATUS_ID"] = x.JOB_TRAN_STATUS_ID,
                        ["NEXT_EMPLOYEE_ID"] = x.NEXT_EMPLOYEE_ID,
                        ["NEXT_EMPLOYEE_NAME"] = x.NEXT_EMPLOYEE_NAME,
                        ["STEP_EMPLOYEE_ID"] = x.STEP_EMPLOYEE_ID,
                        ["STEP_EMPLOYEE_NAME"] = x.STEP_EMPLOYEE_NAME,
                        ["EMPLOYEE_ID_APPROVED"] = x.EMPLOYEE_ID_APPROVED,
                        ["EMPLOYEE_ID_APPROVED_NAME"] = x.EMPLOYEE_ID_APPROVED_NAME,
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
                await this.ActionLogging((_hasError ? ActionType.EDIT_ERR : ActionType.EDIT), listApprove, except);
            }
        }

        public async Task<Result> Cancel(string[] ids, string note)
        {
            Exception? except = null;
            bool _hasError = false;
            var listCancel = new List<LeaveAboutModel>();

            ids = ids?.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToArray() ?? new string[] { };
            if (ids == null || ids.Length == 0)
                throw new Exception(SysErrors.IdsInvaid);

            if (string.IsNullOrWhiteSpace(UserContext.employeeId))
                throw new Exception(SysErrors.UserEmployeeInvalid);

            var models = await _about.GetModelApprovalAsync(ids);
            var Rows = models.ToEntries();
            if (models == null || models.Count == 0)
                throw new Exception(SysErrors.RowsNull);

            var modelsHistory = await _historyRepo.GetModelByJsonData(models.GetList());

            using DbTransaction tran = await _repository.BeginTransactionAsync();
            try
            {
                /* Khởi tạo Lấy cache lần đầu */
                bool IsCancelFromApproved = await JobTranCache.IsCancelFromApproved(Dm_Job_Tran.EMPLOYEE_LEAVE);
                foreach (var r in Rows)
                {
                    bool hasCancelFromApproved = r.Item.JOB_TRAN_STATUS_ID == Job_Tran_Status_Const.APPROVED
                        && JobTranCache.GetSetting(r.Item.JOB_TRAN_ID).IsCancelFromApproved;
                    bool isValidStatus = r.Item.JOB_TRAN_STATUS_ID is Job_Tran_Status_Const.CHECK or Job_Tran_Status_Const.CHECKED;

                    if (!isValidStatus && !hasCancelFromApproved)
                    {
                        /* không đổi => loại khỏi update */
                        r.SetUnchanged();
                        continue;
                    }
                    bool isApprove = r.Item.TryCancelStep(UserContext.employeeId, step =>
                    {
                        r.Set("DATE_MODIFILE", DateTime.Now);
                        r.Set("ACP_EMPLOYEE_ID", UserContext.employeeId);
                        r.Set("RQ_DAY_START", r.Item.ACP_DAY_START);
                        r.Set("RQ_END_START", r.Item.ACP_DAY_END);
                    });
                    if (!isApprove)
                    {
                        r.SetUnchanged();
                        continue;
                    }

                    r.SetModified();
                    modelsHistory.AddCancel(r.Item, x =>
                    {
                        //x.TYPE_PLAN = "0";
                        if (r.Item.LEAVE_TYPE == nameof(UserAction.WebImport))
                        {
                            r.Set("LEAVE_TYPE", r.Item.LEAVE_TYPE);
                            x.TYPE_PLAN = r.Item.LEAVE_TYPE;
                        }
                        x.JOB_COMMENT = note;
                        x.EMPLOYEE_ID_ASSIGN_LIST = new string[] {
                            r.Item.EMPLOYEE_ID,
                            r.Item.STEP_EMPLOYEE_ID,
                            r.Item.NEXT_EMPLOYEE_ID,
                            r.Item.EMPLOYEE_ID_CHECK,
                            r.Item.EMPLOYEE_ID_APPROVED,
                            r.Item.SUB_EMPLOYEE_ID,
                            r.Item.LIST_VIEW,
                        }.ToUniqueString();
                    });
                }
                
                /* Nếu không có đơn nào sửa đổi => không có quyền duyệt đơn.  */
                if (!Rows.Any(x => x.State == RowState.Modified))
                {
                    throw new Exception(SysErrors.HasNoPerCancel);
                }
                /* Đơn Modified: là đơn có quyền duyệt.      | => Ngầm duyệt đơn này.
                 * Đơn Unchange: là đơn không có quyền duyệt | => Ngầm bỏ qua đơn này
                 */

                /* Update bảng Leave */
                int rsLeave = await _leaveService.CancelLeave(models, tran);

                /* Chỉ lấy ra dòng bị sửa đổi trước khi Update để gửi tin nhắn Email */
                listCancel = models.ToUpserted();
                /* Update bảng About */
                int resultTime = await _repository.UpdateData(models, tran);

                /* Update bảng Job_Transaction */
                int resultHis = await _historyRepo.UpdateData(modelsHistory, tran);

                await _repository.CommitTransactionAsync(tran);

                if (resultTime > 0)
                {
                    if (UserContext.action != UserAction.WebImport)
                    {
                        await SendPushAsync(listCancel, modelsHistory.ToList(), m =>
                        {
                            if (m.JOB_TRAN_STATUS_ID == Job_Tran_Status_Const.CANCEL)
                                return new PushTemplate { FcmTemplate = "MSG_EMPLOYEE_LEAVE_CANCEL" };
                            else
                                return new PushTemplate();
                        });
                    }
                }
                return new Result(0, TranslateSys(SysErrors.MsgSuccess),
                    listCancel.Select(x => new Dictionary<string, object>
                    {
                        ["PR_KEY"] = x.PR_KEY,
                        ["JOB_TRAN_STATUS_ID"] = x.JOB_TRAN_STATUS_ID,
                        ["NEXT_EMPLOYEE_ID"] = x.NEXT_EMPLOYEE_ID,
                        ["NEXT_EMPLOYEE_NAME"] = x.NEXT_EMPLOYEE_NAME,
                        ["STEP_EMPLOYEE_ID"] = x.STEP_EMPLOYEE_ID,
                        ["STEP_EMPLOYEE_NAME"] = x.STEP_EMPLOYEE_NAME,
                        ["EMPLOYEE_ID_APPROVED"] = x.EMPLOYEE_ID_APPROVED,
                        ["EMPLOYEE_ID_APPROVED_NAME"] = x.EMPLOYEE_ID_APPROVED_NAME,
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
                await this.ActionLogging((_hasError ? ActionType.EDIT_ERR : ActionType.EDIT), listCancel, except);
            }
        }
        #endregion
    }
}
