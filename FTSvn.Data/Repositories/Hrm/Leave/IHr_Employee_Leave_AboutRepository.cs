using FTSvn.Data.Entities.Hrm.Leave;
using Main;
using Main.Dtos;
using Main.Utilities;
using Share.Hrm.Leave;
using System;
using System.Collections.Generic;
using System.Text;

namespace FTSvn.Data.Repositories.Hrm.Leave
{
    public interface IHr_Employee_Leave_AboutRepository : IRepository<Hr_Employee_Leave_About> 
    {
        Task<PageView<LeaveAboutModel>> GetDataByUserAsync(GridRequest request);
        Task<List<LeaveAboutModel>> GetDataApprovalAsync(string[] ids);
        Task<RowModel<LeaveAboutModel>> GetModelApprovalAsync(string[] ids);
    }
}
