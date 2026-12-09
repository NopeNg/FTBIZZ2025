using FTSvn.Data.Entities.JobTran;
using FTSvn.Data.Repositories.JobTran;
using Main;
using MapsterMapper;
using Share.JobTran;
using System;
using System.Collections.Generic;
using System.Text;

namespace FTSvn.Bussiness.Service.JobTran
{
    public interface IJob_TranService : IService<Job_Tran>
    {
        Task<List<JobTranReload>> GetAllActiveAsync();
    }

    public class Job_TranService : Service<Job_Tran>, IJob_TranService
    {
        private readonly IJob_TranRepository _repo;
        public Job_TranService(IJob_TranRepository repo, IMapper mapper)
            : base(repo, mapper)
        {
            _repo = repo;
        }
        public async Task<List<JobTranReload>> GetAllActiveAsync()
        {
            return await _repo.GetAllActiveAsync();
        }
    }

}
