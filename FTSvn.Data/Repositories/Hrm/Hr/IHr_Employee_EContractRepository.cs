using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using Share.Hrm.Hr;
using Share.Incosaf;

namespace FTSvn.Data.Repositories.Hrm.Hr
{
    public interface IHr_Employee_EContractRepository : IRepository<Hr_Employee_Econtract>
    {
        Task<List<Hr_Employee_EcontractModel>> GetEmployeeEContractAsync(string employeeId);
    }
}
