using FTSvn.Data.Entities.Hrm.Leave;
using FTSvn.Data.Entities.Hrm.TK;
using Main;
using Main.Dtos;
using Main.Utilities;
using Share.Hrm.DM;
using Share.Hrm.Leave;
using Share.Hrm.TK;
using Share.Utilities;
using System;
using System.Collections.Generic;
using System.Text;

namespace FTSvn.Data.Repositories.Hrm.TK
{
    public interface IHr_Time_Checkinout_MapRepository : IRepository<Hr_Time_Checkinout_Map>
    {
        Task<List<Dm_Reason_Err_TimesheetModel>> GetReasonErr();
        Task<PageView<TView>> GetMobilePagingAsync<TView>(GridRequest request) where TView : class;
        Task<List<StoreResult>> Usp_ValidateTimeCheckInOut_All(string JsonData);

        Task<List<HrTimeCheckinoutMapModel>> GetDataApprovalAsync(string[] ids);
        Task<RowModel<HrTimeCheckinoutMapModel>> GetModelApprovalAsync(string[] ids);
    }
}
