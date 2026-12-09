using FTSvn.Data.Entities.Hrm.DM;
using Main;
using Share.Hrm.DM;

namespace FTSvn.Data.Repositories.Hrm.Dm
{
    public interface IDm_Pr_Hr_OrganizationRepository : IRepository<Dm_Pr_Hr_Organization>
    {
        Task<List<PrOrgReload>> GetPrOrgReload();
    }
}
