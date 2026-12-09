using FTSvn.Data.Entities.Auth;
using FTSvn.Data.Entities.Hrm.Hr;
using FTSvn.Data.Repositories.Hrm.Hr;
using Main;
using System;
using System.Collections.Generic;
using System.Text;

namespace FTSvn.Data.Repositories.Auth
{
    public class Sec_App_DeviceRepository : Repository<Sec_App_Device>, ISec_App_DeviceRepository
    {
        public Sec_App_DeviceRepository(FTSMain FtsMain) : base(FtsMain) { }
    }
}
