using FTSvn.Data.Entities.Hrm.Hr;
using FTSvn.Data.Entities.JobTran;
using FTSvn.Data.Entities.Mobile;
using Main;
using Main.Utilities;
using Share.Auth;
using Share.Mobile;
using Share.Sys;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTSvn.Data.Repositories.Mobile
{
    public class MobileMenuRepository : Repository<Mobile_Menu>, IMobileMenuRepository
    {
        public MobileMenuRepository(FTSMain ftsMain) : base(ftsMain) { }
        public async Task<List<MobileMenuModelWithGroup>> GetMenusByUserGroupAsync(string userGroup)//, string? permisionType = null)
        {
            const string sql = @"
                SELECT DISTINCT
                    mm.MENU_ID,
                    mm.MENU_CODE,
                    mm.MENU_TITLE,
                    mm.MENU_ICON,
                    mm.MENU_COLOR,
                    mm.DEEP_LINK,
                    mm.GROUP_ID,
                    mm.PROJECT_ID,
                    mm.MODULE_ID,
                    mm.MENU_TYPE,
                    mm.MENU_ORDER,
                    mm.ACTIVE,
                    ISNULL(g.GROUP_TITLE, N'Khác') AS GROUP_TITLE,
                    p.PERMISSION_TYPE
                FROM [dbo].[MOBILE_MENU] mm
                INNER JOIN [dbo].[SEC_PERMISSION_NEW] p ON p.FUNCTION_ID = mm.MENU_ID
                    AND p.USER_GROUP_ID IN (SELECT DataStr FROM dbo.FUNCSplitToTable(@USER_GROUP))
                    AND p.PERMISSION_TYPE = 'MOBILE'
                INNER JOIN [dbo].[MOBILE_MENU_GROUP] g ON g.GROUP_ID = mm.GROUP_ID
                WHERE mm.ACTIVE = 1 
                  AND p.ACTIVE = 1
                  AND p.IS_VIEW = 1
                ORDER BY mm.GROUP_ID, mm.MENU_ORDER ASC;";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "USER_GROUP", DbType.String, userGroup?.Trim() ?? string.Empty);
            List<MobileMenuModelWithGroup> items = await _ftsMain.DbMain.LoadEntitiesAsync<MobileMenuModelWithGroup>(cmd);
            return items;
        }
    }
}