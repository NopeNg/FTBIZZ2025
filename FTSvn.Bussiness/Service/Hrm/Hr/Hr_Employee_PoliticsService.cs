using FTSvn.Data.Entities.Hrm.Hr;
using FTSvn.Data.Repositories.Hrm.Hr;
using Main.Dtos;
using Main.Utilities;
using MapsterMapper;
using Share.Utilities;


namespace FTSvn.Bussiness.Service.Hrm.Hr
{
    public class Hr_Employee_PoliticsService : Service<Hr_Employee_Politics>, IHr_Employee_PoliticsService
    {
        public Hr_Employee_PoliticsService(
            IMapper mapper,
            IHr_Employee_PoliticsRepository repository) : base(repository, mapper)
        {

        }

        public async Task<PageView<TView>> GetPoliticsByUser<TView>(GridRequest request) where TView : class
        {
            string employeeId = UserContext.employeeId;
            if (string.IsNullOrWhiteSpace(employeeId))
            {
                throw new InvalidOperationException("MSG_EMPLOYEE_ID_INVALID");
            }

            request.Param["employee_id"] = employeeId;

            if (_repository is IHr_Employee_PoliticsRepository politicsRepository)
            {
                return await politicsRepository.GetPoliticsByUser<TView>(request);
            }

            return new PageView<TView>();
        } 
    }
}
