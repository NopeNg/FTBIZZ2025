using FTSvn.Data.Entities.JobTran;
using FTSvn.Data.Repositories;
using FTSvn.Data.Repositories.JobTran;
using FTSvn.Data.Repositories.Sys;
using Main;
using MapsterMapper;
using Share.JobTran;
using Share.Sys;
using System;
using System.Collections.Generic;
using System.Text;

namespace FTSvn.Bussiness.Service.JobTran
{
    public interface IJT_BranchService : IService<JT_Branch> {
        Task<List<JT_BranchModel>> GetAllActiveAsync();
    }
    public class JT_BranchService : Service<JT_Branch>, IJT_BranchService
    {
        private readonly IJT_BranchRepository _repo;
        public JT_BranchService(IJT_BranchRepository repo, IMapper mapper)
            : base(repo, mapper)
        {
            _repo = repo;
        }
        public async Task<List<JT_BranchModel>> GetAllActiveAsync()
        {
            return await _repo.GetAllActiveAsync<JT_BranchModel>();
        }
    }
}
