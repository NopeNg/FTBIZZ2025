using FTSvn.Data.Entities.Hrm.Hr;
using FTSvn.Data.Repositories;
using FTSvn.Data.Repositories.Hrm.Hr;
using Main;
using Main.Dtos;
using MapsterMapper;
using Share.Hrm.Hr;

namespace FTSvn.Bussiness.Service.Hrm
{
    public interface IHr_NotificationService : IService<Hr_Notification>
    {
        Task<List<string>> GetTopImageLinksAsync(string employeeId);

    }

    public class Hr_NotificationService : Service<Hr_Notification>, IHr_NotificationService
    {
        public Hr_NotificationService(IHr_NotificationRepository repository, IMapper mapper)
             : base(repository, mapper)
        {

        }

        public override async Task<PageView<TView>> GetAllPaging<TView>(Dictionary<string, object>? parameters = null)
        {
            PageView<TView> pagedData = await _repository.GetAllPagingAsync<TView>(parameters);
            return pagedData;
        }
        public async Task<List<string>> GetTopImageLinksAsync(string employeeId)
        {
            if (_repository is IHr_NotificationRepository repo)
            {
                return await repo.GetTopImageLinksAsync(employeeId);
            }
            return new List<string>();
        }
    }
}
