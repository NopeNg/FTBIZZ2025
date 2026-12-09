using FTSvn.Bussiness.Service.Sys;
using FTSvn.Data.Entities.Sys;
using FTSvn.Data.Repositories.Sys;
using Main;
using Main.Utilities;
using MapsterMapper;
using Share.Sys;

namespace FTSvn.Bussiness.Service.Sys
{
    public class Sys_App_ConfigService : Service<Sys_App_Config>, ISys_App_ConfigService
    {
        public Sys_App_ConfigService(ISys_App_ConfigRepository repository, IMapper mapper)
            : base(repository, mapper)
        {
        }

        public async Task<string?> GetConfigAsync(string appId, bool isDecrypt = false)
        {
            if (string.IsNullOrWhiteSpace(appId))
                return null;

            var configModel = await _repository.GetById<SysAppConfigModel>(appId);
            if (configModel == null || string.IsNullOrEmpty(configModel.CONFIG))
                return configModel?.CONFIG;

            if (isDecrypt)
            {
                return Functions.Decrypt(configModel.CONFIG);
            }

            return configModel.CONFIG;
        }
    }
}
