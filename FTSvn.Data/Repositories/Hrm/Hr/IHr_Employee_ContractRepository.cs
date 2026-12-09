using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using Main.Dtos;
using Main.Utilities;
using Share.Incosaf;

namespace FTSvn.Data.Repositories.Hrm.Hr
{
    public interface IHr_Employee_ContractRepository : IRepository<Hr_Employee_Contract>
    {
        Task<List<Employee_Contract_Model>> GetEmployeeContractAsync(string employeeId);

        Task<PageView<TView>> GetContractByUser<TView>(GridRequest request) where TView : class;
    }
}
