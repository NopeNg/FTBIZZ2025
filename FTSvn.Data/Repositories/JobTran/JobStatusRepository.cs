using Main;
using Main.Dtos;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;
using FTSvn.Data.Entities.JobTran;
using FTSvn.Data.Entities.Hrm.Hr;
using Share.JobTran;

namespace FTSvn.Data.Repositories.JobTran
{
    public interface IJobStatusRepository : IRepository<Job_Tran_Status> {}
    public class JobStatusRepository : Repository<Job_Tran_Status>, IJobStatusRepository
    {
        public JobStatusRepository(FTSMain FtsMain) : base(FtsMain) {}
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
                string Status = (parameters.TryGetValue("Status", out object? status) && status != null)
                    ? status.ToString()!
                    : string.Empty;
                wheresql += $@"
                    {this.GetSqlIdList(idlist)}
                    WHERE 1=1
                ";
                _ftsMain.DbMain.AddParameter(cmd, "PR_KEY_STR", DbType.String, idlist);
                _ftsMain.DbMain.AddParameter(cmd, "SKIP", DbType.Int32, Skip);
                _ftsMain.DbMain.AddParameter(cmd, "TAKE", DbType.Int32, Take);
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
        public override async Task<List<Job_Tran_Status>> GetPagingAsync<Job_Tran_Status>(Dictionary<string, object>? parameters = null)
        {
            try
            {
                List<Job_Tran_Status> entities = new List<Job_Tran_Status>();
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
                string orderByClause = $" ORDER BY {TableName}.{IdField} ASC ";
                string pagingSql = $"{sql} {getCommand.sqlClause} {orderByClause} " +
                                   $"OFFSET @SKIP ROWS FETCH NEXT @TAKE ROWS ONLY";
                DbCommand cmd = getCommand.cmd;
                cmd.CommandText = pagingSql;
                // Tải dữ liệu bằng hàm chung
                entities = await _ftsMain.DbMain.LoadEntitiesAsync<Job_Tran_Status>(cmd);
                return entities;
            }
            catch (Exception)
            {
                throw;
            }
        }

    }
}
