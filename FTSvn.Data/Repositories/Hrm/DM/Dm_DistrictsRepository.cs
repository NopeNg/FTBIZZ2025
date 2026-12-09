using FTSvn.Data.Entities.Hrm.DM;
using Main;
using Main.Dtos;
using Main.Extensions;
using Main.Utilities;
using System.Data;

namespace FTSvn.Data.Repositories.Hrm.DM
{
    public class Dm_DistrictsRepository : Repository<Dm_Districts>, IDm_DistrictsRepository
    {
        public Dm_DistrictsRepository(FTSMain ftsMain) : base(ftsMain) { }
        
    }
}
