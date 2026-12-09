using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using Main.Extensions;
using System.Data;
using System.Data.Common;

namespace FTSvn.Data.Repositories.Hrm.Hr
{
    public class Hr_NotificationRepository : Repository<Hr_Notification>, IHr_NotificationRepository
    {
        public Hr_NotificationRepository(FTSMain ftsMain) : base(ftsMain) { }

        protected override Task<(string sqlClause, DbCommand cmd)> GetConditions(Dictionary<string, object>? parameters)
        {
            string wheresql = string.Empty;
            DbCommand cmd = _ftsMain.DbMain.CreateCommand("");

            if (parameters != null && parameters.Count > 0)
            {
                int Skip = (parameters.TryGetValue("Skip", out object? skip) && skip is int valueskip) ? valueskip : -1;
                int Take = (parameters.TryGetValue("Take", out object? take) && take is int valuetake) ? valuetake : -1;
                string idlist = (parameters.TryGetValue("idlist", out object? prkey_list) && prkey_list != null) ? prkey_list.ToString()! : string.Empty;
                string employeeId = (parameters.TryGetValue("Employee_Id", out object? empId) && empId != null) ? empId.ToString()! : string.Empty;

                string scriptFilter = string.Empty;

                if (!string.IsNullOrEmpty(employeeId))
                {
                    scriptFilter += $" AND ({TableName}.EMPLOYEE_ID = @EMPLOYEE_ID OR {TableName}.IS_NOTICE_ALL = 1 OR {TableName}.LIST_EMPLOYEE_ID LIKE @EMPLOYEE_ID_LIKE) ";
                }

                if (parameters.TryGetValue("Month", out object? m) && m != null && int.TryParse(m.ToString(), out int month) && month > 0)
                {
                    scriptFilter += $" AND MONTH({TableName}.CREATED_DATE) = @MONTH ";
                }

                if (parameters.TryGetValue("Year", out object? y) && y != null && int.TryParse(y.ToString(), out int year) && year > 0)
                {
                    scriptFilter += $" AND YEAR({TableName}.CREATED_DATE) = @YEAR ";
                }

                wheresql = $@"
                    {this.GetSqlIdList(idlist)}
                    WHERE 1=1 {scriptFilter}
                ";

                if (!string.IsNullOrEmpty(idlist))
                {
                    _ftsMain.DbMain.AddParameter(cmd, "PR_KEY_STR", DbType.String, idlist);
                }

                if (!string.IsNullOrEmpty(employeeId))
                {
                    _ftsMain.DbMain.AddParameter(cmd, "EMPLOYEE_ID", DbType.String, employeeId);
                    _ftsMain.DbMain.AddParameter(cmd, "EMPLOYEE_ID_LIKE", DbType.String, $"%{employeeId}%");
                }

                if (parameters.TryGetValue("Month", out object? mVal) && mVal != null && int.TryParse(mVal.ToString(), out int monthVal) && monthVal > 0)
                {
                    _ftsMain.DbMain.AddParameter(cmd, "MONTH", DbType.Int32, monthVal);
                }

                if (parameters.TryGetValue("Year", out object? yVal) && yVal != null && int.TryParse(yVal.ToString(), out int yearVal) && yearVal > 0)
                {
                    _ftsMain.DbMain.AddParameter(cmd, "YEAR", DbType.Int32, yearVal);
                }

                _ftsMain.DbMain.AddParameter(cmd, "SKIP", DbType.Int32, Skip);
                _ftsMain.DbMain.AddParameter(cmd, "TAKE", DbType.Int32, Take);
            }

            return Task.FromResult((wheresql, cmd));
        }
        public override async Task<List<TView>> GetPagingAsync<TView>(
            Dictionary<string, object>? parameters = null) where TView : class
                {
                    int skip = parameters?.GetValue<int>("Skip", -1) ?? -1;
                    int take = parameters?.GetValue<int>("Take", -1) ?? -1;
                    if (string.IsNullOrEmpty(TableName))
                        throw new Exception("TableName is not defined.");
                    var getCommand = await GetConditions(parameters);
                    string sql = $@"
                SELECT *
                FROM {TableName}
                {getCommand.sqlClause}
                {(take == 0
                            ? " AND 1 = 0 "
                            : " ORDER BY CREATED_DATE DESC OFFSET @SKIP ROWS FETCH NEXT @TAKE ROWS ONLY ")}
            ";
            DbCommand cmd = getCommand.cmd;
            cmd.CommandText = sql;
            return await _ftsMain.DbMain.LoadEntitiesAsync<TView>(cmd);
        }
        public async Task<List<string>> GetTopImageLinksAsync(string employeeId)
        {
            try
            {
                string sql = $@"
            SELECT TOP 5 [IMAGE_LINK]
            FROM dbo.{TableName} WITH (NOLOCK)
            WHERE [IMAGE_LINK] IS NOT NULL 
              AND [IMAGE_LINK] <> ''
              AND ([EMPLOYEE_ID] = @EMPLOYEE_ID OR [IS_NOTICE_ALL] = 1 OR [LIST_EMPLOYEE_ID] LIKE @EMPLOYEE_ID_LIKE)
            ORDER BY [CREATED_DATE] DESC;";
                DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
                _ftsMain.DbMain.AddParameter(cmd, "@EMPLOYEE_ID", DbType.String, employeeId.Trim());
                _ftsMain.DbMain.AddParameter(cmd, "@EMPLOYEE_ID_LIKE", DbType.String, $"%{employeeId.Trim()}%");
                DataTable dt = _ftsMain.DbMain.LoadDataTable(cmd, TableName);
                List<string> result = new List<string>();
                foreach (DataRow row in dt.Rows)
                {
                    if (row["IMAGE_LINK"] != DBNull.Value && !string.IsNullOrWhiteSpace(row["IMAGE_LINK"]?.ToString()))
                    {
                        result.Add(row["IMAGE_LINK"].ToString()!);
                    }
                }
                return await Task.FromResult(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

    }
}
