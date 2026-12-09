using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using Main.Dtos;
using Main.Utilities;
using Share.Hrm.Hr;

namespace FTSvn.Data.Repositories.Hrm.Hr
{
    public interface IHr_Training_EmployeeRepository : IRepository<Hr_Training_Employee>
    {
        Task<PageView<TView>> GetTrainingByUser<TView>(GridRequest request) where TView : class;
    }
}
