using FTSvn.Bussiness.Service.Sys;
using FTSvn.Data.Entities;
using FTSvn.Data.Repositories;
using Main;
using Main.Dtos;
using MapsterMapper;
using Share.Mobile;

namespace FTSvn.Bussiness.Service
{
    public class MobileMenuGroupService : Service<MobileMenuGroup>, IMobileMenuGroupService
    {
        public MobileMenuGroupService(IMobileMenuGroupRepository repository, IMapper mapper)
            : base(repository, mapper)
        {

        }

        public override async Task<List<TView>> GetAll<TView>(Dictionary<string, object>? parameters = null)
        {
            return await _repository.GetAll<TView>(parameters);
        }

        public override async Task<PageView<TView>> GetAllPaging<TView>(Dictionary<string, object>? parameters = null)
        {
            return await _repository.GetAllPagingAsync<TView>(parameters);
        }

        public override async Task<PageView<TView>> GetPagingItems<TView>(Dictionary<string, object>? parameters = null)
        {
            return await _repository.GetPagingItemsAsync<TView>(parameters);
        }
    }
}
