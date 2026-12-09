using FTSvn.Data.Entities.Asset;
using FTSvn.Data.Entities.Asset.DanhMuc;
using Main;
using Share.Asset;
using Share.Hrm.DM;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace FTSvn.Data.Repositories.Asset.DanhMuc
{
    public interface IAsm_Dm_Assets_GroupRepository : IRepository<Asm_Dm_Assets_Group>
    {
        Task<List<Asm_Dm_Assets_GroupModel>> GetListAssetGroup();
    }

    public class Asm_Dm_Assets_GroupRepository : Repository<Asm_Dm_Assets_Group>, IAsm_Dm_Assets_GroupRepository
    {
        public Asm_Dm_Assets_GroupRepository(FTSMain FtsMain) : base(FtsMain) { }
        public async Task<List<Asm_Dm_Assets_GroupModel>> GetListAssetGroup()
        {
            string sql = "SELECT GROUP_ID, GROUP_NAME FROM ASM_DM_ASSETS_GROUP WHERE ACTIVE = 1 ORDER BY ORDER_NUMBER";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            return await _ftsMain.DbMain.LoadEntitiesAsync<Asm_Dm_Assets_GroupModel>(cmd);
        }
    }
}
