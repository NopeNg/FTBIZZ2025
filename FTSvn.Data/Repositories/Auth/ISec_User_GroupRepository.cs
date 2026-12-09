using FTSvn.Data.Entities.Auth;
using Main;
using Share.Auth;
using Share.JobTran;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace FTSvn.Data.Repositories.Auth
{
    public interface ISec_User_GroupRepository : IRepository<Sec_User_Group>
    {
        Task<List<UserGroupReload>> GetAllActiveAsync();
    }
    public class Sec_User_GroupRepository : Repository<Sec_User_Group>, ISec_User_GroupRepository
    {
        public Sec_User_GroupRepository(FTSMain FtsMain) : base(FtsMain) { }

        public async Task<List<UserGroupReload>> GetAllActiveAsync()
        {
            var datalist = new List<UserGroupReload>();
            if (string.IsNullOrEmpty(TableName))
            {
                throw new Exception("TableName is not defined.");
            }
            // 1. Định nghĩa SQL
            string sql = @$" 
                SELECT *  FROM SEC_USER_GROUP WHERE ACTIVE = 1
            ";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            datalist = await _ftsMain.DbMain.LoadEntitiesAsync<UserGroupReload>(cmd);
            return datalist;
        }

    }
}
