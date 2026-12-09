using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using Main.Dtos;
using Main.Utilities;

namespace FTSvn.Data.Repositories.Hrm.Hr
{
    public interface IHr_Employee_Emergency_ContactRepository :IRepository<Hr_Employee_Emergency_Contact>
    {
        Task<PageView<TView>> GetContactByUser<TView>(GridRequest request) where TView : class;
    }
}
