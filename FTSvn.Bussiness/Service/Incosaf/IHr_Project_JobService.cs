using FTSvn.Data.Entities.Incosaf;
using FTSvn.Data.Entities.JobTran;
using Main;
using Main.Dtos;
using Main.Utilities;
using Microsoft.AspNetCore.Http;
using Share.Auth;
using Share.Constants;
using Share.Hrm.DM;
using Share.Hrm.Hr;
using Share.Incosaf;
using Share.JobTran;
using Share.Utilities;

namespace FTSvn.Bussiness.Service.Incosaf
{
    public interface IHr_Project_JobService : IService<Hr_Project_Job>
    {
        bool isValidateUpdate { get; set; }
        Task<List<Dm_SendHD>> DM_SENDHD();
        Task<List<Dm_Progress>> DM_PROGRESS();
        Task<PageView<TView>> GetProvincesPaging<TView>(GridRequest request) where TView : class, new();
        Task<PageView<TView>> GetDistrictsPaging<TView>(GridRequest request) where TView : class, new();
        Task<PageView<TView>> GetCommunesPaging<TView>(GridRequest request) where TView : class, new();
        Task<PageView<TView>> GetCommunesNewPaging<TView>(GridRequest request) where TView : class, new();
        Task<PageView<TView>> GetEmployeeFilterAsync<TView>(GridRequest request) where TView : class, new();
        Task<List<Dm_Pr_Hr_OrganizationModel>> GetListPrOrganizationPerAsync(string employeeId);
        Task<List<List_CustommerModel>> GetListCustommerAsync(int skip, int take, string find, string orgShortName);
        Task<List<List_ContractModel>> GetListContractAsync(int skip, int take, string find, int customerId);
        Job_item GetEmployeeCheckApprovedAsync(string jobTranId, string employeeId);
        Task<List<Hr_Project_JobModel>> GetProjectInfoAsync(string find, string employeeId, DateTime startDate, DateTime endDate, int skip, int take, string prOrganizationId, bool isViewAll);
        Task<List<Job_TransactionModel>> GetJobTransactionAsync(string jobTranId, DateTime startDate, DateTime endDate, int skip, int take);
        // lấy danh sách người chủ trì và người tham gia
        Task<List<EmployeeICS>> GetEmployeesAsync(int skip = 0, int take = 0);
        Task<Result> SendReportAsync(List<SendReportDto> dtos);
        Task<Result> SendContractAsync(List<SendContractDto> dtos);
        Task<Result> CheckInOutAsync(CheckInOutDto dto);
        Task<Result> ApprovalAsync(string[] ids, string note);
        Task<Result> CancelAsync(string[] ids, string note);
        Task<List<FileDeleteResult>> DeleteAttachAsync(string[] ids);
        Task<(List<Hr_Project_JobModel> a, List<Hr_Project_JobModel> b)> TestProjectInfo(string id);
    }
}

