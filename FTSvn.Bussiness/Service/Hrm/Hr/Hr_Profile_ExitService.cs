using FTSvn.Data.Entities.Hrm.Hr;
using FTSvn.Data.Repositories.Hrm.Hr;
using Main;
using Main.Dtos;
using Main.Utilities;
using MapsterMapper;
using Share.Utilities;

namespace FTSvn.Bussiness.Service.Hrm.Hr
{
    public class Hr_Profile_ExitService : Service<Hr_Profile_Exit>, IHr_Profile_ExitService
    {
        public Hr_Profile_ExitService(IHr_Profile_ExitRepository repository, IMapper mapper) : base(repository, mapper)
        {

        }

        public async Task<PageView<TView>> GetProfileByUser<TView>(GridRequest request) where TView : class
        {
            string employeeId = UserContext.employeeId;
            if (string.IsNullOrWhiteSpace(employeeId))
            {
                throw new InvalidOperationException("MSG_EMPLOYEE_ID_INVALID");
            }

            request.Param["employee_id"] = employeeId;

            if (_repository is IHr_Profile_ExitRepository profileExitRepository)
            {
                return await profileExitRepository.GetProfileByUser<TView>(request);
            }

            return new PageView<TView>();
        }
    }
}