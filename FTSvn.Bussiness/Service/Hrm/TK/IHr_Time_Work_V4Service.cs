using FTSvn.Data.Entities.Hrm.TK;
using Main;
using Main.Dtos;
using Main.Utilities;
using System.Threading.Tasks;

namespace FTSvn.Bussiness.Service.Hrm.TK
{
    public interface IHr_Time_Work_V4Service : IService<Hr_Time_Work_V4>
    {
        Task<List<TView>> ReadByUser<TView>(GridRequest request) where TView : class, new();
    }
}
