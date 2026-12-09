using FTSvn.Data.Entities.Hrm.Leave;
using FTSvn.Data.Repositories.Hrm.Leave;
using Main;
using MapsterMapper;
using Share.Hrm.Leave;
using System;
using System.Collections.Generic;
using System.Text;

namespace FTSvn.Bussiness.Service.Hrm.Leave
{
    public interface IHr_Employee_Leave_NewService : IService<Hr_Employee_Leave_New>
    {

    }
    public class Hr_Employee_Leave_NewService : Service<Hr_Employee_Leave_New>, IHr_Employee_Leave_NewService
    {
        private readonly IHr_Employee_Leave_NewRepository _repo;
        public Hr_Employee_Leave_NewService(IHr_Employee_Leave_NewRepository repository, IMapper mapper)
            : base(repository, mapper)
        {
            _repo = repository;
        }
    }
}
