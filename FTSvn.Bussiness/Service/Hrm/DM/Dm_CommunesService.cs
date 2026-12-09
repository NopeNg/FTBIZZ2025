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
    public class Dm_CommunesService : Service<Dm_Communes>, IDm_CommunesService
    {
        private readonly IDm_CommunesRepository _repo;
        public Dm_CommunesService(IMapper mapper, IDm_CommunesRepository repository) : base(repository, mapper)
        {
            _repo = repository;
        }
        
    }
}
