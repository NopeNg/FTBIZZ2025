using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using Main.Dtos;
using Main.Utilities;

namespace FTSvn.Data.Repositories.Hrm.Hr
{

    public interface IHr_Employee_HealthRepository : IRepository<Hr_Employee_Health>
    {
        Task<PageView<TView>> GetHealthByUser<TView>(GridRequest request) where TView : class;
    }
}
