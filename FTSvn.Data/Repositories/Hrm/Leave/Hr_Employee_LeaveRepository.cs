using FTSvn.Data.Entities.Hrm.Leave;
using Main;
using Main.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTSvn.Data.Repositories.Hrm.Leave
{
    public class Hr_Employee_LeaveRepository : Repository<Hr_Employee_Leave>, IHr_Employee_LeaveRepository
    {
        public Hr_Employee_LeaveRepository(FTSMain FtsMain) : base(FtsMain) { }
        protected override Task<(string sqlClause, DbCommand cmd)> GetConditions(Dictionary<string, object>? parameters)
        {
            string wheresql = string.Empty;
            DbCommand cmd = _ftsMain.DbMain.CreateCommand("");
            if (parameters != null && parameters.Count > 0)
            {
                int Skip = (parameters.TryGetValue("Skip", out object? skip) && skip is int valueskip)
                    ? valueskip
                    : 0;
                int Take = (parameters.TryGetValue("Take", out object? take) && take is int valuetake)
                    ? valuetake
                    : 0;
                string idlist = (parameters.TryGetValue("idlist", out object? prkey_list) && prkey_list != null)
                    ? prkey_list.ToString()!
                    : string.Empty;
                string employee_id = (parameters.TryGetValue("employee_id", out object? empid) && empid != null)
                    ? empid.ToString()!
                    : string.Empty;
                string employee_id_list = (parameters.TryGetValue("employee_id_list", out object? emplist) && emplist != null)
                    ? emplist.ToString()!
                    : string.Empty;
                DateTime start_date = (parameters.TryGetValue("StartDate", out object? start) && start is DateTime valuestart)
                    ? valuestart
                    : DateTime.MinValue;
                DateTime end_date = (parameters.TryGetValue("EndDate", out object? end) && end is DateTime valueend)
                    ? valueend
                    : DateTime.MinValue;

                string Filter = (parameters.TryGetValue("Filter", out object? filter) && filter != null)
                    ? filter.ToString()!
                    : string.Empty;

                string scriptFilter = string.Empty;
                //scriptFilter += $@" AND {TableName}.ACTIVE = 1 ";
                //if (!string.IsNullOrEmpty(Filter))
                //{
                //    scriptFilter = $@" AND {TableName}.LEAVE_REASON_NAME like @FILTER ";
                //}
                wheresql += $@"
                    {this.GetSqlIdList(idlist)}
                    WHERE 1=1 {scriptFilter}
                ";

                if (!string.IsNullOrEmpty(employee_id))
                {
                    wheresql += $@" AND {TableName}.EMPLOYEE_ID = @EMPLOYEE_ID ";
                    _ftsMain.DbMain.AddParameter(cmd, "EMPLOYEE_ID", DbType.String, employee_id);
                }
                else if (!string.IsNullOrEmpty(employee_id_list))
                {
                    wheresql += $@" AND {TableName}.EMPLOYEE_ID IN (SELECT DataStr from FUNCSplitToTable(@EMPLOYEE_ID_LIST)) ";
                    _ftsMain.DbMain.AddParameter(cmd, "EMPLOYEE_ID_LIST", DbType.String, employee_id_list);
                }
                _ftsMain.DbMain.AddParameter(cmd, "PR_KEY_STR", DbType.String, idlist);
                _ftsMain.DbMain.AddParameter(cmd, "START_DATE", DbType.DateTime, start_date);
                _ftsMain.DbMain.AddParameter(cmd, "END_DATE", DbType.DateTime, end_date);
                _ftsMain.DbMain.AddParameter(cmd, "SKIP", DbType.Int32, Skip);
                _ftsMain.DbMain.AddParameter(cmd, "TAKE", DbType.Int32, Take);
                //_ftsMain.DbMain.AddParameter(cmd, "FILTER", DbType.String, $@"%{Filter}%");
            }
            return Task.FromResult((wheresql, cmd));
        }

        public async Task<List<TView>> GetByEmplist<TView>(Dictionary<string, object>? parameters = null)
             where TView : class
        {
            var entities = new List<TView>();
            if (string.IsNullOrEmpty(TableName))
            {
                throw new Exception("TableName is not defined.");
            }
            if (parameters != null && parameters.Count > 0)
            {
                string employee_id_list = (parameters.TryGetValue("employee_id_list", out object? emplist) && emplist != null)
                   ? emplist.ToString()!
                   : string.Empty;
                DateTime start_date = (parameters.TryGetValue("StartDate", out object? start) && start is DateTime valuestart)
                    ? valuestart
                    : DateTime.MinValue;
                DateTime end_date = (parameters.TryGetValue("EndDate", out object? end) && end is DateTime valueend)
                    ? valueend
                    : DateTime.MinValue;
                // 1. Định nghĩa SQL
                string sql = $@"SELECT * FROM {TableName} 
                    where EMPLOYEE_ID IN (SELECT DataStr from FUNCSplitToTable(@EMPLOYEE_ID_LIST)) 
                        AND HR_EMPLOYEE_LEAVE.LEAVE_DATE >= @START_DATE
                        AND HR_EMPLOYEE_LEAVE.LEAVE_DATE <= @END_DATE
                ";
                DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
                _ftsMain.DbMain.AddParameter(cmd, "EMPLOYEE_ID_LIST", DbType.String, employee_id_list);
                _ftsMain.DbMain.AddParameter(cmd, "START_DATE", DbType.DateTime, start_date);
                _ftsMain.DbMain.AddParameter(cmd, "END_DATE", DbType.DateTime, end_date);
                entities = await _ftsMain.DbMain.LoadEntitiesAsync<TView>(cmd);
            }
            
            return entities;
        }
        public async Task<List<TView>> GetDataByFrKeys<TView>(params string[] ids) where TView : class
        {
            string frKeys = string.Join(",", ids);
            List<TView> entity = new List<TView>();
            if (string.IsNullOrEmpty(TableName) || string.IsNullOrEmpty(IdField))
            {
                throw new Exception("TableName or IdField is not defined in the concrete repository.");
            }
            // 1. Định nghĩa SQL
            string sql = $"SELECT * FROM {TableName} WHERE FR_KEY IN (select DataStr from dbo.FUNCSplitToTable(@FR_KEY_STR)) ";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "@FR_KEY_STR", DbType.String, frKeys);
            List<TView> entities = await _ftsMain.DbMain.LoadEntitiesAsync<TView>(cmd);
            return entities;
        }
        public async Task<RowModel<TView>> GetModelByFrKeys<TView>(params string[] ids) where TView : class
            => new RowModel<TView>(["EMPLOYEE_ID", "LEAVE_DATE", "LOT"], await GetDataByFrKeys<TView>(ids));
    }
}
