using FTSvn.Data.Entities.Auth;
using FTSvn.Data.Entities.Hrm.DM;
using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using Main.Dtos;
using Main.Extensions;
using Main.Utilities;
using Share.Hrm.DM;
using Share.Hrm.Hr;
using System.Data;
using System.Data.Common;
using static FTSvn.Data.Repositories.Hrm.Hr.Hr_Employee_Info_ViewRepository;

namespace FTSvn.Data.Repositories.Hrm.Hr
{
    public interface IHr_Employee_Info_ViewRepository : IRepository<Hr_Employee_Info_View>
    {
        Task<List<EmployeeView>> GetEmployeeCache();
        Task<PageView<EmployeeSub>> GetEmployeeSubAsync(Dictionary<string, object>? parameters = null);
        Task<PageView<TView>> GetEmployeeInfo<TView>(GridRequest request) where TView : class;
        Task SetHrInfo<TView>(TView row, Action<TView, SetHrInfoDto> setInfo) where TView : class, new();
        Task SetHrInfo<TView>(List<TView> rows, Action<TView, SetHrInfoDto> setInfo) where TView : class, new();
    }
    public class Hr_Employee_Info_ViewRepository : Repository<Hr_Employee_Info_View>, IHr_Employee_Info_ViewRepository
    {
        public Hr_Employee_Info_ViewRepository(FTSMain FtsMain) : base(FtsMain)
        {

        }
        public record EmployeeSub
        {
            public string? EMPLOYEE_ID { get; set; }
            public string? EMPLOYEE_NAME { get; set; }
            public string? EMPLOYEE_STATUS_ID { get; set; }
            public string? EMPLOYEE_STATUS_NAME { get; set; }
            public string? PR_ORGANIZATION_ID { get; set; }
            public string? PR_ORGANIZATION_ID_NOW { get; set; }
            public string? PR_ORGANIZATION_NAME { get; set; }
            public string? POSITION_ID { get; set; }
            public string? POSITION_NAME { get; set; }
            public string? INDEX_VIEW_RPT { get; set; }
        }
        public async Task<PageView<EmployeeSub>> GetEmployeeSubAsync(Dictionary<string, object>? parameters = null)
        {
            try
            {
                if (string.IsNullOrEmpty(TableName))
                {
                    throw new Exception("TableName is not defined.");
                }
                if (parameters == null)
                {
                    parameters = new Dictionary<string, object>();
                }
                int Skip = (parameters.TryGetValue("Skip", out object? skip) && skip is int valueskip)
                    ? valueskip
                    : 0;
                int Take = (parameters.TryGetValue("Take", out object? take) && take is int valuetake)
                    ? valuetake
                    : 0;
                string values = (parameters.TryGetValue("values", out object? value_list) && value_list != null)
                    ? value_list.ToString()!
                    : string.Empty;
                string idlist = (parameters.TryGetValue("idlist", out object? prkey_list) && prkey_list != null)
                    ? prkey_list.ToString()!
                    : string.Empty;
                string? statusDefault = (_ftsMain.systemVar.list.TryGetValue("EMPLOYEE_STATUS_DEFAULT_VALUE", out object? valueStatus) && valueStatus != null) 
                    ? valueStatus.ToString() 
                    : string.Empty;
                string pr_org = (parameters.TryGetValue("pr_org", out object? pr_org_list) && pr_org_list != null)
                    ? pr_org_list.ToString()!
                    : string.Empty;
                DateTime nviec_date = (parameters.TryGetValue("nviec_date", out object? nviecdate) && nviecdate is DateTime DateNviec)
                    ? DateNviec
                    : DateTime.MinValue;
                string Filter = (parameters.TryGetValue("Filter", out object? filter) && filter != null)
                        ? filter.ToString()!
                        : string.Empty;
                DbCommand cmd = _ftsMain.DbMain.CreateCommand("");
                if (!string.IsNullOrEmpty(idlist))
                {
                    _ftsMain.DbMain.AddParameter(cmd, "PR_KEY_STR", DbType.String, idlist);
                }
                if (!string.IsNullOrEmpty(values))
                {
                    _ftsMain.DbMain.AddParameter(cmd, "PR_KEY_VALUE", DbType.String, values);
                }
                _ftsMain.DbMain.AddParameter(cmd, "SKIP", DbType.Int32, Skip);
                _ftsMain.DbMain.AddParameter(cmd, "TAKE", DbType.Int32, Take);
                _ftsMain.DbMain.AddParameter(cmd, "FILTER", DbType.String, $@"%{Filter}%");
                _ftsMain.DbMain.AddParameter(cmd, "PR_ORG_STR", DbType.String, pr_org ?? string.Empty);
                _ftsMain.DbMain.AddParameter(cmd, "START_DATE_STATUS", DbType.DateTime, nviec_date);

                string sqlClause = string.Empty;
                if (string.IsNullOrEmpty(pr_org))
                {
                    if (nviec_date.Year == 1)
                    {
                        sqlClause = " WHERE 1=1 ";
                    }
                    else
                    {
                        sqlClause = $@" 
                                WHERE (EMPLOYEE_STATUS_ID = '{statusDefault}' OR (EMPLOYEE_STATUS_ID = 'NVIEC' AND START_DATE_STATUS >=@START_DATE_STATUS) )
                            ";
                    }
                }
                else
                {
                    if (nviec_date.Year == 1)
                    {
                        sqlClause = $@" WHERE EXISTS (SELECT 1 FROM dbo.FUNCSplitToTable(@PR_ORG_STR) po WHERE po.DataStr = {TableName}.PR_ORGANIZATION_ID) ";
                    }
                    else
                    {
                        sqlClause = $@" 
                            WHERE (
                                EXISTS ( SELECT 1 FROM {TableName} AS SUB_EMP WHERE SUB_EMP.EMPLOYEE_ID = {TableName}.EMPLOYEE_ID AND (EMPLOYEE_STATUS_ID = '{statusDefault}' OR (EMPLOYEE_STATUS_ID = 'NVIEC' AND START_DATE_STATUS >=@START_DATE_STATUS)) ) 
                                AND
                                EXISTS ( SELECT 1 FROM dbo.FUNCSplitToTable(@PR_ORG_STR) po WHERE po.DataStr = {TableName}.PR_ORGANIZATION_ID ) 
                            )
                        ";
                    }
                }
                if (!string.IsNullOrEmpty(Filter))
                {
                    sqlClause += $@" AND {TableName}.EMPLOYEE_NAME like @FILTER ";
                }

                int count = 0;
                if (string.IsNullOrEmpty(TableName))
                {
                    throw new Exception("TableName is not defined.");
                }
                string countSql = $"SELECT COUNT(*) FROM {TableName} {sqlClause}";
                cmd.CommandText = countSql;
                object? value = await _ftsMain.DbMain.ExecuteScalarAsync(cmd);
                if (value != DBNull.Value && value != null)
                {
                    int.TryParse(value.ToString(), out count);
                }

                List<EmployeeSub> Items = new List<EmployeeSub>();
                // 1. Định nghĩa SQL
                string pagingSql = $@"
                    SELECT
                        EMPLOYEE_ID, EMPLOYEE_NAME, EMPLOYEE_STATUS_ID, EMPLOYEE_STATUS_NAME, 
                        {TableName}.PR_ORGANIZATION_ID, PR_ORGANIZATION_ID_NOW, {TableName}.PR_ORGANIZATION_NAME,
                        POSITION_ID, POSITION_NAME,
                        org.INDEX_VIEW_RPT
                    FROM {TableName}
                    LEFT JOIN DM_PR_HR_ORGANIZATION org ON {TableName}.PR_ORGANIZATION_ID = org.PR_ORGANIZATION_ID     
                    {sqlClause} 
                    ORDER BY INDEX_VIEW_RPT ASC
                    OFFSET @SKIP ROWS FETCH NEXT @TAKE ROWS ONLY
                ";
                cmd.CommandText = pagingSql;
                
                // Tải dữ liệu bằng hàm chung
                Items = await _ftsMain.DbMain.LoadEntitiesAsync<EmployeeSub>(cmd);

                List<EmployeeSub> SelectedItems = new List<EmployeeSub>();
                if (!string.IsNullOrEmpty(values))
                {
                    pagingSql = $@"
                        SELECT
                            EMPLOYEE_ID, EMPLOYEE_NAME, EMPLOYEE_STATUS_ID, EMPLOYEE_STATUS_NAME, 
                            {TableName}.PR_ORGANIZATION_ID, PR_ORGANIZATION_ID_NOW, {TableName}.PR_ORGANIZATION_NAME,
                            POSITION_ID, POSITION_NAME,
                            org.INDEX_VIEW_RPT
                        FROM {TableName}
                        LEFT JOIN DM_PR_HR_ORGANIZATION org ON {TableName}.PR_ORGANIZATION_ID = org.PR_ORGANIZATION_ID     
                        WHERE EXISTS (
                            SELECT 1 FROM dbo.FUNCSplitToTable(@PR_KEY_VALUE) pk WHERE pk.DataStr = {TableName}.EMPLOYEE_ID
                        ) 
                    ";
                    cmd.CommandText = pagingSql;
                    // Tải dữ liệu bằng hàm chung
                    SelectedItems = await _ftsMain.DbMain.LoadEntitiesAsync<EmployeeSub>(cmd);
                }

                return new PageView<EmployeeSub>
                {
                    Total = count,
                    Items = Items,
                    SelectedItems = SelectedItems
                };
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task SetHrInfo<TView>(TView row, Action<TView, SetHrInfoDto> setInfo) where TView : class, new() 
            => await (row == null || setInfo == null ? Task.CompletedTask : SetHrInfo(new List<TView> { row }, setInfo));

        public async Task SetHrInfo<TView>(List<TView> rows, Action<TView, SetHrInfoDto> setInfo)
            where TView : class, new()
        {
            var empGetter = AccessorCache.GetGetter<TView>("EMPLOYEE_ID");
            if (empGetter == null)
                return;

            string employeeIds = string.Join(",", rows.Select(x => empGetter(x)?.ToString()?.Trim() ?? string.Empty).Where(x => !string.IsNullOrEmpty(x)));

            string sql = $@"SELECT EMPLOYEE_ID, EMPLOYEE_NAME, PR_ORGANIZATION_ID, POSITION_ID, LINE_MANAGER_ID, WORK_EMAIL, MOBILE_PHONE,PR_ORGANIZATION_NAME, POSITION_NAME
                FROM HR_EMPLOYEE_INFO_VIEW
                WHERE EMPLOYEE_ID IN (SELECT DataStr from FUNCSplitToTable(@STR_EMPLOYEE))
            ";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "STR_EMPLOYEE", DbType.String, employeeIds);
            var employees = await _ftsMain.DbMain.LoadEntitiesAsync<SetHrInfoDto>(cmd);

            Dictionary<string, SetHrInfoDto> employeeDict = employees
                .Where(x => !string.IsNullOrWhiteSpace(x.EMPLOYEE_ID))
                .ToDictionary(x => x.EMPLOYEE_ID.ToString().Trim());

            foreach (TView row in rows)
            {
                string employeeId = empGetter(row)?.ToString()?.Trim() ?? string.Empty;
                if (string.IsNullOrWhiteSpace(employeeId))
                    continue;

                if (employeeDict.TryGetValue(employeeId, out SetHrInfoDto? employee))
                {
                    if(employee != null)
                    {
                        setInfo(row, employee);
                    }
                    
                }
            }
        }

        public async Task<List<EmployeeView>> GetEmployeeCache()
        {
            string sql = @" SELECT * FROM HR_EMPLOYEE_INFO_VIEW WHERE ACTIVE = 1 ";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            List<EmployeeView> items = await _ftsMain.DbMain.LoadEntitiesAsync<EmployeeView>(cmd);
            return items;
        }
        public async Task<PageView<TView>> GetEmployeeInfo<TView>(GridRequest request) where TView : class
        {
            if (string.IsNullOrEmpty(TableName))
                throw new Exception("TableName is not defined.");

            request.Table = "HR_EMPLOYEE_INFO";

            string employeeId = request.Param.GetValue<string>("employee_id", string.Empty);

            SqlDbCommand getCommand = await request.Where<TView>(_ftsMain, (sqlCommand) =>
            {
                string wheresql = $@" 
                    LEFT JOIN DM_EMPLOYEE_STATUS 
                        ON DM_EMPLOYEE_STATUS.EMPLOYEE_STATUS_ID = {request.Table}.EMPLOYEE_STATUS_ID
                    WHERE 1 = 1";

                if (!string.IsNullOrWhiteSpace(employeeId))
                {
                    wheresql += $@" AND {request.Table}.EMPLOYEE_ID = @EMPLOYEE_ID ";
                    _ftsMain.DbMain.AddParameter(sqlCommand.cmd, "EMPLOYEE_ID", DbType.String, employeeId.Trim());
                }

                sqlCommand.sqlClause = wheresql;
            });

            int totalRecord = await request.CountAsync<TView>(_ftsMain, getCommand);
            var items = await request.PagingAsync<TView>(_ftsMain, getCommand);

            return new PageView<TView>
            {
                Total = totalRecord,
                Items = items
            };
        } 
    }
}
