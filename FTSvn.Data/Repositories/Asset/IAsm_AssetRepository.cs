using FTSvn.Data.Entities.Asset;
using Main;
using Share.Asset;
using System;
using System.Collections.Generic;
using System.Text;

namespace FTSvn.Data.Repositories.Asset
{
    public interface IAsm_AssetRepository : IRepository<Asm_Assets>
    {
        Task<Asm_AssetsModel> GetAssetsAsync(string Asset_ID);

        Task<List<Asm_AssetsModel>> GetListAssetAsync();

    }
}
