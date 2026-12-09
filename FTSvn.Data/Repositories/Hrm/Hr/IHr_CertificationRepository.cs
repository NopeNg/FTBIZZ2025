using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using Share.Incosaf;
using System;
using System.Collections.Generic;
using System.Text;

namespace FTSvn.Data.Repositories.Hrm.Hr
{
    public interface IHr_CertificationRepository : IRepository<Hr_Certification>
    {
        Task<List<Employee_Certification_Model>> GetEmployeeCertificationAsync(string employeeId);

    }
}
