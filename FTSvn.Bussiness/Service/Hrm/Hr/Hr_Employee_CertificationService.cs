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
    public class Hr_Employee_CertificationService : Service<Hr_Employee_Certification>, IHr_Employee_CertificationService
    {
        public Hr_Employee_CertificationService(IMapper mapper,
            IHr_Employee_CertificationRepository repository)
            : base(repository, mapper)
        {

        }

        public async Task<PageView<TView>> GetCertificationByUser<TView>(GridRequest request) where TView : class
        {
            string employeeId = UserContext.employeeId;
            if (string.IsNullOrWhiteSpace(employeeId))
            {
                throw new InvalidOperationException("MSG_EMPLOYEE_ID_INVALID");
            }

            request.Param["employee_id"] = employeeId;

            if (_repository is IHr_Employee_CertificationRepository certificationRepository)
            {
                return await certificationRepository.GetCertificationByUser<TView>(request);
            }

            return new PageView<TView>();
        }
    }

}
