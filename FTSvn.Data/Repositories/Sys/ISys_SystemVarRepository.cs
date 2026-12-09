using FTSvn.Data.Entities.Sys;
using Main;
using Share.Hrm.DM;
using Share.Sys;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace FTSvn.Data.Repositories.Sys
{
    public interface ISys_SystemVarRepository : IRepository<Sys_SystemVar>
    {
        Task<List<SystemVarReload>> GetSystemVarReload();
    }
    public class Sys_SystemVarRepository : Repository<Sys_SystemVar>, ISys_SystemVarRepository
    {
        public Sys_SystemVarRepository(FTSMain FtsMain) : base(FtsMain) { }

        public async Task<List<SystemVarReload>> GetSystemVarReload()
        {
            var datalist = new List<SystemVarReload>();
            if (string.IsNullOrEmpty(TableName))
            {
                throw new Exception("TableName is not defined.");
            }
            // 1. Định nghĩa SQL
            string sql = $"SELECT VAR_NAME, VAR_VALUE FROM {TableName}";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            datalist = await _ftsMain.DbMain.LoadEntitiesAsync<SystemVarReload>(cmd);
            return datalist;
        }
    }
}
