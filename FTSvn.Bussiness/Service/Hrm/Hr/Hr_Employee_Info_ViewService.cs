//using AutoMapper;
using FTSvn.Data.Entities.Hrm.Hr;
using FTSvn.Data.Repositories.Hrm.DM;
using FTSvn.Data.Repositories.Hrm.Hr;
using Main;
using Main.Dtos;
using Main.Extensions;
using Main.Utilities;
using MapsterMapper;
using Share.Hrm.DM;
using Share.Hrm.Hr;
using Share.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static FTSvn.Data.Repositories.Hrm.Hr.Hr_Employee_Info_ViewRepository;

namespace FTSvn.Bussiness.Service.Hrm.Hr
{
    public interface IHr_Employee_Info_ViewService : IService<Hr_Employee_Info_View>
    {
        Task<PageView<EmployeeSub>> GetEmployeeSub(Dictionary<string, object>? parameters = null);
        Task<List<EmployeeView>> GetEmployeeReload();
        Task<PageView<TView>> GetEmployeeInfo<TView>(GridRequest request) where TView : class;
    }
    public class Hr_Employee_Info_ViewService : Service<Hr_Employee_Info_View>, IHr_Employee_Info_ViewService
    {
        public Hr_Employee_Info_ViewService(IMapper mapper, IHr_Employee_Info_ViewRepository repository)
            : base(repository, mapper)
        {

        }

        public async Task<PageView<EmployeeSub>> GetEmployeeSub(Dictionary<string, object>? parameters = null)
        {
            Hr_Employee_Info_ViewRepository? Repo = _repository as Hr_Employee_Info_ViewRepository;
            if (_repository is null || Repo is null)
            {
                return new PageView<EmployeeSub>()
                {
                    Total = 0,
                    Items = new List<EmployeeSub>(),
                    SelectedItems = new List<EmployeeSub>()
                };
            }
            var pagedData = await Repo.GetEmployeeSubAsync(parameters);

            // Dữ liệu sau dòng này sẽ CHỈ có các key: WORKDAY_ID, WORKDAY_NAME, LOT
            // Các cột khác sẽ KHÔNG tồn tại trong object
            //var filteredItems = _mapper.Map<List<Dm_Hrm_WorkdayModel>>(pagedData.Items)
            //                           .ToOnlyColumns(new List<string> { "WORKDAY_ID", "WORKDAY_NAME", "LOT" });

            return pagedData;
        }

        public async Task<List<EmployeeView>> GetEmployeeReload()
        {
            if (_repository is IHr_Employee_Info_ViewRepository repo)
            {
                return await repo.GetEmployeeCache();
            }
            return new List<EmployeeView>();
        }

        public async Task<PageView<TView>> GetEmployeeInfo<TView>(GridRequest request) where TView : class
        {
            string employeeId = UserContext.employeeId;
            if (string.IsNullOrWhiteSpace(employeeId))
            {
                throw new InvalidOperationException("MSG_EMPLOYEE_ID_INVALID");
            }

            request.Param["employee_id"] = employeeId;

            if (_repository is IHr_Employee_Info_ViewRepository infoRepository)
            {
                return await infoRepository.GetEmployeeInfo<TView>(request);
            }

            return new PageView<TView>();
        }
    }
}
