using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using Main.Dtos;
using Main.Utilities;

namespace FTSvn.Data.Repositories.Hrm.Hr
{
    public interface IHr_Employee_RewardsRepository : IRepository<Hr_Employee_Rewards>
    {
        Task<PageView<TView>> GetRewardsByUser<TView>(GridRequest request) where TView : class;
    }
}