using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using Main.Dtos;
using Share.Constants;
using Share.Hrm.Hr;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTSvn.Data.Repositories.Hrm.Hr
{
    public interface IDm_Hrm_WorkdayRepository : IRepository<Dm_Hrm_Workday> 
    {
        Task<PageView<Dm_Hrm_WorkdayModel>> GetWorkDayForLeaveAsync(Dictionary<string, object>? parameters = null);
        string GetList_Working_Day(string leave_reason_id);
    }
    public class Dm_Hrm_WorkdayRepository : Repository<Dm_Hrm_Workday>, IDm_Hrm_WorkdayRepository
    {
        public Dm_Hrm_WorkdayRepository(FTSMain FtsMain) : base(FtsMain) {}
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
                string values = (parameters.TryGetValue("values", out object? value_list) && value_list != null)
                    ? value_list.ToString()!
                    : string.Empty;
                string Filter = (parameters.TryGetValue("Filter", out object? filter) && filter != null)
                    ? filter.ToString()!
                    : string.Empty;

                string scriptFilter = string.Empty;
                if (!string.IsNullOrEmpty(Filter))
                {
                    scriptFilter = $@" AND {TableName}.WORKDAY_NAME like @FILTER ";
                }
                wheresql += $@"
                    {this.GetSqlIdList(idlist)}
                    WHERE 1=1 {scriptFilter}
                ";
                _ftsMain.DbMain.AddParameter(cmd, "PR_KEY_STR", DbType.String, idlist);
                if (!string.IsNullOrEmpty(values))
                {
                    _ftsMain.DbMain.AddParameter(cmd, "PR_KEY_VALUE", DbType.String, values);
                }
                if (parameters.ContainsKey("Skip") && parameters.ContainsKey("Take"))
                {
                    _ftsMain.DbMain.AddParameter(cmd, "SKIP", DbType.Int32, Skip);
                    _ftsMain.DbMain.AddParameter(cmd, "TAKE", DbType.Int32, Take);
                }
                _ftsMain.DbMain.AddParameter(cmd, "FILTER", DbType.String, $@"%{Filter}%");
            }
            return Task.FromResult((wheresql, cmd));
        }
        public override async Task<int> GetTotaltAsync(Dictionary<string, object>? parameters = null)
        {
            try
            {
                int count = 0;
                if (string.IsNullOrEmpty(TableName))
                {
                    throw new Exception("TableName is not defined.");
                }
                var getCommand = await GetConditions(parameters);
                string countSql = $"SELECT COUNT(*) FROM {TableName} {getCommand.sqlClause}";
                DbCommand cmd = getCommand.cmd;
                cmd.CommandText = countSql;
                object? value = await _ftsMain.DbMain.ExecuteScalarAsync(cmd);
                if (value != DBNull.Value && value != null)
                {
                    int.TryParse(value.ToString(), out count);
                }
                return count;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public override async Task<List<Dm_Hrm_Workday>> GetPagingAsync<Dm_Hrm_Workday>(Dictionary<string, object>? parameters = null)
        {
            try
            {
                List<Dm_Hrm_Workday> entities = new List<Dm_Hrm_Workday>();
                if (string.IsNullOrEmpty(TableName))
                {
                    throw new Exception("TableName is not defined.");
                }
                var getCommand = await GetConditions(parameters);
                // 1. Định nghĩa SQL
                string sql = @$"
                    SELECT DISTINCT 
                        ROW_NUMBER() OVER (ORDER BY {TableName}.{IdField} ASC) AS STT,
                        {TableName}.*
                    FROM {TableName}
                ";
                // 2. Thực hiện Phân trang và Lấy dữ liệu
                // SQL OFFSET/FETCH (Cần có ORDER BY để hoạt động)
                string orderByClause = $" ORDER BY {TableName}.ORDER_NUM ASC ";
                string pagingSql = $"{sql} {getCommand.sqlClause} {orderByClause} " +
                                   $"OFFSET @SKIP ROWS FETCH NEXT @TAKE ROWS ONLY";
                DbCommand cmd = getCommand.cmd;
                cmd.CommandText = pagingSql;
                // Tải dữ liệu bằng hàm chung
                entities = await _ftsMain.DbMain.LoadEntitiesAsync<Dm_Hrm_Workday>(cmd);
                return entities;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<PageView<Dm_Hrm_WorkdayModel>> GetWorkDayForLeaveAsync(Dictionary<string, object>? parameters = null)
        {
            try
            {
                string table = "Dm_Work";
                if (parameters == null) 
                {
                    parameters = new Dictionary<string, object>();
                }
                string values = (parameters.TryGetValue("values", out object? value_list) && value_list != null)
                    ? value_list.ToString()!
                    : string.Empty;
                string idlist = (parameters.TryGetValue("idlist", out object? prkey_list) && prkey_list != null)
                    ? prkey_list.ToString()!
                    : string.Empty;
                string? ArrWorkDay = (_ftsMain.systemVar.list.TryGetValue("LEAVE_ABOUT_HRM_WORKDAY", out object? valueWork) && valueWork != null) ? valueWork.ToString() : string.Empty;
                if (!string.IsNullOrEmpty(ArrWorkDay))
                {
                    if (!string.IsNullOrEmpty(idlist))
                    {
                        string[] ArrayId = (ArrWorkDay + "," + idlist).Split(',').Distinct().ToArray();
                        idlist = string.Join(",", ArrayId);
                    }
                    else
                    {
                        string[] ArrayId = ArrWorkDay.Split(',').Distinct().ToArray();
                        idlist = string.Join(",", ArrayId);
                    }
                }
                parameters["idlist"] = idlist;

                string CT7 = "Saturday_PM";
                List<Dm_Hrm_WorkdayModel> Items = new List<Dm_Hrm_WorkdayModel>();
                if (string.IsNullOrEmpty(table))
                {
                    throw new Exception("table is not defined.");
                }
                string sqlClause = string.Empty;
                DbCommand cmd = _ftsMain.DbMain.CreateCommand("");
                if (parameters != null && parameters.Count > 0)
                {
                    string Filter = (parameters.TryGetValue("Filter", out object? filter) && filter != null)
                        ? filter.ToString()!
                        : string.Empty;

                    string scriptFilter = string.Empty;
                    if (!string.IsNullOrEmpty(Filter))
                    {
                        scriptFilter = $@" AND {table}.WORKDAY_NAME like @FILTER ";
                    }
                    string sqlJoinlist = string.Empty;
                    //Inner Join danh sách PR_KEY
                    if (!string.IsNullOrEmpty(idlist))
                    {
                        sqlJoinlist = $@" Inner Join dbo.FUNCSplitToTable(@PR_KEY_STR) pr_key_str on {table}.{IdField} = pr_key_str.DataStr ";
                    }
                    sqlClause += $@"
                        {sqlJoinlist}
                        WHERE 1=1 {scriptFilter}
                    ";
                    _ftsMain.DbMain.AddParameter(cmd, "PR_KEY_STR", DbType.String, idlist);
                    _ftsMain.DbMain.AddParameter(cmd, "ArrWorkDay", DbType.String, ArrWorkDay ?? string.Empty);
                    _ftsMain.DbMain.AddParameter(cmd, "CT7_ID", DbType.String, CT7);
                    _ftsMain.DbMain.AddParameter(cmd, "FILTER", DbType.String, $@"%{Filter}%");
                }

                //var getCommand = await GetConditions(parameters);
                // 1. Định nghĩa SQL
                string sql = @$"
                    WITH OriginalData AS (
                        -- 1. Lấy dữ liệu thực tế từ bảng
                        SELECT WORKDAY_ID, WORKDAY_NAME, ORDER_NUM, LOT
                        FROM DM_HRM_WORKDAY
                    ),
                    FakeData AS (
                        -- 2. Logic: shouldAdd (Kiểm tra ArrWorkDay có trống hoặc chứa ID không)
                        SELECT 
                            @CT7_ID AS WORKDAY_ID, 
                            N'Chiều thứ 7' AS WORKDAY_NAME, 
                            6.2 AS ORDER_NUM, 
                            'LOT2' AS LOT 
                        WHERE (ISNULL(@ArrWorkDay, '') = '' OR ',' + @ArrWorkDay + ',' LIKE '%,' + @CT7_ID + ',%')
                    ),
                    {table} AS (
                        -- 3. Gộp bảng chính
                        SELECT * FROM OriginalData
    
                        UNION ALL
    
                        -- 4. Logic: !exists (Chỉ thêm dòng giả nếu WORKDAY_ID chưa có trong bảng chính)
                        SELECT f.* FROM FakeData f
                        WHERE NOT EXISTS (
                            SELECT 1 FROM OriginalData o WHERE o.WORKDAY_ID = f.WORKDAY_ID
                        )
                    )
                    SELECT DISTINCT ROW_NUMBER() OVER (ORDER BY ORDER_NUM ASC) AS STT, * FROM {table}
                ";
                string orderByClause = $" ORDER BY ORDER_NUM ASC ";
                string pagingSql = $"{sql} {sqlClause} {orderByClause} ";
                cmd.CommandText = pagingSql;
                // Tải dữ liệu bằng hàm chung
                Items = await _ftsMain.DbMain.LoadEntitiesAsync<Dm_Hrm_WorkdayModel>(cmd);

                foreach (var item in Items)
                {
                    item.WORKDAY_NAME = Translate("WORKDAY_NAME", item.WORKDAY_ID, item.WORKDAY_NAME);
                }

                var arrValues = values?.Split(',').Distinct() ?? Array.Empty<string>();
                var SelectedItems = Items.Where(x => arrValues.Contains(x.WORKDAY_ID)).ToList();
                return new PageView<Dm_Hrm_WorkdayModel>
                {
                    Total = Items.Count,
                    Items = Items,
                    SelectedItems = SelectedItems,
                };
            }
            catch (Exception)
            {
                throw;
            }
        }

        public string GetList_Working_Day(string leave_reason_id)
        {
            string sql = "select LIST_WORKING_DAY from DM_HR_LEAVE_REASON where LEAVE_REASON_ID = @LEAVE_REASON_ID ";
            DbCommand cmd = this._ftsMain.DbMain.CreateCommand(sql);
            this._ftsMain.DbMain.AddParameter(cmd, "LEAVE_REASON_ID", DbType.String, leave_reason_id);
            object? result = _ftsMain.DbMain.ExecuteScalar(cmd);
            if (result != null && result != DBNull.Value)
            {
                return result.ToString()!;
            }
            return string.Empty;
        }
        
    }
}
