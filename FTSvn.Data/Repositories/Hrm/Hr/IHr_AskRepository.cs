using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using Main.Dtos;
using Main.Utilities;

namespace FTSvn.Data.Repositories.Hrm.Hr
{
    public interface IHr_AskRepository : IRepository<Hr_Ask>
    {
        Task<PageView<TView>> GetHrAskData<TView>(GridRequest request) where TView : class;
    }
}
