using Share.Hrm.Hr;
using Share.Incosaf;

namespace FTSvn.Bussiness.Service.Hrm.Hr
{
    public interface IHr_Employee_EContractService
    {
        Task<List<Hr_Employee_EcontractModel>> GetEmployeeEContractAsync(string employeeId);
    }
}
