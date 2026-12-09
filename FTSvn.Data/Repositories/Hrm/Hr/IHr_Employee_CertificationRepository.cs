using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using Main.Dtos;
using Main.Utilities;
using Share.Hrm.Hr;

namespace FTSvn.Data.Repositories.Hrm.Hr
{
    public interface IHr_Employee_CertificationRepository : IRepository<Hr_Employee_Certification>
    {
        Task<PageView<TView>> GetCertificationByUser<TView>(GridRequest request) where TView : class;
    }
}
