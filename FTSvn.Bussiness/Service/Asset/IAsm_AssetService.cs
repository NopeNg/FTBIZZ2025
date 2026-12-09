using FTSvn.Data.Entities.Asset;
using Main;
using Share.Asset;
using Share.Incosaf;
using System;
using System.Collections.Generic;
using System.Text;

namespace FTSvn.Bussiness.Service.Asset
{
    public interface IAsm_AssetService : IService<Asm_Assets>
    {
        //Task<PageView<Dm_Hrm_WorkdayModel>> GetDm_WorkDay(Dictionary<string, object>? parameters = null);
        Task<Asm_AssetsModel> GetAssetsAsync(string Asset_ID);

        Task<List<Asm_AssetsModel>> GetListAssetAsync();
    }
}
