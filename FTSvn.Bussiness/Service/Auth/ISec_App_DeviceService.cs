using FTSvn.Data.Entities.Auth;
using Main;
using Share.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace FTSvn.Bussiness.Service.Auth
{
    public interface ISec_App_DeviceService : IService<Sec_App_Device>
    {
        
        Task syncDevice(Device_SessionModel request);
        Task<Sec_User_Device_SessionModel> createDevice(Device_SessionModel request);
    }
}
