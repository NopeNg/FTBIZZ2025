using FTSvn.Data.Entities.Incosaf;
using Main;
using Main.Dtos;
using Main.Utilities;
using Share.Hrm.DM;
using Share.Hrm.Hr;
using Share.Incosaf;
using Share.JobTran;
using System.Data;

namespace FTSvn.Data.Repositories.Incosaf
{
    public interface IHr_Project_JobRepository : IRepository<Hr_Project_Job>
    {
        /// <summary>
        /// Danh mục Tỉnh/Tp
        /// </summary>
        /// <typeparam name="TView"></typeparam>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PageView<TView>> GetProvincesPagingAsync<TView>(GridRequest request) where TView : class;
        /// <summary>
        /// Danh mục quận/Huyện
        /// </summary>
        /// <typeparam name="TView"></typeparam>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PageView<TView>> GetDistrictsPagingAsync<TView>(GridRequest request) where TView : class;
        /// <summary>
        /// Danh mục Phường/Xã
        /// </summary>
        /// <typeparam name="TView"></typeparam>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PageView<TView>> GetCommunesPagingAsync<TView>(GridRequest request) where TView : class;
        /// <summary>
        /// Danh mục Phường/Xã chuẩn 2 cấp mới (Bảng DM_COMMUNES_NEW, trực thuộc Tỉnh/TP)
        /// </summary>
        /// <typeparam name="TView"></typeparam>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PageView<TView>> GetCommunesNewPagingAsync<TView>(GridRequest request) where TView : class;
        Task<PageView<TView>> GetEmployeeFilterAsync<TView>(GridRequest request) where TView : class;

        /// <summary>
        /// GET LIST PR ORGANIZATION PERMISSIONS. Lấy danh sách phòng ban / tổ chức mà nhân viên được phép xem
        /// </summary>
        /// <param name="employeeId"></param>
        /// <returns></returns>
        Task<List<Dm_Pr_Hr_OrganizationModel>> GetListPrOrganizationPerAsync(string employeeId);
        // 1. Get_List_Custommer
        Task<List<List_CustommerModel>> GetListCustommerAsync(int skip, int take, string find, string orgShortName);
        // 2. Get_List_Contract
        Task<List<List_ContractModel>> GetListContractAsync(int skip, int take, string find, int customerId);
        // 3. Get_List_Employee_Check_Approved
        Task<List<Hr_Project_JobModel>> GetProjectInfoAsync(string find, string employeeId, DateTime startDate, DateTime endDate, int skip, int take, string prOrganizationId, bool isViewAll);
        // 5. SendReport
        Task<List<Job_TransactionModel>> GetJobTransactionAsync(string jobTranId, DateTime startDate, DateTime endDate, int skip, int take);
        DataTable GetJobOrg(string employeeid);
        DataTable GetConfigSpecial(string job_tran_id, string employee_id);
        DataTable GetConfigOrg(string job_tran_id, string pr_org_id);
        DataTable GetConfigLine(string employee_id);
        DataTable GetEmplyeeIds(string idlist, string tableName);
        Task<Dictionary<string, string>> GetEmplyeeNames(string[] ids);
        Task<Dictionary<string, string>> GetEmplyeeNames(string idlist);
        Task<Dictionary<string, string[]>> GetEmplyeeIds(string idPrOrg);
        Task<List<EmployeeICS>> GetEmployeesAsync(Dictionary<string, object>? parameters = null);
        Task<(List<Hr_Project_JobModel> a, List<Hr_Project_JobModel> b)> TestProjectInfo(string id);
    }
}



