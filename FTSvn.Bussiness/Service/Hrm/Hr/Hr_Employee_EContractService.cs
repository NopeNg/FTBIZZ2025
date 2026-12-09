using FTSvn.Data.Entities.Hrm.Hr;
using FTSvn.Data.Repositories.Hrm.Hr;
using MapsterMapper;
using Share.Constants;
using Share.Hrm.Hr;
using Share.Incosaf;

namespace FTSvn.Bussiness.Service.Hrm.Hr
{
    public class Hr_Employee_EContractService : Service<Hr_Employee_Econtract>, IHr_Employee_EContractService
    {
        private readonly IHr_Employee_EContractRepository _repo;
        public Hr_Employee_EContractService(IHr_Employee_EContractRepository repository, IMapper mapper) : base(repository, mapper)
        {
            _repo = repository;
        }
        public async Task<List<Hr_Employee_EcontractModel>> GetEmployeeEContractAsync(string employeeId)
        {
            if (string.IsNullOrWhiteSpace(employeeId)) throw new Exception(SysErrors.EmployeeIdInvaid); 
            return await _repo.GetEmployeeEContractAsync(employeeId);
        }
    }
}
