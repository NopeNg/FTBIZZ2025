
using FTSvn.Data.Entities.Asset;
using FTSvn.Data.Repositories.Asset;
using FTSvn.Data.Repositories.Auth;
using Main;
using MapsterMapper;
using Share.Asset;
using Share.Incosaf;

namespace FTSvn.Bussiness.Service.Asset
{
   
    public class Asm_AssetService : Service<Asm_Assets>, IAsm_AssetService
    {
        private readonly IAsm_AssetRepository _asmRepo;
        public Asm_AssetService(IAsm_AssetRepository repository, IMapper mapper) : base(repository, mapper)
        {
            _asmRepo = repository;
        }
        public async Task<Asm_AssetsModel> GetAssetsAsync(string Asset_ID)
        {
            return await _asmRepo.GetAssetsAsync(Asset_ID);
        }
        //public async Task<List<Employee_Certification_Model>> GetEmployeeCertificationAsync(string employeeId)
        //{
        //    if (string.IsNullOrWhiteSpace(employeeId)) throw new ArgumentException(TranslateSys("MSG_ARGUMENT_INVALID", "Chưa truyền tham số ") + nameof(employeeId));
        //    return await _repo.GetEmployeeCertificationAsync(employeeId);
        //}

        public async Task<List<Asm_AssetsModel>> GetListAssetAsync()
        {
            return await _asmRepo.GetListAssetAsync();
        }
    }
}
