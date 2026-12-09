using FTSvn.Data.Entities.JobTran;
using FTSvn.Data.Repositories;
using FTSvn.Data.Repositories.JobTran;
using Main;
using MapsterMapper;
using Share.JobTran;
using System;
using System.Collections.Generic;
using System.Text;

namespace FTSvn.Bussiness.Service.JobTran
{
    public interface IJT_Branch_StepService : IService<JT_Branch_Step> {
        Task<List<BranchStepReload>> GetAllActiveAsync();
    }
    public class JT_Branch_StepService : Service<JT_Branch_Step>, IJT_Branch_StepService
    {
        private readonly IJT_Branch_StepRepository _repo;
        public JT_Branch_StepService(IJT_Branch_StepRepository repo, IMapper mapper)
            : base(repo, mapper)
        {
            _repo = repo;
        }
        public async Task<List<BranchStepReload>> GetAllActiveAsync()
        {
            return await _repo.GetAllActiveAsync();
        }
    }
}
