using FTSvn.Data.Entities.Hrm.DM;
using Main;
using Share.Hrm.DM;

namespace FTSvn.Bussiness.Service.Hrm.DM
{
    public interface IDm_Pr_Hr_OrganizationService : IService<Dm_Pr_Hr_Organization>
    {
        Task<List<PrOrgReload>> GetPrOrgReload();
    }
}
