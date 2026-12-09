using FTSvn.Data.Entities.Hrm.Hr;
using Main;

namespace FTSvn.Data.Repositories.Hrm.Hr
{
    public class Hr_Employee_SignRepository : Repository<Hr_Employee_Sign>, IHr_Employee_SignRepository
    {
        public Hr_Employee_SignRepository(FTSMain ftsMain) : base(ftsMain) { }
    }
}

