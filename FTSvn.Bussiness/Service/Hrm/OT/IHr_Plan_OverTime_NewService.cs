using FTSvn.Bussiness.Service.Hrm.Leave;
using FTSvn.Bussiness.Service.Hrm.TK;
using FTSvn.Data.Entities.Hrm.Leave;
using FTSvn.Data.Entities.Hrm.OT;
using FTSvn.Data.Entities.Hrm.TK;
using FTSvn.Data.Repositories.Hrm.Leave;
using FTSvn.Data.Repositories.Hrm.OT;
using Main;
using MapsterMapper;
using Share.Hrm.Leave;
using Share.Hrm.OT;
using Share.Hrm.TK;
using System;
using System.Collections.Generic;
using System.Text;

namespace FTSvn.Bussiness.Service.Hrm.OT
{
    public interface IHr_Plan_OverTime_NewService : IService<Hr_Plan_OverTime_New>
    {
    }
    public class Hr_Plan_OverTime_NewService : Service<Hr_Plan_OverTime_New>, IHr_Plan_OverTime_NewService
    {
        private readonly IHr_Plan_OverTime_NewRepository _repo;
        public Hr_Plan_OverTime_NewService(IHr_Plan_OverTime_NewRepository repository, IMapper mapper)
            : base(repository, mapper)
        {
            _repo = repository;
        }
    }
}
