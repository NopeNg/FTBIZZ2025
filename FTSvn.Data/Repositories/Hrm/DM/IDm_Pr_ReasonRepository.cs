using FTSvn.Data.Entities.Hrm.DM;
using Main;
using Main.Dtos;
using Main.Utilities;

namespace FTSvn.Data.Repositories.Hrm.DM
{
    public interface IDm_Pr_ReasonRepository : IRepository<Dm_Pr_Reason>
    {
        Task<PageView<TView>> GetReasonByUser<TView>(GridRequest request) where TView : class;
    }
}