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
    public interface IJT_Role_SetupService : IService<JT_Role_Setup> {
        Task<List<RoleSetupReload>> GetAllActiveAsync();
    }
    public class JT_Role_SetupService : Service<JT_Role_Setup>, IJT_Role_SetupService
    {
        private readonly IJT_Role_SetupRepository _repo;
        public JT_Role_SetupService(IJT_Role_SetupRepository repo, IMapper mapper)
            : base(repo, mapper)
        {
            _repo = repo;
        }
        public async Task<List<RoleSetupReload>> GetAllActiveAsync()
        {
            return await _repo.GetAllActiveAsync();
        }
    }
}
