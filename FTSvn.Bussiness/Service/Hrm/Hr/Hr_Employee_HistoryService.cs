using FTSvn.Data.Entities.Hrm.Hr;
using FTSvn.Data.Repositories.Hrm.Hr;
using Main.Dtos;
using Main.Utilities;
using MapsterMapper;
using Share.Utilities;


namespace FTSvn.Bussiness.Service.Hrm.Hr
{
    public class Hr_Employee_HistoryService : Service<Hr_Employee_History>, IHr_Employee_HistoryService
    {
        public Hr_Employee_HistoryService(
            IMapper mapper,
            IHr_Employee_HistoryRepository repository) : base(repository, mapper)
        {

        }

        public async Task<PageView<TView>> GetHistoryByUser<TView>(GridRequest request) where TView : class
        {
            string employeeId = UserContext.employeeId;
            if (string.IsNullOrWhiteSpace(employeeId))
            {
                throw new InvalidOperationException("MSG_EMPLOYEE_ID_INVALID");
            }

            request.Param["employee_id"] = employeeId;

            if (_repository is IHr_Employee_HistoryRepository historyRepository)
            {
                return await historyRepository.GetHistoryByUser<TView>(request);
            }

            return new PageView<TView>();
        } 
    }
}
