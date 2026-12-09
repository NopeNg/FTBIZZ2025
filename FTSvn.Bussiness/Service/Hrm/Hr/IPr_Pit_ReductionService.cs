using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using Main.Dtos;
using Main.Utilities;

namespace FTSvn.Bussiness.Service.Hrm.Hr
{
    public interface IPr_Pit_ReductionService : IService<Pr_Pit_Reduction>
    {
        Task<PageView<TView>> GetPitByUser<TView>(GridRequest request) where TView : class;
    }
}
