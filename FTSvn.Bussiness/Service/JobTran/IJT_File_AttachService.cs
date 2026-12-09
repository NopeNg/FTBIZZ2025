using FTSvn.Data.Entities.JobTran;
using FTSvn.Data.Repositories.JobTran;
using Main;
using MapsterMapper;
using Share.JobTran;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;

namespace FTSvn.Bussiness.Service.JobTran
{
    public interface IJT_File_AttachService : IService<Job_Tran_File_Attach>
    {
        Task<List<Job_Tran_File_Attach>> GetFileAttachAsync(string frkeyRef, string jobTranId);
    }
    public class JT_File_AttachService : Service<Job_Tran_File_Attach>, IJT_File_AttachService
    {
        //private readonly Job_Tran_File_AttachRepository _repo;
        public JT_File_AttachService(IJob_Tran_File_AttachRepository repo, IMapper mapper)
            : base(repo, mapper)
        {
            //_repo = repo;
        }
        public async Task<List<Job_Tran_File_Attach>> GetFileAttachAsync(string frkeyRef, string jobTranId)
        {
            return _repository is IJob_Tran_File_AttachRepository repo
                ? await repo.GetFileAttach(frkeyRef, jobTranId)
                : new List<Job_Tran_File_Attach>();
        }
    }
}
