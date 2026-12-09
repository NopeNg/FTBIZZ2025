using Main.Dtos;
using Main.Utilities;
using Share.Incosaf;

namespace FTSvn.Bussiness.Service.Hrm.Hr
{
    public interface IHr_Employee_ContractService
    {
        Task<List<Employee_Contract_Model>> GetEmployeeContractAsync(string employeeId);

        Task<PageView<TView>> GetContractByUser<TView>(GridRequest request) where TView : class;
    }
}
