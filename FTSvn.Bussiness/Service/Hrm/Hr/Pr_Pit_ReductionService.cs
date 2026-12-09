using FTSvn.Data.Entities.Hrm.Hr;
using FTSvn.Data.Repositories.Hrm.Hr;
using Main.Dtos;
using Main.Utilities;
using MapsterMapper;
using Share.Utilities;

namespace FTSvn.Bussiness.Service.Hrm.Hr
{
    public class Pr_Pit_ReductionService : Service<Pr_Pit_Reduction>, IPr_Pit_ReductionService
    {
        public Pr_Pit_ReductionService(
            IMapper mapper,
            IPr_Pit_ReductionRepository repository) : base(repository, mapper)
        {
        }

        public async Task<PageView<TView>> GetPitByUser<TView>(GridRequest request) where TView : class
        {
            string employeeId = UserContext.employeeId;
            if (string.IsNullOrWhiteSpace(employeeId))
            {
                throw new InvalidOperationException("MSG_EMPLOYEE_ID_INVALID");
            }

            request.Param["employee_id"] = employeeId;
            if (_repository is IPr_Pit_ReductionRepository pitRepository)
            {
                return await pitRepository.GetPitByUser<TView>(request);
            }
            return new PageView<TView>();
        }
    }
}
