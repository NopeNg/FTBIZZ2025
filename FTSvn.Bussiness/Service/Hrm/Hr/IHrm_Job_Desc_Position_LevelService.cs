using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using Main.Dtos;
using Main.Utilities;

namespace FTSvn.Bussiness.Service.Hrm.Hr
{
    public interface IHrm_Job_Desc_Position_LevelService : IService<Hrm_Job_Desc_Position_Level>
    {
        Task<PageView<TView>> GetJobDescByUser<TView>(GridRequest request) where TView : class;
    }
}
