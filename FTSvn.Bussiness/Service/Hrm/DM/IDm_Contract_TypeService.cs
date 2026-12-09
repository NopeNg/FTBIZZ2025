using FTSvn.Data.Entities.Hrm.DM;
using Main;
using Main.Dtos;
using Main.Utilities;

namespace FTSvn.Bussiness.Service.Hrm.DM
{
    public interface IDm_Contract_TypeService : IService<Dm_Contract_Type>
    {
        Task<PageView<TView>> GetContractTypeByUser<TView>(GridRequest request) where TView : class;
    }
}