using FTSvn.Data.Entities.Hrm.DM;
using Main;
using Share.Hrm.DM;

namespace FTSvn.Bussiness.Service.Hrm.DM
{
    public interface IDm_Address_VersionService : IService<Dm_Address_Version>
    {
        Task<List<Dm_Address_VersionModel>> GetAddressVersionsAsync();
    }
}
