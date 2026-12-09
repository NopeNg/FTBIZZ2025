using FTSvn.Data.Entities.Hrm.Hr;
using FTSvn.Data.Repositories.Hrm.Hr;
using Main.Dtos;
using Main.Utilities;
using MapsterMapper;

namespace FTSvn.Bussiness.Service.Hrm.Hr
{
    public class Hrm_Job_Desc_Position_LevelService : Service<Hrm_Job_Desc_Position_Level>, IHrm_Job_Desc_Position_LevelService
    {
        public Hrm_Job_Desc_Position_LevelService(
            IMapper mapper,
            IHrm_Job_Desc_Position_LevelRepository repository) : base(repository, mapper)
        {
        }

        public async Task<PageView<TView>> GetJobDescByUser<TView>(GridRequest request) where TView : class
        {
            if (_repository is IHrm_Job_Desc_Position_LevelRepository pitRepository)
            {
                return await pitRepository.GetJobDescByUser<TView>(request);
            }
            return new PageView<TView>();
        }
    }
}
