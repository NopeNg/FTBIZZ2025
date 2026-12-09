using FTSvn.Data.Entities.Sys;
using Main;
using Share.Sys;

namespace FTSvn.Bussiness.Service.Sys
{
    public interface ISys_App_ConfigService : IService<Sys_App_Config>
    {
        Task<string?> GetConfigAsync(string appId, bool isDecrypt = false);
    }
}
