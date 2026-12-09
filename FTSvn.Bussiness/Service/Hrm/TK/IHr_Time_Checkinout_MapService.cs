using FTSvn.Data.Entities.Hrm.TK;
using Main;
using Main.Dtos;
using Main.Utilities;
using Share.Auth;
using Share.Hrm.DM;
using Share.Hrm.TK;
using System;
using System.Collections.Generic;
using System.Text;

namespace FTSvn.Bussiness.Service.Hrm.TK
{
    public interface IHr_Time_Checkinout_MapService: IService<Hr_Time_Checkinout_Map>
    {
        Task<List<Dm_Reason_Err_TimesheetModel>> GetReasonErrAsync();
        Task<PageView<TView>> GetMobilePaging<TView>(GridRequest request) where TView : class, new();
        Task<Result> Submit(string[] ids, string note);
        Task<Result> Withdraw(string[] ids, string note);
        Task<Result> Approval(string[] ids, string note);
        Task<Result> Cancel(string[] ids, string note);
        Task<List<HrTimeCheckinoutMapModel>> NewRows(List<HrTimeCheckinoutMapModel> listData);
    }
}
