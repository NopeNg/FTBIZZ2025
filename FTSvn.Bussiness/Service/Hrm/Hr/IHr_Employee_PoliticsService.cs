using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using Main.Dtos;
using Main.Utilities;
namespace FTSvn.Bussiness.Service.Hrm.Hr 
{ 
    public interface IHr_Employee_PoliticsService : IService<Hr_Employee_Politics> 
    { 
        Task<PageView<TView>> GetPoliticsByUser<TView>(GridRequest request) where TView : class; 
    } 
}
