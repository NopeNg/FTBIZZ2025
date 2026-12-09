using FTSvn.Data.Entities.Auth;
using Main;
using Main.Utilities;
using Share.Auth;
using System.Data;
using System.Data.Common;

namespace FTSvn.Data.Repositories.Auth
{
    public interface IMobileConfigRepository : IRepository<Mobile_Config>
    {
        Task<MobileConfigViewModel> CheckInfoCustomer(string customerId, string password);
    }
    public class MobileConfigRepository : Repository<Mobile_Config>, IMobileConfigRepository
    {
        public MobileConfigRepository(FTSMain FtsMain) : base(FtsMain){}

        public async Task<MobileConfigViewModel> CheckInfoCustomer(string customerId, string password)
        {
            try
            {
                List<MobileConfigViewModel> item = new List<MobileConfigViewModel>();
                string sql = $@"SELECT CUSTOMER_ID,
                                       CUSTOMER_NAME,
                                       CUSTOMER_TAX,
                                       CUSTOMER_URL,
                                       USER_API,
                                       PASS_API,
                                       CAST('' AS NVARCHAR(MAX)) LIST_MENU,
                                       CAST('' AS NVARCHAR(MAX)) TOKEN,
                                       IMG_LOGO,
                                       GS_FIREBASE_ANDROID,
                                       GS_FIREBASE_IOS
                                FROM MOBI_CONFIG_API_CUSTOMER
                                WHERE ACTIVE = 1
                                AND CUSTOMER_ID = @CUSTOMER_ID
                                AND PASSWORD = @PASSWORD";
                DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
                _ftsMain.DbMain.AddParameter(cmd, "@CUSTOMER_ID", DbType.String, customerId.Trim());
                _ftsMain.DbMain.AddParameter(cmd, "@PASSWORD", DbType.String,  Functions.Encrypt(password.Trim()));
                item = await _ftsMain.DbMain.LoadEntitiesAsync<MobileConfigViewModel>(cmd);
                return item.FirstOrDefault() ?? new MobileConfigViewModel();

            }
            catch (Exception)
            {
                throw;
            }
            
        }
    }
}
