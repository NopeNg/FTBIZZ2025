using FTSvn.Data.Entities.Hrm.Leave;
using Main;
using System;
using System.Collections.Generic;
using System.Text;

namespace FTSvn.Data.Repositories.Hrm.Leave
{
    public interface IHr_Employee_Leave_NewRepository : IRepository<Hr_Employee_Leave_New> { }
    public class Hr_Employee_Leave_NewRepository : Repository<Hr_Employee_Leave_New>, IHr_Employee_Leave_NewRepository
    {
        public Hr_Employee_Leave_NewRepository(FTSMain FtsMain) : base(FtsMain) { }
    }
}
