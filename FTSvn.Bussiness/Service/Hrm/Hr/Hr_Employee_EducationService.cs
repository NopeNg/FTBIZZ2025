using FTSvn.Data.Entities.Hrm.Hr;
using FTSvn.Data.Repositories.Hrm.Hr;
using Main.Dtos;
using Main.Utilities;
using MapsterMapper;
using Share.Utilities;

namespace FTSvn.Bussiness.Service.Hrm.Hr
{
    public class Hr_Employee_EducationService : Service<Hr_Employee_Education>, IHr_Employee_EducationService
    {
        public Hr_Employee_EducationService(
            IMapper mapper,
            IHr_Employee_EducationRepository repository) : base(repository, mapper)
        {

        }

        public async Task<PageView<TView>> GetEduByUser<TView>(GridRequest request) where TView : class
        {
            string employeeId = UserContext.employeeId;
            if (string.IsNullOrWhiteSpace(employeeId))
            {
                throw new InvalidOperationException("MSG_EMPLOYEE_ID_INVALID");
            }

            request.Param["employee_id"] = employeeId;
            if (_repository is IHr_Employee_EducationRepository eduRepository)
            {

                return await eduRepository.GetEduByUser<TView>(request);
            }
            return new PageView<TView>();
        }
    }
}
