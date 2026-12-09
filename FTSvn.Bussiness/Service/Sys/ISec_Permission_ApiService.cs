using FTSvn.Bussiness.Service.Hrm.Sys;
using FTSvn.Data.Entities.Auth;
using FTSvn.Data.Entities.Hrm.Sys;
using FTSvn.Data.Entities.Sys;
using FTSvn.Data.Repositories.Hrm.Sys;
using FTSvn.Data.Repositories.Sys;
using Main;
using MapsterMapper;
using Share.Sys;

namespace FTSvn.Bussiness.Service.Sys
{
    public interface ISec_Permission_ApiService : IService<Sec_Permission_Api> 
    {
        Task<List<GroupPermMapping>> GetGroupPermMapping(string type);
    }

    public class Sec_Permission_ApiService : Service<Sec_Permission_Api>, ISec_Permission_ApiService
    {
        private readonly ISec_Permission_ApiRepository _repo;

        public Sec_Permission_ApiService(ISec_Permission_ApiRepository repo, IMapper mapper)
            : base(repo, mapper)
        {
            _repo = repo;
        }

        public async Task<List<GroupPermMapping>> GetGroupPermMapping(string type)
        {
            return await _repo.GetGroupPermMappingAsync(type);
        }
    }
}
