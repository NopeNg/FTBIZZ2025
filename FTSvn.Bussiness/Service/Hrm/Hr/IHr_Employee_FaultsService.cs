using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using Main.Dtos;
using Main.Utilities;
namespace FTSvn.Bussiness.Service.Hrm.Hr 
{ 
    public interface IHr_Employee_FaultsService : IService<Hr_Employee_Faults> 
    { 
        Task<PageView<TView>> GetFaultsByUser<TView>(GridRequest request) where TView : class; 
    } 
}