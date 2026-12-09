using FTSvn.Data.Entities.Hrm.Leave;
using FTSvn.Data.Entities.Hrm.TK;
using Main;
using Main.Dtos;
using Main.Extensions;
using Main.Utilities;
using Share.Hrm.TK;
using System.Data;
using System.Data.Common;

namespace FTSvn.Data.Repositories.Hrm.TK
{
    public class Hr_Time_Work_V4Repository : Repository<Hr_Time_Work_V4>, IHr_Time_Work_V4Repository
    {
        public Hr_Time_Work_V4Repository(FTSMain ftsMain) : base(ftsMain) { }

        public async Task<List<TView>> GetSummaryAsync<TView>(GridRequest request) where TView : class
        {
            try
            {
                string listOrg = request.Param.GetValue<string>("ListOrganization", string.Empty);
                string listPrOrg = request.Param.GetValue<string>("ListPrOrganization", string.Empty);
                string listEmployee = request.Param.GetValue<string>("ListEmployeeId", string.Empty);
                string timeWorkTypeId = request.Param.GetValue<string>("TimeWorkTypeId", "ALL");
                DateTime dayStart = request.Param.GetValue<DateTime>("Day_Start", DateTime.Today);
                DateTime dayEnd = request.Param.GetValue<DateTime>("Day_End", DateTime.Today);

                string sql = "Usp_LoadDataMonthHrTimeWorkV4";
                DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql, CommandType.StoredProcedure);

                _ftsMain.DbMain.AddParameter(cmd, "ListOrganization", DbType.String, listOrg);
                _ftsMain.DbMain.AddParameter(cmd, "ListPrOrganization", DbType.String, listPrOrg);
                _ftsMain.DbMain.AddParameter(cmd, "ListEmployeeId", DbType.String, listEmployee);
                _ftsMain.DbMain.AddParameter(cmd, "TimeWorkTypeId", DbType.String, timeWorkTypeId);
                _ftsMain.DbMain.AddParameter(cmd, "Day_Start", DbType.DateTime, dayStart);
                _ftsMain.DbMain.AddParameter(cmd, "Day_End", DbType.DateTime, dayEnd);

                List<TView> entities = await _ftsMain.DbMain.LoadEntitiesAsync<TView>(cmd);

                if (entities != null && entities.Count > 0)
                {
                    if (entities is List<HrTimeWorkV4Model> listModel)
                    {
                        var cmdColor = _ftsMain.DbMain.CreateCommand("SELECT LEAVE_REASON_ID, LEAVE_REASON_COLOR FROM DM_HR_LEAVE_REASON");
                        var leaveReasons = await _ftsMain.DbMain.LoadEntitiesAsync<Dm_Hr_Leave_Reason>(cmdColor);
                        var dictColor = leaveReasons.Where(x => !string.IsNullOrEmpty(x.LEAVE_REASON_ID))
                                                    .ToDictionary(x => x.LEAVE_REASON_ID!, x => x.LEAVE_REASON_COLOR ?? string.Empty);

                        foreach (var item in listModel)
                        {
                            if (dictColor.TryGetValue(item.LEAVE_REASON_ID_1, out var c1)) item.LEAVE_REASON_COLOR1 = c1;
                            if (dictColor.TryGetValue(item.LEAVE_REASON_ID_2, out var c2)) item.LEAVE_REASON_COLOR2 = c2;
                        }
                    }
                }

                return entities ?? new List<TView>();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<string?> GetVirtualTimeWorkTypeIdAsync()
        {
            string sql = "SELECT TOP 1 TIME_WORK_TYPE_ID FROM HR_TIME_WORK_TYPE WHERE IS_TMP = 1 AND ACTIVE = 1 ORDER BY INDEX_VIEW";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql, CommandType.Text);
            object? val = await _ftsMain.DbMain.ExecuteScalarAsync(cmd);
            return val?.ToString();
        }
    }
}
