//using AutoMapper;
using FTSvn.Bussiness.Service.Hrm;
using FTSvn.Data.Entities.Hrm.Hr;
using FTSvn.Data.Entities.JobTran;
using FTSvn.Data.Entities.Mobile;
using FTSvn.Data.Repositories.JobTran;
using Main;
using Main.Dtos;
using MapsterMapper;
using Share.JobTran;
using Share.Mobile;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTSvn.Bussiness.Service.JobTran
{
    public interface IMobileMenuService : IService<Mobile_Menu>
    {
        Task<List<MobileMenuGroupSection>> GetGroupedMenusByUserGroupAsync(string userGroupId);
    }
}
