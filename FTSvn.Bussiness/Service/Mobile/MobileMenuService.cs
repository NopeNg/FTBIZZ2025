//using AutoMapper;
using FTSvn.Bussiness.Service.Hrm;
using FTSvn.Data.Entities.Hrm.Hr;
using FTSvn.Data.Entities.JobTran;
using FTSvn.Data.Entities.Mobile;
using FTSvn.Data.Repositories.JobTran;
using FTSvn.Data.Repositories.Mobile;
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
    public class MobileMenuService : Service<Mobile_Menu>, IMobileMenuService
    {
        private readonly IMobileMenuRepository _repo;

        public MobileMenuService(IMobileMenuRepository repository, IMapper mapper) : base(repository, mapper)
        {
            _repo = repository;
        }
        //public override async Task<List<TView>> GetAll<TView>(Dictionary<string, object>? parameters = null)
        //=> await _repo.GetAll<TView>(parameters);

        //public override async Task<PageView<TView>> GetAllPaging<TView>(Dictionary<string, object>? parameters = null)
        //    => await _repo.GetAllPagingAsync<TView>(parameters);

        //public override async Task<PageView<TView>> GetPagingItems<TView>(Dictionary<string, object>? parameters = null)
        //    => await _repo.GetPagingItemsAsync<TView>(parameters);

        //public override async Task<List<MobileMenuModel>> NewRow<MobileMenuModel>(Dictionary<string, object>? parameters = null)
        //{
        //    return await Task.FromResult(new List<MobileMenuModel>
        //    {
        //        new MobileMenuModel
        //        {
        //            MENU_ID    = string.Empty,
        //            MENU_CODE  = string.Empty,
        //            MENU_TITLE = string.Empty,
        //            MENU_ICON  = string.Empty,
        //            MENU_COLOR = string.Empty,
        //            DEEP_LINK  = string.Empty,
        //            GROUP_ID   = string.Empty,
        //            PROJECT_ID = string.Empty,
        //            MODULE_ID  = string.Empty,
        //            MENU_TYPE  = string.Empty,
        //            MENU_ORDER = 0,
        //            ACTIVE     = true,
        //        }
        //    });
        //}

        public async Task<int> Save(MobileMenuModel model)
        {
            if (string.IsNullOrWhiteSpace(model.MENU_ID))
                throw new Exception("MENU_ID không được để trống.");

            var existing = await _repo.GetById<MobileMenuModel>(model.MENU_ID);
            if (existing == null)
            {
                Mobile_Menu entity = _mapper.Map<Mobile_Menu>(model);
                return await _repo.Insert(entity);
            }
            else
            {
                Mobile_Menu entity = _mapper.Map<Mobile_Menu>(model);
                return await _repo.Update(entity);
            }
        }
        public async Task<List<MobileMenuGroupSection>> GetGroupedMenusByUserGroupAsync(string userGroupId)//, string? permisionType = null)
        {
            if (string.IsNullOrWhiteSpace(userGroupId))
                throw new ArgumentException("MSG_USER_GROUP_ID_EMPTY");
            List<MobileMenuModelWithGroup> menuList = await _repo.GetMenusByUserGroupAsync(userGroupId);//, permisionType);
            if (menuList == null || menuList.Count == 0)
            {
                return new List<MobileMenuGroupSection>();
            }
            // Gom nhóm theo GROUP_ID và GROUP_TITLE
            var groupedSections = menuList
                .GroupBy(m => new { m.GROUP_ID, m.GROUP_TITLE })
                .Select(group => new MobileMenuGroupSection
                {
                    GROUP_ID = group.Key.GROUP_ID ?? string.Empty,
                    GROUP_TITLE = group.Key.GROUP_TITLE ?? string.Empty,
                    MENUS = group.OrderBy(x => x.MENU_ORDER).Cast<MobileMenuModel>().ToList()
                })
                .ToList();

            return groupedSections;
        }
    }
}
