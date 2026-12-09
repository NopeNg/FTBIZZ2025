using FTSvn.Data.Entities.Auth;
using FTSvn.Data.Entities.Sys;
using Main;
using Share.Sys;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;

namespace FTSvn.Data.Repositories.Sys
{
    public interface ISec_Permission_ApiRepository : IRepository<Sec_Permission_Api>
    {
        Task<List<GroupPermMapping>> GetGroupPermMappingAsync(string type);
    }

    public class Sec_Permission_ApiRepository : Repository<Sec_Permission_Api>, ISec_Permission_ApiRepository
    {
        public Sec_Permission_ApiRepository(FTSMain FtsMain) : base(FtsMain) { }

        public async Task<List<GroupPermMapping>> GetGroupPermMappingAsync(string type)
        {
            string sql = $@" 
                SELECT USER_GROUP_ID, FUNCTION_ID
                FROM SEC_PERMISSION_API A
                WHERE ACTIVE = 1 AND PERMISSION_TYPE = @PERMISSION_TYPE
            ";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "PERMISSION_TYPE", DbType.String, type);
            List<GroupPermMapping> result = await _ftsMain.DbMain.LoadEntitiesAsync<GroupPermMapping>(cmd);
            return result;
        }

    }
}
