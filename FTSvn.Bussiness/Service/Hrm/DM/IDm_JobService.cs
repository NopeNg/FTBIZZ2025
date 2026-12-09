using FTSvn.Data.Entities.Hrm.DM;
using Main;
using Main.Dtos;
using Main.Utilities;
using Share.Hrm.DM;

namespace FTSvn.Bussiness.Service.Hrm.DM
{
    public interface IDm_JobService : IService<Dm_Job>
    {
        Task<PageView<TView>> GetJobsPaging<TView>(GridRequest request) where TView : class, new();
    }
}
