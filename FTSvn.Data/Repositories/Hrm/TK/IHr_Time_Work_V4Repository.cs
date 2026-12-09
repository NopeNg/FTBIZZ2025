using FTSvn.Data.Entities.Hrm.TK;
using Main;
using Main.Dtos;
using Main.Utilities;
using System.Threading.Tasks;

namespace FTSvn.Data.Repositories.Hrm.TK
{
    public interface IHr_Time_Work_V4Repository : IRepository<Hr_Time_Work_V4>
    {
        Task<List<TView>> GetSummaryAsync<TView>(GridRequest request) where TView : class;
        Task<string?> GetVirtualTimeWorkTypeIdAsync();
    }
}
