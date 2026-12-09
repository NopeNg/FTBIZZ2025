using FTSvn.Data.Entities.Hrm.Hr;
using FTSvn.Data.Repositories.Hrm.Hr;
using Main.Dtos;
using Main.Utilities;
using MapsterMapper;
using Share.Utilities;


namespace FTSvn.Bussiness.Service.Hrm.Hr
{
    public class Hr_Employee_FaultsService : Service<Hr_Employee_Faults>, IHr_Employee_FaultsService
    {
        public Hr_Employee_FaultsService(
            IMapper mapper,
            IHr_Employee_FaultsRepository repository) : base(repository, mapper)
        {

        }

        public async Task<PageView<TView>> GetFaultsByUser<TView>(GridRequest request) where TView : class
        {
            string employeeId = UserContext.employeeId;
            if (string.IsNullOrWhiteSpace(employeeId))
            {
                throw new InvalidOperationException("MSG_EMPLOYEE_ID_INVALID");
            }

            request.Param["employee_id"] = employeeId;

            if (_repository is IHr_Employee_FaultsRepository faultsRepository)
            {
                return await faultsRepository.GetFaultsByUser<TView>(request);
            }

            return new PageView<TView>();
        } 
    }
}