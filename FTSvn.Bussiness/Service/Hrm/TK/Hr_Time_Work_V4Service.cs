using FTSvn.Data.Entities.Hrm.TK;
using FTSvn.Data.Repositories.Hrm.TK;
using Main;
using Main.Dtos;
using Main.Extensions;
using Main.Utilities;
using MapsterMapper;
using Share.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FTSvn.Bussiness.Service.Hrm.TK
{
    public class Hr_Time_Work_V4Service : Service<Hr_Time_Work_V4>, IHr_Time_Work_V4Service
    {
        private readonly IHr_Time_Work_V4Repository _repo;
        private readonly FTSMain _ftsMain;

        public Hr_Time_Work_V4Service(IHr_Time_Work_V4Repository repo, IMapper mapper, FTSMain ftsMain)
            : base(repo, mapper)
        {
            _repo = repo;
            _ftsMain = ftsMain;
        }

        public async Task<List<TView>> ReadByUser<TView>(GridRequest request) where TView : class, new()
        {
            request ??= new GridRequest();
            request.Param ??= new Dictionary<string, object>();

            string listDate = _systemVar.list.GetValue<string>("TIMESHEETS_DATE_VIEW", string.Empty);
            if (!string.IsNullOrEmpty(listDate))
            {
                var allowedDays = listDate.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                                          .Select(x => int.TryParse(x, out int d) ? d : 0)
                                          .Where(d => d > 0).ToList();
                if (allowedDays.Count > 0 && !allowedDays.Contains(DateTime.Today.Day))
                {
                    return new List<TView>();
                }
            }

            DateTime date = request.Param.GetValue<DateTime>("Date", DateTime.Today);

            int dayStartParam = _systemVar.list.GetValue<int>("DAY_START_PERIOD_PR", 1);
            int monthStartParam = _systemVar.list.GetValue<int>("MONTH_START_PERIOD_PR", 1);
            int isFixEnd = _systemVar.list.GetValue<int>("IS_PR_FIXDAYENDMONTH_START_PERIOD_PR", 0);

            DateTime dayStartPeriod = Functions.PeriodStart(date, dayStartParam, monthStartParam, isFixEnd);
            DateTime dayEndPeriod = Functions.PeriodEnd(date, dayStartParam, monthStartParam, isFixEnd);

            request.Param["Day_Start"] = dayStartPeriod;
            request.Param["Day_End"] = dayEndPeriod;

           
            request.Param["ListEmployeeId"] = UserContext.employeeId;

            request.Param["ListOrganization"] = UserContext.listOrgID;

            request.Param["ListPrOrganization"] = UserContext.listPrOrgID;

            string timeWorkTypeId = "ALL";
            int isViewVirtual = _systemVar.list.GetValue<int>("IS_VIEW_VIRUAL_TIME_TABLE", 0);
            if (isViewVirtual > 0)
            {
                string? virtualType = await _repo.GetVirtualTimeWorkTypeIdAsync();
                if (!string.IsNullOrEmpty(virtualType))
                {
                    timeWorkTypeId = virtualType;
                }
            }
            request.Param["TimeWorkTypeId"] = timeWorkTypeId;

            return await _repo.GetSummaryAsync<TView>(request);
        }
    }
}
