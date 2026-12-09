using FTSvn.Data.Entities.Hrm.Sys;
using FTSvn.Data.Repositories.Hrm.Sys;
using Main;
using Main.Dtos;
using MapsterMapper;
using Share.Sys;

namespace FTSvn.Bussiness.Service.Hrm.Sys
{
    public class Sec_Permission_NewService : Service<Sec_Permission_New>, ISec_Permission_NewService
    {

        public Sec_Permission_NewService(ISec_Permission_NewRepository repository, IMapper mapper)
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