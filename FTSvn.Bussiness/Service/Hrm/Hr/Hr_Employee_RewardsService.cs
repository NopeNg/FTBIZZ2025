using FTSvn.Data.Entities.Hrm.Hr;
using FTSvn.Data.Repositories.Hrm.Hr;
using Main.Dtos;
using Main.Utilities;
using MapsterMapper;
using Share.Utilities;


namespace FTSvn.Bussiness.Service.Hrm.Hr
{
    public class Hr_Employee_RewardsService : Service<Hr_Employee_Rewards>, IHr_Employee_RewardsService
    {
        public Hr_Employee_RewardsService(
            IMapper mapper,
            IHr_Employee_RewardsRepository repository) : base(repository, mapper)
        {

        }

        public async Task<PageView<TView>> GetRewardsByUser<TView>(GridRequest request) where TView : class
        {
            string employeeId = UserContext.employeeId;
            if (string.IsNullOrWhiteSpace(employeeId))
            {
                throw new InvalidOperationException("MSG_EMPLOYEE_ID_INVALID");
            }

            request.Param["employee_id"] = employeeId;

            if (_repository is IHr_Employee_RewardsRepository rewardsRepository)
            {
                return await rewardsRepository.GetRewardsByUser<TView>(request);
            }

            return new PageView<TView>();
        } 
    }
}