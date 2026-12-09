using Main;
using Main.Dtos;
using Main.Utilities;
using Share.Incosaf;
using FTSvn.Data.Entities.Hrm.Hr;

namespace FTSvn.Data.Repositories.Hrm.Hr
{
    public interface IHr_Employee_InfoRepository : IRepository<Hr_Employee_Info>
    {
        Task<PageView<TView>> GetEmployeeSub<TView>(GridRequest request) where TView : class;
    }
}