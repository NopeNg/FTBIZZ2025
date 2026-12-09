using FTSvn.Data.Entities.JobTran;
using Main;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace FTSvn.Data.Repositories.JobTran
{
    public interface IJT_BranchRepository : IRepository<JT_Branch> {
        Task<List<TView>> GetAllActiveAsync<TView>() where TView : class;
    }
    public class JT_BranchRepository : Repository<JT_Branch>, IJT_BranchRepository
    {
        public JT_BranchRepository(FTSMain FtsMain) : base(FtsMain) { }

        public async Task<List<TView>> GetAllActiveAsync<TView>() where TView : class
        {
            var entities = new List<TView>();
            if (string.IsNullOrEmpty(TableName))
            {
                throw new Exception("TableName is not defined.");
            }
            // 1. Định nghĩa SQL
            string sql = @$" 
                SELECT BRANCH_ID, JOB_TRAN_ID, BRANCH_ORDER, CONDITION, LINQ_CONDITION
                FROM {TableName} 
                WHERE ACTIVE = 1
                ORDER BY JOB_TRAN_ID, BRANCH_ORDER DESC";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            entities = await _ftsMain.DbMain.LoadEntitiesAsync<TView>(cmd);
            return entities;
        }
    }
}
