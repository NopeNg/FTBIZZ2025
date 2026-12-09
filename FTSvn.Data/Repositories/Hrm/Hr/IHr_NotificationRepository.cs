using FTSvn.Data.Entities.Hrm.Hr;
using Main;

namespace FTSvn.Data.Repositories.Hrm.Hr
{
    public interface IHr_NotificationRepository : IRepository<Hr_Notification>
    {
        Task<List<string>> GetTopImageLinksAsync(string employeeId);
    }
}
