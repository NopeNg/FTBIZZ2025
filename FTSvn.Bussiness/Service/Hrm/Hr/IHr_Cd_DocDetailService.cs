using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using Main.Dtos;
using Main.Utilities;

namespace FTSvn.Bussiness.Service.Hrm.Hr
{
    public interface IHr_Cd_DocDetailService : IService<Hr_Cd_DocDetail>
    {
        Task<PageView<TView>> GetDocDetailByUser<TView>(GridRequest request) where TView : class;
    }
}