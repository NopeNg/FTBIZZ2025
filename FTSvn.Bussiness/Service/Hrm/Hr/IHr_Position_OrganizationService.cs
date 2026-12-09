using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using Main.Dtos;
using Main.Utilities;
using Share.Hrm.Hr;
using System;
using System.Collections.Generic;
using System.Text;

namespace FTSvn.Bussiness.Service.Hrm.Hr
{
    public interface IHr_Position_OrganizationService : IService<Hr_Position_Organization>
    {
        Task<PageView<TView>> GetPositiontByUser<TView>(GridRequest request) where TView : class;
    }
}
