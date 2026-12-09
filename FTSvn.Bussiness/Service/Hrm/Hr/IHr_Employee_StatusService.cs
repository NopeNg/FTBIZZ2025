using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using Main.Dtos;
using Main.Utilities;
using Share.Hrm.Hr;

namespace FTSvn.Bussiness.Service.Hrm.Hr
{
    public interface IHr_Employee_StatusService : IService<Hr_Employee_Status>
    {
        Task<PageView<TView>> GetStatusByUser<TView>(GridRequest request) where TView : class;
    }
}
