using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using Main.Dtos;
using Main.Utilities;

namespace FTSvn.Data.Repositories.Hrm.Hr
{
    public interface IHr_Profile_ExitRepository : IRepository<Hr_Profile_Exit>
    {
        Task<PageView<TView>> GetProfileByUser<TView>(GridRequest request) where TView : class;
    }
}
