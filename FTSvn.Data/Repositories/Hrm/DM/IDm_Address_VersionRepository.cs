using FTSvn.Data.Entities.Hrm.DM;
using Main;
using Share.Hrm.DM;

namespace FTSvn.Data.Repositories.Hrm.DM
{
    public interface IDm_Address_VersionRepository : IRepository<Dm_Address_Version>
    {
        Task<List<Dm_Address_VersionModel>> GetAddressVersionsAsync();
    }
}
