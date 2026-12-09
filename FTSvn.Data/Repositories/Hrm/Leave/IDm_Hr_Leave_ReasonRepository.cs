using FTSvn.Data.Entities.Hrm.Leave;
using Main;
using Main.Dtos;
using Main.Utilities;
using System;
using System.Collections.Generic;
using System.Text;

namespace FTSvn.Data.Repositories.Hrm.Leave
{
    public interface IDm_Hr_Leave_ReasonRepository : IRepository<Dm_Hr_Leave_Reason>
    {
        Task<PageView<TView>> GetLeaveResasonForDay<TView>(GridRequest request) where TView : class;
        Task<Dictionary<string, string>> GetDict_WorkingDay();
    }
}
