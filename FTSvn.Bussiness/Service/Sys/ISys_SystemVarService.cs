using FTSvn.Data.Entities.Sys;
using FTSvn.Data.Repositories.Sys;
using Main;
using MapsterMapper;
using Share.Sys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTSvn.Bussiness.Service.Sys
{
    public interface ISys_SystemVarService : IService<Sys_SystemVar>
    {
        Task<List<SystemVarReload>> GetSystemVarReload();
    }

    public class Sys_SystemVarService : Service<Sys_SystemVar>, ISys_SystemVarService
    {
        public Sys_SystemVarService(ISys_SystemVarRepository repo, IMapper mapper)
            : base(repo, mapper)
        {

        }
        public async Task<List<SystemVarReload>> GetSystemVarReload()
        {
            if(_repository is ISys_SystemVarRepository repository)
            {
                return await repository.GetSystemVarReload();
            }
            return new List<SystemVarReload>();
        }
    }
}
