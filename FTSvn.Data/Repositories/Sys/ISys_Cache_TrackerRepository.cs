using FTSvn.Data.Entities.Sys;
using Main;
using Share.Sys;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace FTSvn.Data.Repositories.Sys
{
    public interface ISys_Cache_TrackerRepository : IRepository<Sys_Cache_Tracker>
    {
        Task<List<TrackerReload>> GetCacheTrackerReload();
    }
    public class Sys_Cache_TrackerRepository : Repository<Sys_Cache_Tracker>, ISys_Cache_TrackerRepository
    {
        public Sys_Cache_TrackerRepository(FTSMain FtsMain) : base(FtsMain) { }

        public async Task<List<TrackerReload>> GetCacheTrackerReload()
        {
            var datalist = new List<TrackerReload>();
            if (string.IsNullOrEmpty(TableName))
            {
                throw new Exception("TableName is not defined.");
            }
            // 1. Định nghĩa SQL
            string sql = $"SELECT * FROM {TableName}";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            datalist = await _ftsMain.DbMain.LoadEntitiesAsync<TrackerReload>(cmd);
            return datalist;
        }
    }
}
