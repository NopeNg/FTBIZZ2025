/*
 * Date Created: 27/11/2025
 * Created By: bao.nguyen
 * Email: bao.nguyen@ftsvn.com
 */
using Microsoft.Extensions.Configuration;
using System.Data.Common;
using System.Data;
using System.Reflection;
using Microsoft.Data.SqlClient;
namespace Main
{
    public class FTSMain
    {
        public readonly DbMain DbMain;
        public readonly DBFTSERP DBFTSERP;
        public SystemVar systemVar { get; }
        public readonly IConfiguration _configuration;
        public readonly ISystemVarCacheService _sysVarCacheService;
        public bool IsMultiSite => DbMain.IsMultiSite;
        public int WorkStationId => DbMain.WorkStationId;
        public FTSMain(IConfiguration configuration, ISystemVarCacheService sysVarService)
        {
            DbMain = new DbMain(configuration);
            DBFTSERP = new DBFTSERP(configuration);
            systemVar = new SystemVar(this);
            _sysVarCacheService = sysVarService;
            _configuration = configuration;
        }

        public async Task RunFTSMain()
        {
            systemVar.list = await _sysVarCacheService.GetSystemVar();
        }
    }
}
