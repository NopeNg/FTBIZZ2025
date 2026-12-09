using FTSvn.Data.Entities.JobTran;
using Main;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTSvn.Data.Repositories.JobTran
{
    public interface IJob_Bell_NowRepository : IRepository<Job_Bell_Now> { }
    public class Job_Bell_NowRepository : Repository<Job_Bell_Now>, IJob_Bell_NowRepository
    {
        public Job_Bell_NowRepository(FTSMain FtsMain) : base(FtsMain) { }
        
    }
}
