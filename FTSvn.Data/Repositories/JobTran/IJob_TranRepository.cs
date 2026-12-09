using FTSvn.Data.Entities.JobTran;
using Main;
using Share.JobTran;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace FTSvn.Data.Repositories.JobTran
{
    public interface IJob_TranRepository : IRepository<Job_Tran>
    {
        Task<List<JobTranReload>> GetAllActiveAsync();
    }
    public class Job_TranRepository : Repository<Job_Tran>, IJob_TranRepository
    {
        public Job_TranRepository(FTSMain FtsMain) : base(FtsMain) { }

        public async Task<List<JobTranReload>> GetAllActiveAsync()
        {
            var entities = new List<JobTranReload>();
            if (string.IsNullOrEmpty(TableName))
            {
                throw new Exception("TableName is not defined.");
            }
            // 1. Định nghĩa SQL
            string sql = @$" 
                SELECT JOB_TRAN_ID, IS_CANCEL_FROM_APPROVED, IS_APPROVED_FROM_CANCEL, IS_ONLY_ONE_APPROVER, IS_USE_JT_BRANCH
                    FROM JOB_TRAN
                    WHERE ACTIVE = 1
            ";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            entities = await _ftsMain.DbMain.LoadEntitiesAsync<JobTranReload>(cmd);
            return entities;
        }
    }
}
