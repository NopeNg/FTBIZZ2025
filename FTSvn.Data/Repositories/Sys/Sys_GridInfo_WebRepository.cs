using FTSvn.Data.Entities.Hrm.Hr;
using FTSvn.Data.Entities.Sys;
using FTSvn.Data.Repositories.Hrm.Hr;
using Main;
using Main.Utilities;
using Share.Constants;
using Share.Sys;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTSvn.Data.Repositories.Sys
{
    public class Sys_GridInfo_WebRepository : Repository<Sys_GridInfo_Web>, ISys_GridInfo_WebRepository
    {
        public Sys_GridInfo_WebRepository(FTSMain FtsMain) : base(FtsMain) { }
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
                string idmenu = (parameters.TryGetValue("idmenu", out object? idm) && idm != null)
                    ? idm.ToString()!
                    : string.Empty;
                string gridlist = (parameters.TryGetValue("gridlist", out object? grid_list) && grid_list != null)
                    ? grid_list.ToString()!
                    : string.Empty;

                string GridScript = string.IsNullOrEmpty(gridlist) 
                    ? string.Empty 
                    : @$"Inner Join dbo.FUNCSplitToTable(@GRID_STR) grid_str on {TableName}.GRID_NAME = grid_str.DataStr";
                wheresql += $@"
                    {this.GetSqlIdList(idlist)}
                    {GridScript}
                    WHERE {TableName}.MENU_ID != ''
                ";

                if (!string.IsNullOrEmpty(idmenu))
                {
                    wheresql += $@" AND {TableName}.MENU_ID = @MENU_ID ";
                }
                
                _ftsMain.DbMain.AddParameter(cmd, "PR_KEY_STR", DbType.String, idlist);
                _ftsMain.DbMain.AddParameter(cmd, "MENU_ID", DbType.String, idmenu);
                _ftsMain.DbMain.AddParameter(cmd, "GRID_STR", DbType.String, gridlist);
                _ftsMain.DbMain.AddParameter(cmd, "SKIP", DbType.Int32, Skip);
                _ftsMain.DbMain.AddParameter(cmd, "TAKE", DbType.Int32, Take);
            }
            return Task.FromResult((wheresql, cmd));
        }

        public async Task<Dictionary<string, SchemaTypeModel>> GetSchemaToTable(string tablename)
        {
            var tempCache = new Dictionary<string, SchemaTypeModel>(StringComparer.OrdinalIgnoreCase);
            string sql = $@"
                SELECT
                   COLUMN_NAME as ColumnName,
                   DATA_TYPE as DataType,
                   (
		                CASE DATA_TYPE 
		                WHEN 'date' THEN '9999-12-31'
		                WHEN 'smalldatetime' THEN '2079-06-06 23:59:59'
		                WHEN 'datetime' THEN '9999-12-31 23:59:59.997'
		                WHEN 'datetime2' THEN '9999-12-31 23:59:59.9999999'
		                ELSE CAST(CHARACTER_MAXIMUM_LENGTH AS VARCHAR(100))
		                END 
	                ) as MaxLength
                FROM   INFORMATION_SCHEMA.COLUMNS
                WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = @TABLE_NAME AND DATA_TYPE IN('varchar', 'char', 'nchar', 'nvarchar','date','smalldatetime','datetime','datetime2')";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "TABLE_NAME", DbType.String, tablename);
            List<SchemaTypeModel> entities = await _ftsMain.DbMain.LoadEntitiesAsync<SchemaTypeModel>(cmd);
            if (entities != null)
            {
                foreach (var row in entities)
                {
                    if(row.ColumnName != null)
                        tempCache[row.ColumnName] = row;
                }
            }
            return tempCache;
        }

    }
}
