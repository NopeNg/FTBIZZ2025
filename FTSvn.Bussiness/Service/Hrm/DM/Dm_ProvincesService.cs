using FTSvn.Data.Entities.Hrm.DM;
using FTSvn.Data.Repositories.Hrm.Dm;
using Main;
using Main.Dtos;
using Main.Utilities;
using MapsterMapper;

namespace FTSvn.Bussiness.Service.Hrm.DM
{
    public class Dm_ProvincesService : Service<Dm_Provinces>, IDm_ProvincesService
    {
        private readonly IDm_ProvincesRepository _repo;

        public Dm_ProvincesService(IMapper mapper,IDm_ProvincesRepository repository) : base(repository, mapper)
        {
            _repo = repository;
        }

    }
}
