using FTSvn.Data.Entities.Hrm.Leave;
using Main;
using Main.Utilities;
using System;
using System.Collections.Generic;
using System.Text;

namespace FTSvn.Data.Repositories.Hrm.Leave
{
    public interface IHr_Employee_LeaveRepository : IRepository<Hr_Employee_Leave>
    {
        Task<List<TView>> GetByEmplist<TView>(Dictionary<string, object>? parameters = null) where TView : class;
        Task<List<TView>> GetDataByFrKeys<TView>(params string[] ids) where TView : class;
        Task<RowModel<TView>> GetModelByFrKeys<TView>(params string[] ids) where TView : class;
    }
}
