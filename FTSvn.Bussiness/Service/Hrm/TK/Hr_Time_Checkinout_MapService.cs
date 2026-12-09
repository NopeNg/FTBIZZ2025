using FTSvn.Bussiness.Cache;
using FTSvn.Bussiness.Fms;
using FTSvn.Bussiness.Service.JobTran;
using FTSvn.Data.Entities.Hrm.TK;
using FTSvn.Data.Entities.Incosaf;
using FTSvn.Data.Entities.JobTran;
using FTSvn.Data.Repositories.Hrm.Hr;
using FTSvn.Data.Repositories.Hrm.TK;
using FTSvn.Data.Repositories.JobTran;
using Main;
using Main.Dtos;
using Main.Extensions;
using Main.Interfaces;
using Main.Utilities;
using Mapster;
using MapsterMapper;
using Newtonsoft.Json;
using Share.Auth;
using Share.Constants;
using Share.Extensions;
using Share.Hrm.DM;
using Share.Hrm.Leave;
using Share.Hrm.TK;
using Share.Incosaf;
using Share.JobTran;
using Share.Utilities;
using System.Data;
using System.Data.Common;
using System.Reflection;
using static System.Net.WebRequestMethods;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FTSvn.Bussiness.Service.Hrm.TK
{
    public class Hr_Time_Checkinout_MapService : Service<Hr_Time_Checkinout_Map>, IHr_Time_Checkinout_MapService
    {
        private readonly FmsClient _fmsClient;
        private readonly IHr_Time_Checkinout_MapRepository _repo;
        private readonly IHr_Employee_Info_ViewRepository _repoEView;
        private readonly IJT_FrKey_StepService _jt_FrStep;
        private readonly IJob_TransactionRepository _historyRepo;
        private bool IsAddUserInfo = true;
        private readonly int sysDayStart;
        private readonly int sysMonthStart;
        private readonly int isFixEnd;
        public Hr_Time_Checkinout_MapService(IHr_Time_Checkinout_MapRepository repo, IMapper mapper,
            IHr_Employee_Info_ViewRepository repoEView,
            IJT_FrKey_StepService jt_FrStep,
            IJob_TransactionRepository historyRepo,
            FmsClient fmsClient)
            : base(repo, mapper)
        {
            _repo = repo;
            _repoEView = repoEView;
            _fmsClient = fmsClient;
            _jt_FrStep = jt_FrStep;
            _historyRepo = historyRepo;
            sysDayStart = _systemVar.list.GetValue<int>("DAY_START_PERIOD_PR", 1);
            sysMonthStart = _systemVar.list.GetValue<int>("MONTH_START_PERIOD_PR", 1);
            isFixEnd = _systemVar.list.GetValue<int>("IS_PR_FIXDAYEND", 0);
        }

        public async Task<List<Dm_Reason_Err_TimesheetModel>> GetReasonErrAsync()
            => await _repo.GetReasonErr();

        public override TView NewRow<TView>(TView data)
        {
            string mStatus_defaul = _systemVar.list.GetValue<string>("HR_EMPLOYEE_LEAVE_STATUS", Hr_Employee_Leave_Status.Wait);
            var item = base.NewRow<TView>(data);
            if (item is HrTimeCheckinoutMapModel m)
            {
                m.PR_KEY = Guid.CreateVersion7();
                m.DATE_CHECK = DateTime.Today;
                m.TIME_CHECK = DateTime.Now;
                m.TIM_CHECK_FULL = DateTime.Now;
                m.DATE_CREATE = DateTime.Now;
                m.DATE_MODIFILE = DateTime.Now;
                m.STEP_ID = 0;
                m.JOB_TRAN_STATUS_ID = Job_Tran_Status_Const.DRAFT;
                m.JOB_TRAN_ID = Dm_Job_Tran.CHECK_IN_OUT_MAP;
                m.YEAR_PERIOD = Functions.PeriodYear(m.DATE_CHECK, sysDayStart, sysMonthStart, isFixEnd);
                m.MONTH_PERIOD = Functions.PeriodMonth(m.DATE_CHECK, sysDayStart, sysMonthStart, isFixEnd);
            }
            return item;
        }
        public async Task<List<HrTimeCheckinoutMapModel>> NewRows(List<HrTimeCheckinoutMapModel> listData)
        {
            var rows = base.NewRows(listData, data =>
            {
                return this.NewRow(data);
            });
            /* Gán thông tin nhân viên */
            await _repoEView.SetHrInfo(rows, (r, emp) =>
            {
                if (r is HrTimeCheckinoutMapModel m)
                {
                    m.EMPLOYEE_NAME = emp.EMPLOYEE_NAME;
                    m.PR_ORGANIZATION_ID = emp.PR_ORGANIZATION_ID;
                    m.PR_ORGANIZATION_NAME = emp.PR_ORGANIZATION_NAME;
                    m.POSITION_ID = emp.POSITION_ID;
                    m.POSITION_NAME = emp.POSITION_NAME;
                }
            });
            /* Gán quy trình duyệt */
            if (await JobTranCache.IsUserJTBranch(Dm_Job_Tran.CHECK_IN_OUT_MAP))
            {
                await this.GetStepsAsync(_jt_FrStep, rows, (r, s) => {
                    if (r is HrTimeCheckinoutMapModel m)
                    {
                        m.STEP_ID = 0;
                        m.FR_KEY_STEP = s.FrKeyStep;
                        m.EMPLOYEE_ID_CHECK = s.employeeIdCheck;
                        m.EMPLOYEE_ID_CHECK_NAME = s.employeeNameCheck;
                        m.APPROVED_EMPLOYEE_ID = s.employeeIdApproved;
                        m.EMPLOYEE_ID_APPROVED_NAME = s.employeeNameApproved;
                        m.NEXT_EMPLOYEE_ID = s.nextEmployeeId;
                        m.NEXT_EMPLOYEE_NAME = s.nextEmployeeName;
                        m.LIST_VIEW = s.listView;
                        m.LIST_STEP = s.listStep;
                    }

                });
            }
            return rows;
        }

        //public override async Task<TView> NewRow<TView>(Dictionary<string, object>? data = null)
        //{
        //    bool isOnline = data!.GetValue<bool>("IS_ONLINE");
        //    string checkType = data!.GetValue<string>("CHECK_TYPE");
        //    string employee_id = data!.GetValue<string>("EMPLOYEE_ID");
        //    string employee_id_reg = data!.GetValue<string>("EMPLOYEE_ID_REG");

        //    HrTimeCheckinoutMapModel row = new()
        //    {
        //        PR_KEY = Guid.CreateVersion7(),
        //        IS_ONLINE = isOnline,
        //        CHECK_TYPE = checkType,
        //        DATE_CHECK = DateTime.Today,
        //        TIME_CHECK = DateTime.Now,
        //        EMPLOYEE_ID = employee_id,
        //        EMPLOYEE_ID_REG = employee_id_reg,
        //        JOB_TRAN_ID = Dm_Job_Tran.CHECK_IN_OUT_MAP,
        //        JOB_TRAN_STATUS_ID = Job_Tran_Status_Const.DRAFT,
        //    };
        //    if (IsAddUserInfo && !string.IsNullOrWhiteSpace(employee_id))
        //    {
        //       await _repoEView.SetHrInfo(row, (r, emp) =>
        //        {
        //            r.EMPLOYEE_NAME = emp.EMPLOYEE_NAME;
        //            r.PR_ORGANIZATION_ID = emp.PR_ORGANIZATION_ID;
        //            r.PR_ORGANIZATION_NAME = emp.PR_ORGANIZATION_NAME;
        //            r.POSITION_ID = emp.POSITION_ID;
        //            r.POSITION_NAME = emp.POSITION_NAME;
        //        });
        //    }
        //    return await Task.FromResult(row.Adapt<TView>());
        //}
        //public override async Task<List<TView>> NewRows<TView>(List<Dictionary<string, object>> listData, bool useNewRow = true)
        //{
        //    IsAddUserInfo = false;
        //    var rows = await base.NewRows<TView>(listData, useNewRow);
        //    try
        //    {
        //        await _repoEView.SetHrInfo<TView>(rows, (r, emp) =>
        //        {
        //            if (r is HrTimeCheckinoutMapModel m)
        //            {
        //                m.EMPLOYEE_NAME = emp.EMPLOYEE_NAME;
        //                m.PR_ORGANIZATION_ID = emp.PR_ORGANIZATION_ID;
        //                m.PR_ORGANIZATION_NAME = emp.PR_ORGANIZATION_NAME;
        //                m.POSITION_ID = emp.POSITION_ID;
        //                m.POSITION_NAME = emp.POSITION_NAME;
        //            }
        //        });
        //        if (await JobTranCache.IsUserJTBranch(Dm_Job_Tran.CHECK_IN_OUT_MAP))
        //        {
        //            await this.GetStepsAsync(_jt_FrStep, rows, (r, s) => {
        //                if (r is HrTimeCheckinoutMapModel m)
        //                {
        //                    m.STEP_ID = 0;
        //                    m.FR_KEY_STEP = s.FrKeyStep;
        //                    m.EMPLOYEE_ID_CHECK = s.employeeIdCheck;
        //                    m.EMPLOYEE_ID_CHECK_NAME = s.employeeNameCheck;
        //                    m.APPROVED_EMPLOYEE_ID = s.employeeIdApproved;
        //                    m.EMPLOYEE_ID_APPROVED_NAME = s.employeeNameApproved;
        //                    m.NEXT_EMPLOYEE_ID = s.nextEmployeeId;
        //                    m.NEXT_EMPLOYEE_NAME = s.nextEmployeeName;
        //                    m.LIST_VIEW = s.listView;
        //                    m.LIST_STEP = s.listStep;
        //                }
                            
        //            });
        //        }
        //    }
        //    finally
        //    {
        //        IsAddUserInfo = true;
        //    }
        //    return rows;
        //}

        public override async Task<TView> ResetStep<TView>(TView row)
        {
            if (row != null)
            {
                if (row is HrTimeCheckinoutMapModel item)
                {
                    item.YEAR_PERIOD = Functions.PeriodYear(item.DATE_CHECK, sysDayStart, sysMonthStart, isFixEnd);
                    item.MONTH_PERIOD = Functions.PeriodMonth(item.DATE_CHECK, sysDayStart, sysMonthStart, isFixEnd);
                    List<HrTimeCheckinoutMapModel> rows = [item];

                    await this.GetStepsAsync(_jt_FrStep, rows, (r, s) =>
                    {
                        r.STEP_ID = 0;
                        r.FR_KEY_STEP = s.FrKeyStep;
                        r.EMPLOYEE_ID_CHECK = s.employeeIdCheck;
                        r.EMPLOYEE_ID_CHECK_NAME = s.employeeNameCheck;
                        r.APPROVED_EMPLOYEE_ID = s.employeeIdApproved;
                        r.EMPLOYEE_ID_APPROVED_NAME = s.employeeNameApproved;
                        r.NEXT_EMPLOYEE_ID = s.nextEmployeeId;
                        r.NEXT_EMPLOYEE_NAME = s.nextEmployeeName;
                        r.LIST_VIEW = s.listView;
                        r.LIST_STEP = s.listStep;
                    });
                }
            }
            return row ?? new TView();
        }

        public async Task<PageView<TView>> GetMobilePaging<TView>(GridRequest request) where TView : class, new()
        {
            PageView<TView> pageEntity = await _repo.GetMobilePagingAsync<TView>(request);
            return pageEntity;
        }

        /// <summary>
        /// Hàm check điều kiện 3 trong 1.
        /// 1. Check số lượng đơn BS/Ngày.
        /// 2. Check số lượng đơn BS/Tháng.
        /// 3. Check trùng thời gian TIME_CHECK 2 loại đơn: chấm công và Bổ sung
        /// </summary>
        /// <param name="jsonData"></param>
        /// <returns></returns>
        private async Task<Dictionary<Guid, ErrorInfo>> ValidateTimeCheckInOut(object jsonData)
        {
            string jsonInput = JsonConvert.SerializeObject(jsonData, new Newtonsoft.Json.JsonSerializerSettings
            {
                ContractResolver = new Newtonsoft.Json.Serialization.DefaultContractResolver() // Giữ nguyên tên gốc
            });
            var errordata = await _repo.Usp_ValidateTimeCheckInOut_All(jsonInput);
            if(errordata.Count > 0)
            {
                // 1. Chỉ lấy các mã lỗi không trùng lặp (Distinct) để dịch đúng 1 lần duy nhất cho mỗi loại lỗi
                var translatedDict = errordata
                    .Select(x => x.ERROR)
                    .Distinct()
                    .ToDictionary(err => err, err => TranslateSys(err, err));
                foreach (var r in errordata)
                {
                    if (translatedDict.TryGetValue(r.ERROR, out var msg))
                    {
                        r.ERROR_MSG = msg;
                    }
                }
                return errordata.ToDictionary(
                    x => x.PR_KEY,
                    x => new ErrorInfo { errorId = x.ERROR, errorMsg = x.ERROR_MSG }
                );
            }
            return new Dictionary<Guid, ErrorInfo>();
        }

        /// <summary>
        /// Chấm công online cho phép khai phút bù giờ trước 1 khoảng thời gian trong ngày, vượt quá sẽ báo lỗi
        /// </summary>
        /// <param name="timein_Adj">trả ra thời gian khóa</param>
        /// <returns></returns>
        private (bool result, DateTime timein_Adj) checkinADJ(HrTimeCheckinoutMapModel m)
        {
            bool Result = true;
            DateTime Timein_Adj = default; // Trả ra thời gian khóa
            if (m.ADJ_MINUTE != 0 && m.IS_ONLINE)
            {
                try
                {
                    int hour = 0;
                    int minute = 0;
                    string LOCK_IN_ADJ = _systemVar.list.GetValue<string>("LOCK_CHECK_IN_ADJ", string.Empty);
                    if (string.IsNullOrWhiteSpace(LOCK_IN_ADJ))
                    {
                        Result = true;
                        Timein_Adj = default;
                    }
                    else
                    {
                        string[] time = LOCK_IN_ADJ.Split(':');
                        if (time.Length > 1)
                        {
                            hour = Convert.ToInt32(time[0]);
                            minute = Convert.ToInt32(time[1]);
                        }
                        else if (time.Length > 0)
                        {
                            hour = Convert.ToInt32(time[0]);
                        }
                        DateTime timein = DateTime.Now;
                        DateTime timeinAdj = new DateTime(timein.Year, timein.Month, timein.Day, hour, minute, 0);
                        if (timein > timeinAdj)
                        {
                            Result = false;
                        }
                        Timein_Adj = timeinAdj;
                    }

                }
                catch (Exception)
                {
                    Result = true;
                    Timein_Adj = default;
                }
            }
            else
            {
                Result = true;
                Timein_Adj = default;
            }
            return (Result, Timein_Adj);
        }

        protected override async Task Rules<TModel>(IRuleContext context)
        {
            if (context is RuleContext<HrTimeCheckinoutMapModel, Hr_Time_Checkinout_Map> ctx)
            {
                var request = ctx.Request;  // List<HrTimeCheckinoutMapModel>
                var entities = ctx.Entities; // List<TEntity>
                var entityDict = ctx.EntityDict;
                var state = ctx.State;       // RowState

                var jsonData = request.Select(m => new
                 {
                     m.PR_KEY,
                     m.EMPLOYEE_ID,
                     m.IS_ONLINE,
                     m.CHECK_TYPE,
                     DATE_CHECK = m.DATE_CHECK.ToString("yyyy-MM-dd"),
                     TIME_CHECK = m.TIME_CHECK.ToString("yyyy-MM-dd HH:mm:ss"),
                     m.YEAR_PERIOD,
                     m.MONTH_PERIOD,
                     m.JOB_TRAN_STATUS_ID,
                     RowState = state.ToString()
                 }).ToList();

                // Hàm check điều kiện 3 trong 1.
                // 1. Check số lượng đơn BS/Ngày.
                // 2. Check số lượng đơn BS/Tháng.
                // 3. Check trùng thời gian TIME_CHECK 2 loại đơn: chấm công và Bổ sung
                var errorValidate = await ValidateTimeCheckInOut(jsonData);
                if (errorValidate.Count > 0)
                {
                    var firstError = errorValidate.First().Value;
                    throw new Exception(firstError.errorMsg).AppendErrors(errorValidate);
                }
                int RegBackDate = _systemVar.list.GetValue<int>("REG_BACK_DATE_CHECK_INOUT_MAP", 0);
                int AddHourIn = _systemVar.list.GetValue<int>("CHECK_EDIT_IN", 0);
                int AddHourOut = _systemVar.list.GetValue<int>("CHECK_EDIT_OUT", 0);
                int IsLockTK = _systemVar.list.GetValue<int>("BLOCK_CREATE_WHEN_PERIOD_LOCKED", 0); /* Khóa kỳ công */

                foreach (var item in request)
                {
                    var entity = entityDict.GetValueOrDefault(item.PR_KEY.ToString());

                    if (state is RowState.Added or RowState.Modified)
                    {
                        if (item is HrTimeCheckinoutMapModel m)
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
                            if (string.IsNullOrWhiteSpace(m.APPROVED_EMPLOYEE_ID))
                            {
                                throw new Exception(TranslateSys("MSG_APPROVER_INVAID", "Người duyệt chưa được xác định"));
                            }
                            if (m.TIME_CHECK.Year <= 1970)
                            {
                                throw new Exception(TranslateSys("MSG_TIME_CHECK_INVAID", "Giờ chấm chưa được xác định"));
                            }
                            if (state is RowState.Added)
                            {
                                var rs = checkinADJ(m);
                                if (!rs.result)
                                {
                                    Exception adjex = new Exception("MSG_LOCK_CHECK_IN_ADJ");
                                    adjex.Data.Add("LOCK_ADJ", rs.timein_Adj.ToString("HH:mm"));
                                    throw adjex;
                                }
                            }
                            else if(state is RowState.Modified)
                            {
                                if (m.IS_ONLINE)
                                {
                                    throw new Exception(SysErrors.GpsUpdateNotAllowed);
                                }
                                else
                                {
                                    if (entity != null && entity.JOB_TRAN_STATUS_ID != Job_Tran_Status_Const.DRAFT && entity.JOB_TRAN_STATUS_ID != Job_Tran_Status_Const.WITHDRAW)
                                    {
                                        throw new Exception(TranslateSys(SysErrors.InvalidStatusForUpdate) + ":" + entity.JOB_TRAN_STATUS_ID);
                                    }
                                }
                            }
                            if (UserContext.platformApi is PlatformApi.Mobile or PlatformApi.Web or PlatformApi.Api)
                            {
                                if (!m.IS_ONLINE)
                                {
                                    /* Kiểm tra đơn BS được phép đăng ký về quá khứ */
                                    if (RegBackDate != 0)
                                    {
                                        DateTime RegbackTime = DateTime.Today.AddDays(-RegBackDate);
                                        if (RegbackTime > m.DATE_CHECK)
                                        {
                                            throw new Exception(TranslateSys("MSG_REG_BACK_DATE_VIOLATE", "Vi phạm số ngày được phép đăng ký về quá khứ"));
                                        }
                                    }
                                    /* Kiểm tra thời điểm được phép đăng ký BS */
                                    int AddHour = 0;
                                    if (m.CHECK_TYPE == "in")
                                    {
                                        AddHour = AddHourIn;
                                    }
                                    else if (m.CHECK_TYPE == "out")
                                    {
                                        AddHour = AddHourOut;
                                    }

                                    if (AddHour != 0)
                                    {
                                        DateTime time_check = m.TIM_CHECK_FULL;
                                        if (time_check.AddHours(AddHour) <= DateTime.Now)
                                        {
                                            throw new Exception(TranslateSys("MSG_CHECK_EDIT_INOUT", "Vi phạm thời gian được phép đăng ký"));
                                        }
                                    }
                                }

                                /* IsLockTK == 1 :Bật tính năng khóa kỳ công thì không cho tạo đơn */
                                if (IsLockTK == 1)
                                {
                                    /* Chưa bốc tính năng từ bản cũ sang. Viết tại đây */

                                }

                            }

                        }

                    }
                    else if (state is RowState.Deleted)
                    {
                        if (item is HrTimeCheckinoutMapModel m)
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
                List<Job_TransactionModel> historys = new();
                await Rules<TCreate>(new RuleContext<TCreate, Hr_Time_Checkinout_Map>
                { 
                    Request = request, 
                    State = RowState.Added 
                });

                foreach (var req in request)
                {
                    if (req is HrTimeCheckinoutMapModel m)
                    {
                        if (m.CHECK_TYPE == "in")
                            m.TIM_CHECK_FULL = m.TIME_CHECK.AddMinutes(-Convert.ToDouble(m.ADJ_MINUTE));
                        else if (m.CHECK_TYPE == "out")
                            m.TIM_CHECK_FULL = m.TIME_CHECK.AddMinutes(Convert.ToDouble(m.ADJ_MINUTE));
                        else
                            m.TIM_CHECK_FULL = m.TIME_CHECK;

                        /* Chấm công thì không cho phép tạo nháp */
                        if (m.IS_ONLINE && m.JOB_TRAN_STATUS_ID == Job_Tran_Status_Const.DRAFT)
                        {
                            m.JOB_TRAN_STATUS_ID = Job_Tran_Status_Const.CHECK;
                        }
                        /* Đơn bổ sung nháp thì không cần lịch sử */
                        if (m.JOB_TRAN_STATUS_ID != Job_Tran_Status_Const.DRAFT)
                        {
                            historys.AddSubmit(m, x => {
                                x.JOB_COMMENT = m.CHECK_COMMENT;
                                x.EMPLOYEE_ID_ASSIGN_LIST = new string[] { m.EMPLOYEE_ID, m.STEP_EMPLOYEE_ID, m.NEXT_EMPLOYEE_ID, m.EMPLOYEE_ID_CHECK, m.APPROVED_EMPLOYEE_ID }.ToUniqueString();
                            });
                        }
                    }
                }

                var entities = _mapper.Map<List<Hr_Time_Checkinout_Map>>(request);
                if (entities == null || entities.Count == 0)
                    throw new Exception("MSG_ENTITY_NULL");

                /* Đơn bổ sung nháp thì không cần lịch sử vẫn cho phép Count: 0 */
                var entitiesTrans = _mapper.Map<List<Job_Transaction>>(historys);

                int result = await _repository.Insert(entities, tran);

                if(entitiesTrans != null && entitiesTrans.Count > 0)
                {
                    int resultTran = await _historyRepo.Insert(entitiesTrans, tran);
                }
                
                /* Commit & Gửi thông báo */
                await _repository.CommitTransactionAsync(tran);
                {
                    var timechecks = request.Adapt<List<HrTimeCheckinoutMapModel>>();
                    await SendPushAsync(timechecks, historys, m => new PushTemplate
                    {
                        FcmTemplate = "MSG_CHECK_IN_OUT_MAP_CHECK"
                    });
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
            //string listprkey = string.Join(",", cleanIds);
            var listData = await _repository.GetByIdlist<HrTimeCheckinoutMapModel>(cleanIds);
            if (listData == null || listData.Count == 0)
            {
                throw new Exception(SysErrors.RowsNull);
            }
            cleanIds = listData.Where(x => x.PR_KEY != Guid.Empty)
                .Select(x => x.PR_KEY!.ToString()!)
                .ToArray() ?? Array.Empty<string>();

            await Rules<HrTimeCheckinoutMapModel>(new RuleContext<HrTimeCheckinoutMapModel, Hr_Time_Checkinout_Map>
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

        #region Nhân Gửi đơn hoặc Rút đơn
        public async Task<Result> Submit(string[] ids, string note)
        {
            Exception? except = null;
            bool _hasError = false;
            var listSubmit = new List<HrTimeCheckinoutMapModel>();

            ids = ids?.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToArray() ?? new string[] { };
            if (ids == null || ids.Length == 0)
                throw new Exception(SysErrors.IdsInvaid);

            if(string.IsNullOrWhiteSpace(UserContext.employeeId))
                throw new Exception(SysErrors.UserEmployeeInvalid);

            var models = await _repository.GetModelByIdlist<HrTimeCheckinoutMapModel>(ids);
            if (models == null || models.Count == 0)
                throw new Exception(SysErrors.RowsNull);

            var Rows = models.ToEntries();
            bool hasNoPerSubmit = Rows.Any(x => x.Item.IS_ONLINE || 
                (x.Item.EMPLOYEE_ID != UserContext.employeeId && x.Item.EMPLOYEE_ID_REG != UserContext.employeeId) ||
                (x.Item.JOB_TRAN_STATUS_ID is not (null or "" or Job_Tran_Status_Const.DRAFT or Job_Tran_Status_Const.WITHDRAW))
            );
            if (hasNoPerSubmit)
            {
                string errorId = SysErrors.HasNoPerSubmit;
                string errorMsg = TranslateSys(SysErrors.HasNoPerSubmit);
                var errorDict = Rows
                    .Where(x => x.Item.IS_ONLINE ||
                        (x.Item.EMPLOYEE_ID != UserContext.employeeId && x.Item.EMPLOYEE_ID_REG != UserContext.employeeId) ||
                        (x.Item.JOB_TRAN_STATUS_ID is not (null or "" or Job_Tran_Status_Const.DRAFT or Job_Tran_Status_Const.WITHDRAW))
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
                await Rules<HrTimeCheckinoutMapModel>(new RuleContext<HrTimeCheckinoutMapModel, Hr_Time_Checkinout_Map>
                {
                    Request = listData,
                    State = RowState.Modified
                });

                foreach (var r in Rows)
                {
                    r.Set("JOB_TRAN_STATUS_ID", Job_Tran_Status_Const.CHECK);
                    r.Set("STEP_ID", 0);
                    r.Set("STEP_EMPLOYEE_ID", string.Empty);
                    if (r.Item.CHECK_TYPE != nameof(UserAction.WebImport) && UserContext.action == UserAction.WebImport)
                    {
                        r.Set("CHECK_TYPE", nameof(UserAction.WebImport));
                    }
                    r.Set("NEXT_EMPLOYEE_NAME", EmployeeViewCache.GetName(r.Item.NEXT_EMPLOYEE_NAME));
                    r.Set("EMPLOYEE_ID_CHECK_NAME", EmployeeViewCache.GetName(r.Item.EMPLOYEE_ID_CHECK_NAME));
                    r.Set("EMPLOYEE_ID_APPROVED_NAME", EmployeeViewCache.GetName(r.Item.APPROVED_EMPLOYEE_ID));

                    historyModels.AddSubmit(r.Item, x => {
                        x.JOB_COMMENT = r.Item.CHECK_COMMENT;
                        x.EMPLOYEE_ID_ASSIGN_LIST = new string[] { 
                            r.Item.EMPLOYEE_ID,
                            r.Item.STEP_EMPLOYEE_ID,
                            r.Item.NEXT_EMPLOYEE_ID, 
                            r.Item.EMPLOYEE_ID_CHECK, 
                            r.Item.APPROVED_EMPLOYEE_ID,
                            r.Item.LIST_VIEW 
                        }.ToUniqueString();
                    });

                }

                /* Chỉ lấy ra dòng bị sửa đổi trước khi Update để gửi tin nhắn Email */
                listSubmit = models.ToUpserted();
                int resultTime = await _repository.UpdateData(models, tran);
                int resultHis = await _historyRepo.UpdateData(historyModels, tran);

                await _repository.CommitTransactionAsync(tran);
                if(resultTime > 0)
                {
                    await SendPushAsync(listSubmit, historyModels.ToList(), m => new PushTemplate
                    {
                        FcmTemplate = (UserContext.action == UserAction.WebImport) ? "MSG_CHECKINOUT_IMPORT_SUBMIT" : "MSG_CHECK_IN_OUT_MAP_CHECK"
                    });
                }
                return new Result(0,TranslateSys(SysErrors.MsgSuccess),
                    listSubmit.Select(x => new Dictionary<string, object>
                    {
                        ["PR_KEY"] = x.PR_KEY,
                        ["JOB_TRAN_STATUS_ID"] = x.JOB_TRAN_STATUS_ID,
                        ["NEXT_EMPLOYEE_ID"] = x.NEXT_EMPLOYEE_ID,
                        ["NEXT_EMPLOYEE_NAME"] = x.NEXT_EMPLOYEE_NAME,
                        ["STEP_EMPLOYEE_ID"] = x.STEP_EMPLOYEE_ID,
                        ["APPROVED_EMPLOYEE_ID"] = x.APPROVED_EMPLOYEE_ID,
                        ["EMPLOYEE_ID_APPROVED_NAME"] = x.EMPLOYEE_ID_APPROVED_NAME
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
        public async Task<Result> Withdraw(string[] ids, string note)
        {
            Exception? except = null;
            bool _hasError = false;
            var listWithdraw = new List<HrTimeCheckinoutMapModel>();

            ids = ids?.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToArray() ?? new string[] { };
            if (ids == null || ids.Length == 0)
                throw new Exception(SysErrors.IdsInvaid);

            if (string.IsNullOrWhiteSpace(UserContext.employeeId))
                throw new Exception(SysErrors.UserEmployeeInvalid);

            var models = await _repository.GetModelByIdlist<HrTimeCheckinoutMapModel>(ids);
            if (models == null || models.Count == 0)
                throw new Exception(SysErrors.RowsNull);

            var Rows = models.ToEntries();
            bool HasNoPerWithdraw = Rows.Any(x => x.Item.IS_ONLINE ||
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
                await Rules<HrTimeCheckinoutMapModel>(new RuleContext<HrTimeCheckinoutMapModel, Hr_Time_Checkinout_Map>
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
                    r.Set("NEXT_EMPLOYEE_NAME", EmployeeViewCache.GetName(r.Item.NEXT_EMPLOYEE_NAME));
                    r.Set("EMPLOYEE_ID_CHECK_NAME", EmployeeViewCache.GetName(r.Item.EMPLOYEE_ID_CHECK_NAME));
                    r.Set("EMPLOYEE_ID_APPROVED_NAME", EmployeeViewCache.GetName(r.Item.APPROVED_EMPLOYEE_ID));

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
                        if (r.Item.CHECK_TYPE == nameof(UserAction.WebImport))
                        {
                            x.TYPE_PLAN = r.Item.CHECK_TYPE;
                        }
                        x.JOB_COMMENT = note;
                        x.EMPLOYEE_ID_ASSIGN_LIST = new string[] {
                            r.Item.EMPLOYEE_ID,
                            r.Item.STEP_EMPLOYEE_ID, 
                            r.Item.NEXT_EMPLOYEE_ID, 
                            r.Item.EMPLOYEE_ID_CHECK, 
                            r.Item.APPROVED_EMPLOYEE_ID,
                            r.Item.LIST_VIEW
                        }.ToUniqueString();
                    });
                }

                /* Chỉ lấy ra dòng bị sửa đổi trước khi Update để gửi tin nhắn Email */
                listWithdraw = models.ToUpserted();
                int resultTime = await _repository.UpdateData(models, tran);

                /* Update */
                int resultHis = await _historyRepo.UpdateData(modelsHistory, tran);

                await _repository.CommitTransactionAsync(tran);
                if (resultTime > 0)
                {
                    if(UserContext.action != UserAction.WebImport)
                    {
                        await SendPushAsync(listWithdraw, modelsHistory.ToList(), m => new PushTemplate
                        {
                            FcmTemplate = "MSG_CHECK_IN_OUT_MAP_WITHDRAW"
                        });
                    }
                }
                return new Result(0, TranslateSys(SysErrors.MsgSuccess),
                    listWithdraw.Select(x => new Dictionary<string, object>
                    {
                        ["PR_KEY"] = x.PR_KEY,
                        ["JOB_TRAN_STATUS_ID"] = x.JOB_TRAN_STATUS_ID,
                        ["NEXT_EMPLOYEE_ID"] = x.NEXT_EMPLOYEE_ID,
                        ["NEXT_EMPLOYEE_NAME"] = x.NEXT_EMPLOYEE_NAME,
                        ["STEP_EMPLOYEE_ID"] = x.STEP_EMPLOYEE_ID,
                        ["APPROVED_EMPLOYEE_ID"] = x.APPROVED_EMPLOYEE_ID,
                        ["EMPLOYEE_ID_APPROVED_NAME"] = x.EMPLOYEE_ID_APPROVED_NAME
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
            var listApprove = new List<HrTimeCheckinoutMapModel>();

            ids = ids?.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToArray() ?? new string[] { };
            if (ids.Length == 0)
                throw new Exception(SysErrors.IdsInvaid);

            if (string.IsNullOrWhiteSpace(UserContext.employeeId))
                throw new Exception(SysErrors.UserEmployeeInvalid);

            var models = await _repo.GetModelApprovalAsync(ids);
            if (models == null || models.Count == 0)
                throw new Exception(SysErrors.RowsNull);
            var Rows = models.ToEntries();

            var modelsHistory = await _historyRepo.GetModelByJsonData(models.GetList());
            using DbTransaction tran = await _repository.BeginTransactionAsync();
            try
            {
                /* Khởi tạo Lấy cache lần đầu */
                bool IsApprovedFromCancel = await JobTranCache.IsApprovedFromCancel(Dm_Job_Tran.CHECK_IN_OUT_MAP);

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
                    });
                    if (!isApprove)
                    {
                        r.SetUnchanged();
                        continue;
                    }

                    r.SetModified();
                    modelsHistory.AddApprove(r.Item, x =>
                    {
                        if (r.Item.CHECK_TYPE == nameof(UserAction.WebImport))
                        {
                            x.TYPE_PLAN = r.Item.CHECK_TYPE;
                        }
                        x.EMPLOYEE_ID_APPROVED = r.Item.APPROVED_EMPLOYEE_ID;
                        if (string.IsNullOrWhiteSpace(x.EMPLOYEE_ID_ASSIGN))
                        {
                            x.EMPLOYEE_ID_ASSIGN = r.Item.APPROVED_EMPLOYEE_ID;
                        }
                        x.JOB_COMMENT = note;
                        x.EMPLOYEE_ID_ASSIGN_LIST = new string[] {
                            r.Item.EMPLOYEE_ID,
                            r.Item.STEP_EMPLOYEE_ID,
                            r.Item.NEXT_EMPLOYEE_ID,
                            r.Item.EMPLOYEE_ID_CHECK,
                            r.Item.APPROVED_EMPLOYEE_ID,
                            r.Item.LIST_VIEW,
                        }.ToUniqueString();
                    });
                }

                /* Nếu không có đơn nào sửa đổi => không có quyền duyệt đơn.  */
                if (!Rows.Any(x => x.State == RowState.Modified))
                {
                    throw new Exception(SysErrors.HasNoPerApproval);
                }
                /* Đơn Modified: là đơn có quyền duyệt.      | => Ngầm duyệt đơn này.
                 * Đơn Unchange: là đơn không có quyền duyệt | => Ngầm bỏ qua đơn này
                 */

                /* Update bảng Hr_Time_Checkinout_Map */
                int resultTime = await _repository.UpdateData(models, tran);

                /* Chỉ lấy ra dòng bị sửa đổi trước khi Update để gửi tin nhắn */
                listApprove = models.ToUpserted();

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
                                return new PushTemplate { FcmTemplate = "MSG_CHECK_IN_OUT_MAP_APPROVED" };
                            else if (m.JOB_TRAN_STATUS_ID == Job_Tran_Status_Const.CHECKED)
                                return new PushTemplate { FcmTemplate = "MSG_CHECK_IN_OUT_MAP_CHECKED" };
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
                        ["EMPLOYEE_ID_CHECK"] = x.EMPLOYEE_ID_CHECK,
                        ["APPROVED_EMPLOYEE_ID"] = x.APPROVED_EMPLOYEE_ID,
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
            var listCancel = new List<HrTimeCheckinoutMapModel>();

            ids = ids?.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToArray() ?? new string[] { };
            if (ids.Length == 0)
                throw new Exception(SysErrors.IdsInvaid);

            if (string.IsNullOrWhiteSpace(UserContext.employeeId))
                throw new Exception(SysErrors.UserEmployeeInvalid);

            var models = await _repo.GetModelApprovalAsync(ids);
            if (models == null || models.Count == 0)
                throw new Exception(SysErrors.RowsNull);
            var Rows = models.ToEntries();

            var modelsHistory = await _historyRepo.GetModelByJsonData(models.GetList());

            using DbTransaction tran = await _repository.BeginTransactionAsync();
            try
            {
                /* Khởi tạo Lấy cache lần đầu */
                bool IsCancelFromApproved = await JobTranCache.IsCancelFromApproved(Dm_Job_Tran.CHECK_IN_OUT_MAP);

                foreach (var r in Rows)
                {
                    bool wasApproved = r.Item.JOB_TRAN_STATUS_ID == Job_Tran_Status_Const.APPROVED;
                    bool hasCancelFromApproved = wasApproved
                        && JobTranCache.GetSetting(r.Item.JOB_TRAN_ID).IsCancelFromApproved;
                    bool isValidStatus = r.Item.JOB_TRAN_STATUS_ID is Job_Tran_Status_Const.CHECK or Job_Tran_Status_Const.CHECKED;

                    if (!isValidStatus && !hasCancelFromApproved)
                    {
                        /* không đổi => loại khỏi update */
                        r.SetUnchanged();
                        continue;
                    }
                    bool isCancel = r.Item.TryCancelStep(UserContext.employeeId, step =>
                    {
                        r.Set("DATE_MODIFILE", DateTime.Now);
                    });
                    if (!isCancel)
                    {
                        r.SetUnchanged();
                        continue;
                    }

                    r.SetModified();
                    modelsHistory.AddCancel(r.Item, x =>
                    {
                        if (r.Item.CHECK_TYPE == nameof(UserAction.WebImport))
                        {
                            x.TYPE_PLAN = r.Item.CHECK_TYPE;
                        }
                        x.EMPLOYEE_ID_APPROVED = r.Item.APPROVED_EMPLOYEE_ID;
                        x.JOB_COMMENT = note;
                        x.EMPLOYEE_ID_ASSIGN_LIST = new string[] {
                            r.Item.EMPLOYEE_ID,
                            r.Item.STEP_EMPLOYEE_ID,
                            r.Item.NEXT_EMPLOYEE_ID,
                            r.Item.EMPLOYEE_ID_CHECK,
                            r.Item.APPROVED_EMPLOYEE_ID,
                            r.Item.LIST_VIEW,
                        }.ToUniqueString();
                    });
                }

                /* Nếu không có đơn nào sửa đổi => không có quyền hủy đơn.  */
                if (!Rows.Any(x => x.State == RowState.Modified))
                {
                    throw new Exception(SysErrors.HasNoPerCancel);
                }
                /* Đơn Modified: là đơn có quyền hủy.      | => Ngầm hủy đơn này.
                 * Đơn Unchange: là đơn không có quyền hủy | => Ngầm bỏ qua đơn này
                 */

                /* Update bảng Hr_Time_Checkinout_Map */
                int resultTime = await _repository.UpdateData(models, tran);

                /* Chỉ lấy ra dòng bị sửa đổi trước khi Update để gửi tin nhắn */
                listCancel = models.ToUpserted();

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
                                return new PushTemplate { FcmTemplate = "MSG_CHECK_IN_OUT_MAP_CANCEL" };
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
                        ["EMPLOYEE_ID_CHECK"] = x.EMPLOYEE_ID_CHECK,
                        ["APPROVED_EMPLOYEE_ID"] = x.APPROVED_EMPLOYEE_ID,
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
