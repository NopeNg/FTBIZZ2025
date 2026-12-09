using FTSvn.Data.Entities.Auth;
using Main;

namespace FTSvn.Data.Repositories.Auth
{
    public class Sys_Password_HistoryRepository : Repository<Sys_Password_History>, ISys_Password_HistoryRepository
    {
        public Sys_Password_HistoryRepository(FTSMain FtsMain) : base(FtsMain) { }
    }
}
