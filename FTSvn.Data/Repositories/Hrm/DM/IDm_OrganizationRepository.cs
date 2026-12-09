using FTSvn.Data.Entities.Hrm.DM;
using FTSvn.Data.Repositories.Hrm.Dm;
using Main;
using Share.Hrm.DM;
using Share.JobTran;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;

namespace FTSvn.Data.Repositories.Hrm.DM
{
    public interface IDm_OrganizationRepository : IRepository<Dm_Organization>
    {
        Task<List<OrgReload>> GetOrgReload();
    }
    public class Dm_OrganizationRepository : Repository<Dm_Organization>, IDm_OrganizationRepository
    {
        public Dm_OrganizationRepository(FTSMain ftsMain) : base(ftsMain) { }
        
        public async Task<List<OrgReload>> GetOrgReload()
        {
            string sql = @" EXEC Usp_GetOrgForAPI ";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            List<OrgReload> items = await _ftsMain.DbMain.LoadEntitiesAsync<OrgReload>(cmd);
            return items;
        }
    }
}
