using FTSvn.Data.Entities.Hrm.Hr;
using FTSvn.Data.Repositories.Hrm.Hr;
using Main;
using Main.Dtos;
using Main.Utilities;
using MapsterMapper;
using Share.Hrm.Hr;
using Share.Utilities;

namespace FTSvn.Bussiness.Service.Hrm.Hr
{
    public class Hr_Employee_StatusService : Service<Hr_Employee_Status>, IHr_Employee_StatusService
    {
        public Hr_Employee_StatusService(
            IMapper mapper,
            IHr_Employee_StatusRepository repository) : base(repository, mapper)
        {

        }

        public async Task<PageView<TView>> GetStatusByUser<TView>(GridRequest request) where TView : class
        {
            string employeeId = UserContext.employeeId;
            if (string.IsNullOrWhiteSpace(employeeId))
            {
                throw new InvalidOperationException("MSG_EMPLOYEE_ID_INVALID");
            }

            request.Param["employee_id"] = employeeId;

            if (_repository is IHr_Employee_StatusRepository statusRepository)
            {
                return await statusRepository.GetStatusByUser<TView>(request);
            }

            return new PageView<TView>();
        }
    }
  
}
