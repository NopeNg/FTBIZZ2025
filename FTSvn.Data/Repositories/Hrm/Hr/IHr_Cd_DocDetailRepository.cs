using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using Main.Dtos;
using Main.Utilities;

namespace FTSvn.Data.Repositories.Hrm.Hr
{
    public interface IHr_Cd_DocDetailRepository : IRepository<Hr_Cd_DocDetail>
    {
        Task<PageView<TView>> GetDocDetailByUser<TView>(GridRequest request) where TView : class;
    }
}