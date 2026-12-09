using MapsterMapper;
using FTSvn.Data.Entities.Hrm.Hr;
using FTSvn.Data.Repositories.Hrm.Hr;
using Main;
using Main.Dtos;
using Main.Utilities;
using Share.Hrm.Hr;
using Share.Utilities;


namespace FTSvn.Bussiness.Service.Hrm.Hr
{
    public class Hr_Training_EmployeeService : Service<Hr_Training_Employee>, IHr_Training_EmployeeService
    {
        public Hr_Training_EmployeeService(IHr_Training_EmployeeRepository repository, IMapper mapper)
            : base(repository, mapper)
        {

        }

        public async Task<PageView<TView>> GetTrainingByUser<TView>(GridRequest request) where TView : class
        {
            string employeeId = UserContext.employeeId;
            if (string.IsNullOrWhiteSpace(employeeId))
            {
                throw new InvalidOperationException("MSG_EMPLOYEE_ID_INVALID");
            }

            request.Param["employee_id"] = employeeId;

            if (_repository is IHr_Training_EmployeeRepository trainingRepository)
            {
                return await trainingRepository.GetTrainingByUser<TView>(request);
            }

            return new PageView<TView>();
        }

    }

}
