using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using Main.Dtos;
using Main.Utilities;

namespace FTSvn.Data.Repositories.Hrm.Hr
{
    public interface IHr_Employee_StatusRepository : IRepository<Hr_Employee_Status>
    {
        Task<PageView<TView>> GetStatusByUser<TView>(GridRequest request) where TView : class;
    }
}
