using FTSvn.Data.Entities.Sys;
using FTSvn.Data.Repositories.Sys;
using Main;
using MapsterMapper;
using Share.Sys;
using System;
using System.Collections.Generic;
using System.Text;

namespace FTSvn.Bussiness.Service.Sys
{
    public interface ISys_Cache_TrackerService : IService<Sys_Cache_Tracker>
    {
        Task<List<TrackerReload>> GetTrackerReload();
    }
    public class Sys_Cache_TrackerService : Service<Sys_Cache_Tracker>, ISys_Cache_TrackerService
    {
        public Sys_Cache_TrackerService(ISys_Cache_TrackerRepository repo, IMapper mapper)
            : base(repo, mapper)
        {

        }
        public async Task<List<TrackerReload>> GetTrackerReload()
        {
            if (_repository is ISys_Cache_TrackerRepository repository)
            {
                return await repository.GetCacheTrackerReload();
            }
            return new List<TrackerReload>();
        }
    }
}
