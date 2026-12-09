using Main;
using Main.Dtos;
using Main.Utilities;
using Share.Incosaf;
using FTSvn.Data.Entities.Hrm.Hr;

namespace FTSvn.Bussiness.Service.Hrm.Hr
{
    public interface IHr_Employee_InfoService : IService<Hr_Employee_Info>
    {
        Task<PageView<TView>> GetEmployeeSub<TView>(GridRequest request) where TView : class;
    }
}