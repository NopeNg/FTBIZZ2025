using FTSvn.Data.Entities.JobTran;
using Main;
using Share.JobTran;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace FTSvn.Data.Repositories.JobTran
{
    public interface IJT_Role_SetupRepository : IRepository<JT_Role_Setup> {
        Task<List<RoleSetupReload>> GetAllActiveAsync();
    }
    public class JT_Role_SetupRepository : Repository<JT_Role_Setup>, IJT_Role_SetupRepository
    {
        public JT_Role_SetupRepository(FTSMain FtsMain) : base(FtsMain) { }

        public async Task<List<RoleSetupReload>> GetAllActiveAsync()
        {
            var entities = new List<RoleSetupReload>();
            if (string.IsNullOrEmpty(TableName))
            {
                throw new Exception("TableName is not defined.");
            }
            // 1. Định nghĩa SQL
            string sql = @$" 
                SELECT JOB_TRAN_ID, ROLE_ID, IS_SEND_EMAIL, IS_SEND_FCM, IS_ZALO, IS_WECOM 
                FROM JT_ROLE_SETUP
            ";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            entities = await _ftsMain.DbMain.LoadEntitiesAsync<RoleSetupReload>(cmd);
            return entities;
        }
    }
}
