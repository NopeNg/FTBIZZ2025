using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using Main.Dtos;
using Main.Utilities;

namespace FTSvn.Data.Repositories.Hrm.Hr
{
    public interface IHrm_Job_Desc_Position_LevelRepository : IRepository<Hrm_Job_Desc_Position_Level>
    {
        Task<PageView<TView>> GetJobDescByUser<TView>(GridRequest request) where TView : class;
    }
}
