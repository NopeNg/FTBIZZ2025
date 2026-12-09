using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using Main.Dtos;
using Main.Utilities;
namespace FTSvn.Bussiness.Service.Hrm.Hr 
{ 
    public interface IHr_Employee_RewardsService : IService<Hr_Employee_Rewards> 
    { 
        Task<PageView<TView>> GetRewardsByUser<TView>(GridRequest request) where TView : class; 
    } 
}