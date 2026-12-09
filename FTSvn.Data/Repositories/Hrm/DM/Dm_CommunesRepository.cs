using FTSvn.Data.Entities.Hrm.DM;
using Main;
using Main.Dtos;
using Main.Extensions;
using Main.Utilities;
using System.Data;

namespace FTSvn.Data.Repositories.Hrm.DM
{
    public class Dm_CommunesRepository : Repository<Dm_Communes>, IDm_CommunesRepository
    {
        public Dm_CommunesRepository(FTSMain ftsMain) : base(ftsMain) { }
        
    }
}
