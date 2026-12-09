using FTSvn.Data.Entities.Asset;
using FTSvn.Data.Entities.Asset.DanhMuc;
using FTSvn.Data.Repositories.Asset;
using FTSvn.Data.Repositories.Asset.DanhMuc;
using Main;
using MapsterMapper;
using Share.Asset;
using System;
using System.Collections.Generic;
using System.Text;

namespace FTSvn.Bussiness.Service.Asset.DanhMuc
{
    public interface IAsm_Dm_Assets_GroupService : IService<Asm_Dm_Assets_Group>
    {

        Task<List<Asm_Dm_Assets_GroupModel>> GetListGroupAsync();
    }

    public class Asm_Dm_Assets_GroupService : Service<Asm_Dm_Assets_Group>, IAsm_Dm_Assets_GroupService
    {
        private readonly IAsm_Dm_Assets_GroupRepository _asmRepo;
        public Asm_Dm_Assets_GroupService(IAsm_Dm_Assets_GroupRepository repository, IMapper mapper) : base(repository, mapper)
        {
            _asmRepo = repository;
        }

        public async Task<List<Asm_Dm_Assets_GroupModel>> GetListGroupAsync()
        {
            return await _asmRepo.GetListAssetGroup();
        }
    }
}
