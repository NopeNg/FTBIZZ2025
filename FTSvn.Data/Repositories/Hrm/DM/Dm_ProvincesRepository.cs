using FTSvn.Data.Entities.Hrm.DM;
using Main;
using Main.Dtos;
using Main.Extensions;
using Main.Utilities;
using System.Data;

namespace FTSvn.Data.Repositories.Hrm.Dm
{
    public class Dm_ProvincesRepository : Repository<Dm_Provinces>, IDm_ProvincesRepository
    {
        public Dm_ProvincesRepository(FTSMain ftsMain) : base(ftsMain) { }
        
    }
}
