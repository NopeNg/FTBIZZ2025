using FTSvn.Data.Entities.Auth;
using FTSvn.Data.Repositories.Auth;
using Main;
using MapsterMapper;
using Microsoft.Extensions.Configuration;
using Share.Auth;
using Share.JobTran;
using System;
using System.Collections.Generic;
using System.Text;

namespace FTSvn.Bussiness.Service.Auth
{
    public interface ISec_User_GroupService : IService<Sec_User_Group>
    {
        Task<List<UserGroupReload>> GetAllActiveAsync();
    }
    public class Sec_User_GroupService : Service<Sec_User_Group>, ISec_User_GroupService
    {
        public Sec_User_GroupService(ISec_User_GroupRepository repository, IMapper mapper)
            : base(repository, mapper)
        {

        }
        public async Task<List<UserGroupReload>> GetAllActiveAsync()
        {
            if (_repository is ISec_User_GroupRepository repo)
            {
                return await repo.GetAllActiveAsync();
            }
            return new List<UserGroupReload>();
        }
    }
}
