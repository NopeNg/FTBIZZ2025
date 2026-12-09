using FTSvn.Data.Entities.JobTran;
using Main;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTSvn.Data.Repositories.JobTran
{
    public interface IJob_Tran_File_AttachRepository : IRepository<Job_Tran_File_Attach> 
    {
        Task<List<Job_Tran_File_Attach>> GetFileAttach(string frkeyRef, string JobTranId);
    }
    public class Job_Tran_File_AttachRepository : Repository<Job_Tran_File_Attach>, IJob_Tran_File_AttachRepository
    {
        public Job_Tran_File_AttachRepository(FTSMain FtsMain) : base(FtsMain) { }

        public async Task<List<Job_Tran_File_Attach>> GetFileAttach(string frkeyRef, string JobTranId)
        {
            string sql = $@" SELECT * FROM JOB_TRAN_FILE_ATTACH WHERE FR_KEY_REFERENCE = @STR_REF AND JOB_TRAN_ID = @JOB_TRAN_ID ";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "STR_REF", DbType.String, frkeyRef);
            _ftsMain.DbMain.AddParameter(cmd, "JOB_TRAN_ID", DbType.String, JobTranId);
            var datalist = await _ftsMain.DbMain.LoadEntitiesAsync<Job_Tran_File_Attach>(cmd);
            return datalist;
        }
    }
}
