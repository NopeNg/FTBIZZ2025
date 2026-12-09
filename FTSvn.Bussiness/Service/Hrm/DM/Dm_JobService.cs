using FTSvn.Data.Entities.Hrm.DM;
using FTSvn.Data.Repositories.Hrm.DM;
using Main;
using Main.Dtos;
using Main.Utilities;
using MapsterMapper;

namespace FTSvn.Bussiness.Service.Hrm.DM
{
    public class Dm_JobService : Service<Dm_Job>, IDm_JobService
    {
        private readonly IDm_JobRepository _repo;

        public Dm_JobService(IMapper mapper, IDm_JobRepository repository) : base(repository, mapper)
        {
            _repo = repository;
        }
        public async Task<PageView<TView>> GetJobsPaging<TView>(GridRequest request) where TView : class, new()
        {
            PageView<TView> pageEntity = await _repo.GetJobsPagingAsync<TView>(request);
            return pageEntity;
        }
    }
}
