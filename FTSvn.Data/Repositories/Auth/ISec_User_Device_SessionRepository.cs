using FTSvn.Data.Entities.Auth;
using Main;
using Main.Dtos;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Share.Auth;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;
using static FTSvn.Data.Repositories.Hrm.Hr.Hr_Employee_Info_ViewRepository;

namespace FTSvn.Data.Repositories.Auth
{
    public interface ISec_User_Device_SessionRepository : IRepository<Sec_User_Device_Session> 
    {
        Task<PageView<Sec_User_Device_SessionModel>> GetDevice(string device_id);
        Task<PageView<Sec_User_Device_SessionModel>> GetDeviceUser(string device_id, string user_id);
        Task<PageView<Sec_User_Device_SessionModel>> GetDeviceUserActive(string device_id, string user_id);
        Task<bool> DeactivateInvalidFcmAsync(string strFcmToken);
        Task<Dictionary<string, string[]>> GetFids(string[] employee_ids);
        Task<Dictionary<string, string[]>> GetFids(string employeeStr);
    }
}
