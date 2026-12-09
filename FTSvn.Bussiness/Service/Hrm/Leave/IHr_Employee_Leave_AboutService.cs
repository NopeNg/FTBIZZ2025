using FTSvn.Data.Entities.Hrm.Leave;
using Main;
using Main.Dtos;
using Main.Utilities;
using Share.Auth;
using Share.Hrm.DM;
using Share.Hrm.Leave;
using System;
using System.Collections.Generic;
using System.Text;

namespace FTSvn.Bussiness.Service.Hrm.Leave
{
    public interface IHr_Employee_Leave_AboutService : IService<Hr_Employee_Leave_About>
    {
        Task<List<LeaveAboutModel>> NewRows(List<LeaveAboutModel> listData);
        Task<PageView<LeaveAboutModel>> GetDataPaging(GridRequest request);
        Task<Result> Submit(string[] ids, string note);
        Task<Result> Withdraw(string[] ids, string note);
        Task<Result> Approval(string[] ids, string note);
        Task<Result> Cancel(string[] ids, string note);
        Task<List<Dm_FromModel>> GetDm_From();
        Task<List<Dm_ToModel>> GetDm_To();
    }
}
