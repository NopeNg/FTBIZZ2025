using Main;
using Main.Dtos;
using Main.Extensions;
using Main.Systems;
using Main.Utilities;
using Share.Utilities;
using FTSvn.Data.Entities.Hrm.Hr;
using MapsterMapper;
using FTSvn.Data.Repositories.Hrm.Hr;

namespace FTSvn.Bussiness.Service.Hrm.Hr
{
    public class Hr_Employee_InfoService : Service<Hr_Employee_Info>, IHr_Employee_InfoService
    {
        public Hr_Employee_InfoService(IHr_Employee_InfoRepository repository, IMapper mapper)
            : base(repository, mapper)
        {

        }

        public async Task<PageView<TView>> GetEmployeeSub<TView>(GridRequest request) where TView : class
        {
            string employeeId = UserContext.employeeId;
            if (string.IsNullOrWhiteSpace(employeeId))
            {
                throw new InvalidOperationException("MSG_EMPLOYEE_ID_INVALID");
            }

            // KH INS: luôn giới hạn theo phòng ban của người đăng nhập, bỏ qua pr_org client gửi lên
            if (_systemVar.list.GetValue<FTSvnListCustomer>("FTSVNCUSTOMER", FTSvnListCustomer.ALL) == FTSvnListCustomer.INS)
            {
                request.Param["pr_org"] = UserContext.prOrgId;
            }

            if (_repository is IHr_Employee_InfoRepository infoRepository)
            {
                return await infoRepository.GetEmployeeSub<TView>(request);
            }

            return new PageView<TView>();
        }

    }

}