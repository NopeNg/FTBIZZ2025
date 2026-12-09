using FTSvn.Bussiness.Service.Hrm.DM;
using FTSvn.Data.Entities.Hrm.DM;
using FTSvn.Data.Repositories.Hrm.DM;
using Main;
using Main.Dtos;
using Main.Utilities;
using MapsterMapper;
using Share.Hrm.DM;
using System.Text.RegularExpressions;

namespace FTSvn.Bussiness.Service.Hrm.DM
{
    public class Dm_DistrictsService : Service<Dm_Districts>, IDm_DistrictsService
    {
        private readonly IDm_DistrictsRepository _repo;

        public Dm_DistrictsService(IMapper mapper, IDm_DistrictsRepository repository) 
            : base(repository, mapper)
        {
            _repo = repository;
        }
        

    }
}
