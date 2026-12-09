using FTSvn.Data.Entities.Hrm.Hr;
using FTSvn.Data.Repositories.Hrm.Hr;
using Main.Dtos;
using Main.Utilities;
using MapsterMapper;
using Share.Incosaf;
using Share.Utilities;

namespace FTSvn.Bussiness.Service.Hrm.Hr
{
    public class Hr_Employee_ContractService : Service<Hr_Employee_Contract>, IHr_Employee_ContractService
    {
        private readonly IHr_Employee_ContractRepository _repo;
        public Hr_Employee_ContractService(IHr_Employee_ContractRepository repository, IMapper mapper) : base(repository, mapper)
        {
            _repo = repository;
        }
        public async Task<List<Employee_Contract_Model>> GetEmployeeContractAsync(string employeeId)
        {
            if (string.IsNullOrWhiteSpace(employeeId))throw new ArgumentException("Employee ID không được để trống.");
            return await _repo.GetEmployeeContractAsync(employeeId);
        }


        public async Task<PageView<TView>> GetContractByUser<TView>(GridRequest request) where TView : class
        {
            string employeeId = UserContext.employeeId;
            if (string.IsNullOrWhiteSpace(employeeId))
            {
                throw new InvalidOperationException("MSG_EMPLOYEE_ID_INVALID");
            }

            request.Param["employee_id"] = employeeId;
            if (_repository is IHr_Employee_ContractRepository contractRepository)
            {

                return await contractRepository.GetContractByUser<TView>(request);
            }
            return new PageView<TView>();

        }

    }
}
