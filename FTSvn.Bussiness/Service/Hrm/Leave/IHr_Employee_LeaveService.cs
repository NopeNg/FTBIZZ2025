using FTSvn.Data.Entities.Hrm.Leave;
using FTSvn.Data.Repositories.Hrm.Hr;
using FTSvn.Data.Repositories.Hrm.Leave;
using Main;
using Main.Extensions;
using Main.Interfaces;
using Main.Systems;
using Main.Utilities;
using Mapster;
using MapsterMapper;
using Org.BouncyCastle.Asn1.Pkcs;
using Share.Constants;
using Share.Hrm.Hr;
using Share.Hrm.Leave;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;
using static Share.Constants.ApiRoutes;

namespace FTSvn.Bussiness.Service.Hrm.Leave
{
    public interface IHr_Employee_LeaveService : IService<Hr_Employee_Leave>
    {
        Task<RowModel<Hr_Employee_LeaveModel>> SetValueNumDayAsync(List<RowEntry<LeaveAboutModel>> rows);
        Task<int> ApproveLeave(RowModel<LeaveAboutModel> models, DbTransaction tran);
        Task<int> CancelLeave(RowModel<LeaveAboutModel> models, DbTransaction tran);
    }

    public class Hr_Employee_LeaveService : Service<Hr_Employee_Leave>, IHr_Employee_LeaveService
    {
        private readonly IHr_Employee_LeaveRepository _repo;
        private readonly IDm_Hr_Leave_ReasonRepository _leaveReasonRepo;
        private readonly IDm_Hr_Holiday_InfoRepository _holidayRepo;
        public Hr_Employee_LeaveService(IHr_Employee_LeaveRepository repository, IMapper mapper, 
            IDm_Hr_Leave_ReasonRepository leaveReasonRepo,
            IDm_Hr_Holiday_InfoRepository holiday)
            : base(repository, mapper)
        {
            _repo = repository;
            _leaveReasonRepo = leaveReasonRepo;
            _holidayRepo = holiday;
        }
        public decimal SetValueNumDay(leaveNumDayRequest request)
        {
            /*
             * Row là dữ liệu 1 dòng bảng Hr_Employee_Leave_About
             * leave là dữ liệu bảng Hr_Employee_Leave
             * Row và leave đã được load dữ liệu bên ngoài
             * Chạy vòng for khi duyệt bên ngoài
             */

            /* Cho phép duyệt chế độ leave tự động Service 
             * (Mặc định) LEAVE_STATUS = 'Wait' => Service tự động chuyển LEAVE_STATUS = 'OK'
             */
            int IS_AUTO_APPROVED_LEAVE = (_systemVar.list.TryGetValue("IS_AUTO_APPROVED_LEAVE", out object? autoApproved) && autoApproved is int autoApp)
                ? autoApp
                : 0;
            FTSvnListCustomer ftsvnCustomer = (_systemVar.list.TryGetValue("FTSVNCUSTOMER", out object? vcus) && vcus is int customer)
                ? (FTSvnListCustomer)customer
                : FTSvnListCustomer.ALL;

            decimal numDay = 0;

            if (request.row != null && !string.IsNullOrEmpty(request.row.LEAVE_REASON_ID) && !string.IsNullOrEmpty(request.row.EMPLOYEE_ID))
            {
                DateTime Start_Date = Convert.ToDateTime(request.row.ACP_DAY_START);
                DateTime End_Date = Convert.ToDateTime(request.row.ACP_DAY_END);

                var excludeSet = new HashSet<string>(
                    (request.row.EXCLUDE_WORKDAY_ID ?? "")
                        .Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(x => x.Trim()),
                    StringComparer.OrdinalIgnoreCase
                );

                string list_working_day = request.dictWorkingDay.GetValue<string>(request.row.LEAVE_REASON_ID, string.Empty);
                var workingDaySet = new HashSet<string>(
                    list_working_day
                        .Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(x => x.Trim())
                        .Where(x => !excludeSet.Contains(x)),
                    StringComparer.OrdinalIgnoreCase
                );
                #region Chỉ thêm chế độ vào danh sách ngày quy định trong danh mục chế độ

                int day = 0;
                numDay = 0;
                int index = (End_Date - Start_Date).Days;
                for (int i = 0; i <= index; i++)
                {
                    DateTime date_now = Start_Date.AddDays(day);
                    day++;
                    if (request.holidays.IsHoliday(date_now) == true && request.row!.IS_HOLIDAY == 0)
                    {
                        continue;
                    }
                    else if (workingDaySet.Any())
                    {
                        if (!workingDaySet.Contains(date_now.DayOfWeek.ToString()))
                        {
                            continue;
                        }
                    }
                    //Hr_Employee_LeaveModel? row_find = null;
                    #region--Kiểm tra ghi đè chế độ
                    if (i != 0 || (request.row != null && request.row.LOT1 == 0))
                    {
                        var rowEntry = request.leaveModel.FindEntry(request.row!.EMPLOYEE_ID, date_now, Hr_LOT_Status.LOT1);
                        if (rowEntry != null)
                        {
                            /* Đơn Đăng ký đột xuất thì trạng thái APPROVED luôn (OK) */
                            if (request.row.JOB_TRAN_STATUS_ID == Job_Tran_Status_Const.APPROVED &&
                                request.row.LEAVE_TYPE == Hr_Employee_Leave_Status.Leave_Type.Dx &&
                                rowEntry.Item.STATUS_LEAVE == Hr_Employee_Leave_Status.Wait)
                            {
                                rowEntry.Set("STATUS_LEAVE", Hr_Employee_Leave_Status.OK);
                            }
                            if (rowEntry.Item.LEAVE_REASON_ID.Trim() != request.row.LEAVE_REASON_ID.Trim())
                            {
                                rowEntry.Set("LEAVE_REASON_ID", request.row.LEAVE_REASON_ID);
                            }
                            if (rowEntry.Item.COMMENTS.Trim() != request.row.COMMENTS)
                            {
                                rowEntry.Set("COMMENTS", request.row?.COMMENTS ?? string.Empty);
                            }
                            if (rowEntry.Item.USER_ID.Trim() != request.row!.USER_ID)
                            {
                                rowEntry.Set("USER_ID", request.row?.USER_ID ?? string.Empty);
                            }
                        }
                        else
                        {
                            Hr_Employee_LeaveModel row_new = new() {
                                PR_KEY = Guid.NewGuid(),
                                LEAVE_DATE = date_now,
                                LOT = Hr_LOT_Status.LOT1,
                                EMPLOYEE_ID = request.row.EMPLOYEE_ID,
                                LEAVE_REASON_ID = request.row.LEAVE_REASON_ID,
                                LEAVE_NUM_DAY = 0.5m,
                                COMMENTS = request.row?.COMMENTS ?? string.Empty,
                                USER_ID = request.row?.USER_ID ?? string.Empty,
                                FR_KEY = request.row!.PR_KEY,
                                STATUS_LEAVE = _systemVar.list.TryGetValue("HR_EMPLOYEE_LEAVE_STATUS", out var v) ? v?.ToString() ?? string.Empty : string.Empty,
                                LOCAL_NETWORK = GetLocalNetwork(),
                                State = RowState.Added,
                            };
                            
                            if (ftsvnCustomer == FTSvnListCustomer.PLC || IS_AUTO_APPROVED_LEAVE == 1)
                            {
                                /* Đơn Đăng ký đột xuất thì trạng thái APPROVED luôn (OK), ngược lại (Wait) */
                                if (request.row.LEAVE_TYPE != Hr_Employee_Leave_Status.Leave_Type.Dx || (request.row.LEAVE_TYPE == Hr_Employee_Leave_Status.Leave_Type.Dx && request.row.JOB_TRAN_STATUS_ID != Job_Tran_Status_Const.APPROVED))
                                {
                                    row_new.STATUS_LEAVE = Hr_Employee_Leave_Status.Wait;
                                }
                            }
                            request.leaveModel.Add(row_new);
                        }
                        numDay++;
                    }
                    if (i != index || (request.row != null && request.row.LOT2 == 0))
                    {
                        /* Tìm xem có tích vào chiều thứ 7 không */
                        bool isLOT2 = excludeSet.Contains(date_now.DayOfWeek.ToString() + "_PM");
                        var rowEntry = request.leaveModel.FindEntry(request.row!.EMPLOYEE_ID, date_now, Hr_LOT_Status.LOT2);
                        if (rowEntry != null)
                        {
                            if (isLOT2)
                            {
                                /* Nếu tích chiều thứ 7 thì bỏ qua ko tính */
                                rowEntry.Deleted(); //loại khỏi logic tính toán
                                continue;
                            }
                            /* Đơn Đăng ký đột xuất thì trạng thái APPROVED luôn (OK) */
                            if (request.row.JOB_TRAN_STATUS_ID == Job_Tran_Status_Const.APPROVED &&
                                request.row.LEAVE_TYPE == Hr_Employee_Leave_Status.Leave_Type.Dx &&
                                rowEntry.Item.STATUS_LEAVE == Hr_Employee_Leave_Status.Wait)
                            {
                                rowEntry.Set("STATUS_LEAVE", Hr_Employee_Leave_Status.OK);
                            }
                            if (rowEntry.Item.LEAVE_REASON_ID.Trim() != request.row.LEAVE_REASON_ID)
                            {
                                rowEntry.Set("LEAVE_REASON_ID", request.row.LEAVE_REASON_ID);
                            }
                            if (rowEntry.Item.COMMENTS.Trim() != request.row.COMMENTS)
                            {
                                rowEntry.Set("COMMENTS", request.row?.COMMENTS ?? string.Empty);
                            }
                            if (rowEntry.Item.USER_ID.Trim() != request.row!.USER_ID)
                            {
                                rowEntry.Set("USER_ID", request.row?.USER_ID ?? string.Empty);
                            }
                        }
                        else
                        {
                            if (isLOT2)
                            {
                                /* Nếu tích chiều thứ 7 thì bỏ qua ko tính */
                                continue;
                            }
                            Hr_Employee_LeaveModel row_new = new() {
                                LEAVE_DATE = date_now,
                                LOT = Hr_LOT_Status.LOT2,
                                EMPLOYEE_ID = request.row.EMPLOYEE_ID,
                                LEAVE_REASON_ID = request.row.LEAVE_REASON_ID,
                                LEAVE_NUM_DAY = 0.5m,
                                COMMENTS = request.row?.COMMENTS ?? string.Empty,
                                USER_ID = request.row?.USER_ID ?? string.Empty,
                                FR_KEY = request.row!.PR_KEY,
                                State = RowState.Added,
                            };
                            if (ftsvnCustomer == FTSvnListCustomer.PLC || IS_AUTO_APPROVED_LEAVE == 1)
                            {
                                /* Đơn Đăng ký đột xuất thì trạng thái APPROVED luôn (OK), ngược lại (Wait) */
                                if (request.row.LEAVE_TYPE != Hr_Employee_Leave_Status.Leave_Type.Dx || (request.row.LEAVE_TYPE == Hr_Employee_Leave_Status.Leave_Type.Dx && request.row.JOB_TRAN_STATUS_ID != Job_Tran_Status_Const.APPROVED))
                                {
                                    row_new.STATUS_LEAVE = Hr_Employee_Leave_Status.Wait;
                                }
                            }
                            request.leaveModel.Add(row_new);
                        }
                        numDay++;
                    }
                    #endregion
                }
                numDay = numDay / 2;
                #endregion
            }
            return numDay;
        }

        public async Task<RowModel<Hr_Employee_LeaveModel>> SetValueNumDayAsync(List<RowEntry<LeaveAboutModel>> rows)
        {
            if (rows == null || rows.Count == 0)
                return null!;

            decimal numDay = 0;
            string?[] employeeIdList = rows.Select(x => x.Item.EMPLOYEE_ID).Where(id => !string.IsNullOrEmpty(id)).Distinct().ToArray();
            if (employeeIdList == null || employeeIdList.Length == 0)
                return null!;

            string employeeIdTeam = string.Join("','", employeeIdList);
            DateTime MinDate = rows.Min(x => x.Item.ACP_DAY_START);
            DateTime MaxDate = rows.Max(x => x.Item.ACP_DAY_END);
            List<Hr_Employee_LeaveModel> leaves = await _repo.GetByEmplist<Hr_Employee_LeaveModel>(
                new Dictionary<string, object>
                {
                    { "employee_id_list", employeeIdTeam },
                    { "StartDate", MinDate },
                    { "EndDate", MaxDate },
                }
            );
            var leaveModel = new RowModel<Hr_Employee_LeaveModel>(
                ["EMPLOYEE_ID", "LEAVE_DATE", "LOT"], leaves);

            /* Danh mục Ngày làm viẹc */
            var dictWorkingDay = await _leaveReasonRepo.GetDict_WorkingDay();
            /* Danh mục Ngày nghỉ lễ */
            List<Holiday> holidays = await _holidayRepo.GetListHoliday(MinDate, MaxDate);

            foreach (var r in rows)
            {
                if (r.Item.JOB_TRAN_STATUS_ID == Job_Tran_Status_Const.DRAFT || r.Item.JOB_TRAN_STATUS_ID == Job_Tran_Status_Const.REJECT || r.Item.JOB_TRAN_STATUS_ID == Job_Tran_Status_Const.WITHDRAW)
                {
                    if (!string.IsNullOrEmpty(r.Item.LEAVE_REASON_ID))
                    {
                        numDay = this.SetValueNumDay(
                            new leaveNumDayRequest() { 
                                row = r.Item,
                                leaveModel = leaveModel,
                                dictWorkingDay = dictWorkingDay,
                                holidays = holidays
                            }
                        );
                        r.Item.ACP_NUM_DAY = numDay;
                        r.Item.RQ_NUM_DAY = numDay;
                        r.Item.LEAVE_HOUR = numDay * 8;
                    }
                    else
                    {
                        r.Item.ACP_NUM_DAY = 0;
                        r.Item.RQ_NUM_DAY = 0;
                        r.Item.LEAVE_HOUR = 0;
                        r.Item.STEP_ID = 0;
                        r.Item.FR_KEY_STEP = Guid.Empty;
                    }
                }
            }

            return leaveModel;
        }

        public async Task<int> ApproveLeave(RowModel<LeaveAboutModel> models, DbTransaction tran)
        {
            if(tran == null)
            {
                throw new Exception(SysErrors.DbTransactionInvaid);
            }
            int rsleave = 0;
            var leaveModel = await this.SetValueNumDayAsync(models.ToEntries());
            if (leaveModel is not null)
            {
               rsleave = await _repository.UpdateData(leaveModel, tran);
            }
            return rsleave;
        }
        public async Task<int> CancelLeave(RowModel<LeaveAboutModel> models, DbTransaction tran)
        {
            if (tran == null)
            {
                throw new Exception(SysErrors.DbTransactionInvaid);
            }
            int rsleave = 0;
            var rows = models.ToEntries();
            string[] ids = rows.Where(x => x.State == RowState.Modified && x.Item.PR_KEY != Guid.Empty)
                .Select(x => x.Item.PR_KEY.ToString())
                .Distinct()
                .ToArray();

            if(ids.Length > 0)
            {
                var leaveModel = await _repo.GetModelByFrKeys<Hr_Employee_LeaveModel>(ids);
                if (leaveModel is not null)
                {
                    leaveModel.AddIndex(["FR_KEY"]);
                    foreach (var id in ids)
                    {
                        var rowsLeave = leaveModel.FindEntriesByIndex(new Guid(id));
                        foreach (var r in rowsLeave)
                        {
                            r.Deleted();
                        }
                    }
                    rsleave = await _repository.UpdateData(leaveModel, tran);
                } 
            }
            return rsleave;
        }
    }
}
