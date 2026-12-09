using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using Main.Dtos;
using Main.Utilities;

namespace FTSvn.Bussiness.Service.Hrm.Hr
{
    public interface IHr_Employee_EducationService : IService<Hr_Employee_Education>
    {
        Task<PageView<TView>> GetEduByUser<TView>(GridRequest request) where TView : class;
    }
}
