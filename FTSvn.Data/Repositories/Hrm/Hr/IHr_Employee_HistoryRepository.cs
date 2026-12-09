using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using Main.Dtos;
using Main.Utilities;

namespace FTSvn.Data.Repositories.Hrm.Hr
{
    public interface IHr_Employee_HistoryRepository : IRepository<Hr_Employee_History>
    {
        Task<PageView<TView>> GetHistoryByUser<TView>(GridRequest request) where TView : class;
    }
}
