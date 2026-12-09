using FTSvn.Data.Entities.Hrm.Leave;
using FTSvn.Data.Entities.JobTran;
using Main;
using Main.Dtos;
using Main.Extensions;
using Main.Utilities;
using Share.Hrm.Hr;
using Share.Hrm.Leave;
using Share.JobTran;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTSvn.Data.Repositories.Hrm.Leave
{
    public class Dm_Hr_Leave_ReasonRepository : Repository<Dm_Hr_Leave_Reason>, IDm_Hr_Leave_ReasonRepository
    {
        public Dm_Hr_Leave_ReasonRepository(FTSMain FtsMain) : base(FtsMain)
        {

        }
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
                bool IsWeb = (parameters.TryGetValue("IsWeb", out object? isWeb) && isWeb is bool valueIsWeb)
                    ? valueIsWeb
                    : false;

                string scriptFilter = string.Empty;
                scriptFilter += $@" AND {TableName}.ACTIVE = 1 ";
                if (IsWeb)
                {
                    scriptFilter += $@" AND {TableName}.ACTIVE_WEB = 1 ";
                }
                if (!string.IsNullOrEmpty(Filter))
                {
                    scriptFilter = $@" AND {TableName}.LEAVE_REASON_NAME like @FILTER ";
                }
                wheresql += $@"
                    {this.GetSqlIdList(idlist)}
                    WHERE 1=1 {scriptFilter}
                ";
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
        //public override async Task<List<Dm_Hr_Leave_Reason>> GetPagingAsync<Dm_Hr_Leave_Reason>(Dictionary<string, object>? parameters = null)
        //{
        //    try
        //    {
        //        List<Dm_Hr_Leave_Reason> entities = new List<Dm_Hr_Leave_Reason>();
        //        if (string.IsNullOrEmpty(TableName))
        //        {
        //            throw new Exception("TableName is not defined.");
        //        }
        //        var getCommand = await GetConditions(parameters);
        //        // 1. Định nghĩa SQL
        //        string sql = @$"
        //            SELECT DISTINCT 
        //                ROW_NUMBER() OVER (ORDER BY {TableName}.{IdField} ASC) AS STT,
        //                {TableName}.*
        //            FROM {TableName}
        //        ";
        //        // 2. Thực hiện Phân trang và Lấy dữ liệu
        //        // SQL OFFSET/FETCH (Cần có ORDER BY để hoạt động)
        //        string orderByClause = $" ORDER BY {TableName}.{IdField} ASC ";
        //        string pagingSql = $"{sql} {getCommand.sqlClause} {orderByClause} " +
        //                           $"OFFSET @SKIP ROWS FETCH NEXT @TAKE ROWS ONLY";
        //        DbCommand cmd = getCommand.cmd;
        //        cmd.CommandText = pagingSql;
        //        // Tải dữ liệu bằng hàm chung
        //        entities = await _ftsMain.DbMain.LoadEntitiesAsync<Dm_Hr_Leave_Reason>(cmd);
        //        return entities;
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}


        public async Task<PageView<TView>> GetLeaveResasonForDay<TView>(GridRequest request) where TView : class
        {
            request.Table = TableName;

            if (string.IsNullOrWhiteSpace(request.SortDefault))
            {
                request.SetDefaultSort($"{request.Table}.STT_WEB ASC");
            }

            SqlDbCommand getCommand = await request.Where<TView>(_ftsMain, (sqlCommand) =>
            {
                string wheresql = $@" WHERE ACTIVE = 1 and IS_LEAVE =1  AND UNIT_MEASUREMENT <> 'BY_HOUR'";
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
        public async Task<Dictionary<string, string>> GetDict_WorkingDay()
        {
            string sql = "select LEAVE_REASON_ID, LIST_WORKING_DAY from DM_HR_LEAVE_REASON ";
            DbCommand cmd = this._ftsMain.DbMain.CreateCommand(sql);
            List<Dm_Hr_Leave_ReasonModel> listdata = await _ftsMain.DbMain.LoadEntitiesAsync<Dm_Hr_Leave_ReasonModel>(cmd);
            Dictionary<string, string> dict = new(listdata.Count, StringComparer.OrdinalIgnoreCase);
            foreach (var item in listdata)
            {
                if (!string.IsNullOrEmpty(item.LEAVE_REASON_ID))
                {
                    dict[item.LEAVE_REASON_ID] = item.LIST_WORKING_DAY ?? string.Empty;
                }
            }
            return dict;
        }
    }
}
