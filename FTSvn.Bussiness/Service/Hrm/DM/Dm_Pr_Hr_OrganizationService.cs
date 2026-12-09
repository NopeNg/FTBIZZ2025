using FTSvn.Data.Entities.Hrm.DM;
using FTSvn.Data.Repositories.Hrm.Dm;
using FTSvn.Data.Repositories.Hrm.DM;
using Main;
using MapsterMapper;
using Share.Hrm.DM;

namespace FTSvn.Bussiness.Service.Hrm.DM
{
    public class Dm_Pr_Hr_OrganizationService : Service<Dm_Pr_Hr_Organization>, IDm_Pr_Hr_OrganizationService
    {
        private readonly IDm_Pr_Hr_OrganizationRepository _repo;

        public Dm_Pr_Hr_OrganizationService(IMapper mapper,IDm_Pr_Hr_OrganizationRepository repository) : base(repository, mapper)
        {
            _repo = repository;
        }
        
        public async Task<List<PrOrgReload>> GetPrOrgReload()
        {
            if (_repository is IDm_Pr_Hr_OrganizationRepository repo)
            {
                return await repo.GetPrOrgReload();
            }
            return new List<PrOrgReload>();
        }

    }
}
