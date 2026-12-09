using FTSvn.Data.Entities.Hrm.Leave;
using Main;
using Main.Dtos;
using Main.Utilities;
using Share.Hrm.Leave;
using System;
using System.Collections.Generic;
using System.Text;

namespace FTSvn.Bussiness.Service.Hrm.Leave
{
    public interface IDm_Hr_Leave_ReasonService : IService<Dm_Hr_Leave_Reason>
    {
        Task<PageView<TView>> GetLeaveResasonForDay<TView>(GridRequest request) where TView : class;
    }
}
