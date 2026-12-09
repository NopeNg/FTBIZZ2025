using FTSvn.Data.Entities.JobTran;
using Main;
using Share.JobTran;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace FTSvn.Data.Repositories.JobTran
{
    public interface IJT_Branch_StepRepository : IRepository<JT_Branch_Step> {
        Task<List<BranchStepReload>> GetAllActiveAsync();
    }

    public class JT_Branch_StepRepository : Repository<JT_Branch_Step>, IJT_Branch_StepRepository
    {
        public JT_Branch_StepRepository(FTSMain FtsMain) : base(FtsMain) { }

        public async Task<List<BranchStepReload>> GetAllActiveAsync()
        {
            var entities = new List<BranchStepReload>();
            if (string.IsNullOrEmpty(TableName))
            {
                throw new Exception("TableName is not defined.");
            }
            // 1. Định nghĩa SQL
            string sql = @$" 
                SELECT BRANCH_ID, STEP_STATUS, ROLE_ID, STEP_TYPE, LIST_ORDER, IS_OVER_STEP, IS_DEFAUT, IS_ACTIVE, IS_REQUIRE, IS_SEND_EMAIL, IS_SEND_FCM, IS_ZALO, IS_WECOM, LIST_EMAIL_CC, IS_ATTACH_FILE
                FROM JT_BRANCH_STEP 
                ORDER BY BRANCH_ID, LIST_ORDER ASC
            ";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            entities = await _ftsMain.DbMain.LoadEntitiesAsync<BranchStepReload>(cmd);
            return entities;
        }
    }
}
