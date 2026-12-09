using FTSvn.Data.Entities.Hrm.DM;
using FTSvn.Data.Repositories.Hrm.DM;
using Main.Dtos;
using Main.Utilities;
using MapsterMapper;

namespace FTSvn.Bussiness.Service.Hrm.DM
{
    public class Dm_Contract_TypeService : Service<Dm_Contract_Type>, IDm_Contract_TypeService
    {
        public Dm_Contract_TypeService(
            IMapper mapper,
            IDm_Contract_TypeRepository repository) : base(repository, mapper)
        {
        }

        public async Task<PageView<TView>> GetContractTypeByUser<TView>(GridRequest request) where TView : class
        {
            if (_repository is IDm_Contract_TypeRepository contractTypeRepository)
            {
                return await contractTypeRepository.GetContractTypeByUser<TView>(request);
            }
            return new PageView<TView>();
        }
    }
}