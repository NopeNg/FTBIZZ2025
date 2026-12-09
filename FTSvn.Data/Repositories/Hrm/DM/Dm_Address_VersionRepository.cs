using FTSvn.Data.Entities.Hrm.DM;
using Main;
using Share.Hrm.DM;
using System.Data.Common;

namespace FTSvn.Data.Repositories.Hrm.DM
{
    public class Dm_Address_VersionRepository : Repository<Dm_Address_Version>, IDm_Address_VersionRepository
    {
        public Dm_Address_VersionRepository(FTSMain ftsMain) : base(ftsMain)
        {
        }
        public async Task<List<Dm_Address_VersionModel>> GetAddressVersionsAsync()
        {
            string sql = "SELECT VERSION_ID, VERSION_NAME FROM DM_ADDRESS_VERSION WHERE ACTIVE = 1 ORDER BY LIST_ORDER, VERSION_ID";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            return await _ftsMain.DbMain.LoadEntitiesAsync<Dm_Address_VersionModel>(cmd);
        }
    }
}
