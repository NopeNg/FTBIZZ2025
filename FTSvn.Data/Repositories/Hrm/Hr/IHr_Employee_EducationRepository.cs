using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using Main.Dtos;
using Main.Utilities;
using Share.Hrm.Hr;

namespace FTSvn.Data.Repositories.Hrm.Hr
{
    public interface IHr_Employee_EducationRepository : IRepository<Hr_Employee_Education>
    {
        Task<PageView<TView>> GetEduByUser<TView>(GridRequest request) where TView : class;
    }
}
