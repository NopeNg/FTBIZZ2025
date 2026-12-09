using FTSvn.Data.Entities.Hrm.DM;
using Main;
using Share.Hrm.DM;
using System.Data;
using System.Data.Common;

namespace FTSvn.Data.Repositories.Hrm.Dm
{
    public class Dm_Pr_Hr_OrganizationRepository : Repository<Dm_Pr_Hr_Organization>, IDm_Pr_Hr_OrganizationRepository
    {
        public Dm_Pr_Hr_OrganizationRepository(FTSMain ftsMain) : base(ftsMain) { }

        public async Task<List<PrOrgReload>> GetPrOrgReload()
        {
            string sql = @" 
                SELECT PR_ORG.*,
                    CASE
                        WHEN '''' + PR_ORGANIZATION_ID +'''' = PR_LIST_CHILD_ORGANIZATION_ID THEN
                            CAST(0 AS BIT)
                        ELSE
                            CAST(1 AS BIT)
                    END AS IS_CHILDREN
                FROM UView_PrHrOrganizationParent PR_ORG 
                ORDER BY INDEX_VIEW, PR_ORGANIZATION_NAME ";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            List<PrOrgReload> items = await _ftsMain.DbMain.LoadEntitiesAsync<PrOrgReload>(cmd);
            return items;
        }

    }
}
