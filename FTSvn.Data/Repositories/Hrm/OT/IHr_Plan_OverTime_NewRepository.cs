using FTSvn.Data.Entities.Hrm.OT;
using FTSvn.Data.Entities.Hrm.TK;
using FTSvn.Data.Repositories.Hrm.TK;
using Main;
using System;
using System.Collections.Generic;
using System.Text;

namespace FTSvn.Data.Repositories.Hrm.OT
{
    public interface IHr_Plan_OverTime_NewRepository : IRepository<Hr_Plan_OverTime_New>
    {

    }
    public class Hr_Plan_OverTime_NewRepository : Repository<Hr_Plan_OverTime_New>, IHr_Plan_OverTime_NewRepository
    {
        public Hr_Plan_OverTime_NewRepository(FTSMain FtsMain) : base(FtsMain) { }
    }
}
