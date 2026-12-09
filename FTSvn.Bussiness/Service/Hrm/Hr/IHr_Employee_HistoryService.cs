using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using Main.Dtos;
using Main.Utilities;
namespace FTSvn.Bussiness.Service.Hrm.Hr 
{ 
    public interface IHr_Employee_HistoryService : IService<Hr_Employee_History> 
    { 
        Task<PageView<TView>> GetHistoryByUser<TView>(GridRequest request) where TView : class; 
    } 
}
