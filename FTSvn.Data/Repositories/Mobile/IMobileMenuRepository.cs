using FTSvn.Data.Entities.JobTran;
using FTSvn.Data.Entities.Mobile;
using Main;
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
    public interface IMobileMenuRepository : IRepository<Mobile_Menu>
    {
        Task<List<MobileMenuModelWithGroup>> GetMenusByUserGroupAsync(string userGroupId);//, string? permisionType = null);
    }
}
