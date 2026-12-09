using FTSvn.Data.Entities.Hrm.Hr;
using FTSvn.Data.Repositories.Hrm.Hr;
using Main.Dtos;
using Main.Utilities;
using MapsterMapper;
using Share.Utilities;

namespace FTSvn.Bussiness.Service.Hrm.Hr
{
    public class Hr_Cd_DocDetailService : Service<Hr_Cd_DocDetail>, IHr_Cd_DocDetailService
    {
        public Hr_Cd_DocDetailService(
            IMapper mapper,
            IHr_Cd_DocDetailRepository repository) : base(repository, mapper)
        {

        }

        public async Task<PageView<TView>> GetDocDetailByUser<TView>(GridRequest request) where TView : class
        {
            string employeeId = UserContext.employeeId;
            if (string.IsNullOrWhiteSpace(employeeId))
            {
                throw new InvalidOperationException("MSG_EMPLOYEE_ID_INVALID");
            }

            request.Param["employee_id"] = employeeId;

            if (_repository is IHr_Cd_DocDetailRepository docDetailRepository)
            {
                return await docDetailRepository.GetDocDetailByUser<TView>(request);
            }

            return new PageView<TView>();
        }
    }
}