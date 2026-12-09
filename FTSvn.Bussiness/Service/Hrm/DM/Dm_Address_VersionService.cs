using FTSvn.Data.Entities.Hrm.DM;
using FTSvn.Data.Repositories.Hrm.DM;
using Main;
using MapsterMapper;
using Share.Hrm.DM;

namespace FTSvn.Bussiness.Service.Hrm.DM
{
    public class Dm_Address_VersionService : Service<Dm_Address_Version>, IDm_Address_VersionService
    {
        private readonly IDm_Address_VersionRepository _repo;
        public Dm_Address_VersionService(IMapper mapper,IDm_Address_VersionRepository repository) : base(repository, mapper)
        {
            _repo = repository;
        }
        public async Task<List<Dm_Address_VersionModel>> GetAddressVersionsAsync()
        {
            return await _repo.GetAddressVersionsAsync();
        }
    }
}
