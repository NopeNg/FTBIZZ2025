using FTSvn.Data.Entities.Hrm.Hr;
using FTSvn.Data.Repositories.Hrm.Hr;
using Main;
using Main.Dtos;
using Main.Utilities;
using MapsterMapper;
using Share.Utilities;
using Share.Hrm.Hr;

namespace FTSvn.Bussiness.Service.Hrm.Hr
{
    public class Hr_Position_OrganizationService : Service<Hr_Position_Organization>, IHr_Position_OrganizationService
    {
        private readonly IHr_Position_OrganizationRepository _repo;
        public Hr_Position_OrganizationService(
            IMapper mapper,
            IHr_Position_OrganizationRepository repository) : base(repository, mapper)
        {
            _repo = repository;
        }

        public async Task<PageView<TView>> GetPositiontByUser<TView>(GridRequest request) where TView : class
        {
            string employeeId = UserContext.employeeId;
            if (string.IsNullOrWhiteSpace(employeeId))
            {
                throw new InvalidOperationException("MSG_EMPLOYEE_ID_INVALID");
            }

            request.Param["employee_id"] = employeeId;
            return await _repo.GetPositiontByUser<TView>(request);
        }

    }
}