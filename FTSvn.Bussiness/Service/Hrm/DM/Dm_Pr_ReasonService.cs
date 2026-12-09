using FTSvn.Data.Entities.Hrm.DM;
using FTSvn.Data.Repositories.Hrm.DM;
using Main.Dtos;
using Main.Utilities;
using MapsterMapper;

namespace FTSvn.Bussiness.Service.Hrm.DM
{
    public class Dm_Pr_ReasonService : Service<Dm_Pr_Reason>, IDm_Pr_ReasonService
    {
        public Dm_Pr_ReasonService(
            IMapper mapper,
            IDm_Pr_ReasonRepository repository) : base(repository, mapper)
        {
        }

        public async Task<PageView<TView>> GetReasonByUser<TView>(GridRequest request) where TView : class
        {
            if (_repository is IDm_Pr_ReasonRepository reasonRepository)
            {
                return await reasonRepository.GetReasonByUser<TView>(request);
            }
            return new PageView<TView>();
        }
    }
}