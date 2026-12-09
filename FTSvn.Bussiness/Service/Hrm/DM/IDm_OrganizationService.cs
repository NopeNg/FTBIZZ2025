using FTSvn.Data.Entities.Hrm.DM;
using FTSvn.Data.Repositories.Hrm.Dm;
using FTSvn.Data.Repositories.Hrm.DM;
using Main;
using MapsterMapper;
using Share.Hrm.DM;
using System;
using System.Collections.Generic;
using System.Text;

namespace FTSvn.Bussiness.Service.Hrm.DM
{
    public interface IDm_OrganizationService : IService<Dm_Organization>
    {
        Task<List<OrgReload>> GetOrgReload();
    }
    public class Dm_OrganizationService : Service<Dm_Organization>, IDm_OrganizationService
    {

        public Dm_OrganizationService(IDm_OrganizationRepository repository, IMapper mapper) 
            : base(repository, mapper)
        {

        }
        public async Task<List<OrgReload>> GetOrgReload()
        {
            if(_repository is IDm_OrganizationRepository repo)
            {
                return await repo.GetOrgReload();
            }
            return new List<OrgReload>();
        }
    }
}
