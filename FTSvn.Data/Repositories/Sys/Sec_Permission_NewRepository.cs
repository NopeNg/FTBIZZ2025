using FTSvn.Data.Entities.Hrm.Sys;
using Main;
using System.Collections.Generic;
using System.Data.Common;
using System.Data;
using System.Threading.Tasks;

namespace FTSvn.Data.Repositories.Hrm.Sys
{

    public class Sec_Permission_NewRepository : Repository<Sec_Permission_New>, ISec_Permission_NewRepository
    {
        public Sec_Permission_NewRepository(FTSMain ftsMain) : base(ftsMain) { }

        protected override Task<(string sqlClause, DbCommand cmd)> GetConditions(Dictionary<string, object>? parameters)
        {
            string wheresql = string.Empty;
            DbCommand cmd = _ftsMain.DbMain.CreateCommand("");

            if (parameters != null && parameters.Count > 0)
            {
                int Skip = (parameters.TryGetValue("Skip", out object? skip) && skip is int valueskip) ? valueskip : 0;
                int Take = (parameters.TryGetValue("Take", out object? take) && take is int valuetake) ? valuetake : 0;
                string idlist = (parameters.TryGetValue("idlist", out object? prkey_list) && prkey_list != null) ? prkey_list.ToString()! : string.Empty;
                string values = (parameters.TryGetValue("values", out object? value_list) && value_list != null) ? value_list.ToString()! : string.Empty;
                string Filter = (parameters.TryGetValue("Filter", out object? filter) && filter != null) ? filter.ToString()! : string.Empty;

                string scriptFilter = $" AND {TableName}.ACTIVE = 1 ";

                if (!string.IsNullOrEmpty(Filter))
                    scriptFilter += $" AND {TableName}.FUNCTION_ID LIKE @FILTER ";

                wheresql = $@"
                    {this.GetSqlIdList(idlist)}
                    WHERE 1=1 {scriptFilter}
                ";

                if (!string.IsNullOrEmpty(idlist))
                    _ftsMain.DbMain.AddParameter(cmd, "PR_KEY_STR", DbType.String, idlist);

                if (!string.IsNullOrEmpty(values))
                    _ftsMain.DbMain.AddParameter(cmd, "PR_KEY_VALUE", DbType.String, values);

                _ftsMain.DbMain.AddParameter(cmd, "SKIP", DbType.Int32, Skip);
                _ftsMain.DbMain.AddParameter(cmd, "TAKE", DbType.Int32, Take);
                _ftsMain.DbMain.AddParameter(cmd, "FILTER", DbType.String, $"%{Filter}%");
            }

            return Task.FromResult((wheresql, cmd));
        }
    }
}