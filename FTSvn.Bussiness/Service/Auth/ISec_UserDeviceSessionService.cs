using FTSvn.Data.Entities.Auth;
using FTSvn.Data.Repositories.Auth;
using Main;
using MapsterMapper;
using Share.Auth;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace FTSvn.Bussiness.Service.Auth
{
    public interface ISec_UserDeviceSessionService : IService<Sec_User_Device_Session>
    {
        Task<Sec_User_Device_SessionModel> DeviceUserAsync(string deviceId, string userId);
        Task<Sec_User_Device_SessionModel> DeviceUserActiveAsync(string deviceId, string userId);
        Task<bool> DeactivateInvalidFcmAsync(IEnumerable<string> fcmTokens);
    }

    public class Sec_UserDeviceSessionService : Service<Sec_User_Device_Session>, ISec_UserDeviceSessionService
    {
        private readonly ISec_User_Device_SessionRepository _repo;
        public Sec_UserDeviceSessionService(ISec_User_Device_SessionRepository repo, IMapper mapper)
            : base(repo, mapper)
        {
            _repo = repo;
        }
        public async Task<Sec_User_Device_SessionModel> DeviceUserAsync(string deviceId, string userId)
        {
            if (string.IsNullOrEmpty(deviceId) || string.IsNullOrEmpty(userId))
            {
                throw new Exception("MSG_DEVICE_USER_NULL");
            }
            var rowSes = await _repo.GetDeviceUser(deviceId, userId);
            if (rowSes.Items == null || rowSes.Items.Count == 0)
            {
                throw new Exception("MSG_DEVICE_INVALID");
            }
            return rowSes.Items[0];
        }
        public async Task<Sec_User_Device_SessionModel> DeviceUserActiveAsync(string deviceId, string userId)
        {
            if (string.IsNullOrEmpty(deviceId) || string.IsNullOrEmpty(userId))
            {
                throw new Exception("MSG_DEVICE_USER_NULL");
            }
            var rowSes = await _repo.GetDeviceUserActive(deviceId, userId);
            if (rowSes.Items == null || rowSes.Items.Count == 0)
            {
                throw new Exception("MSG_DEVICE_INVALID");
            }
            return rowSes.Items[0];
        }
        public async Task<bool> DeactivateInvalidFcmAsync(IEnumerable<string> fids)
        {
            if (fids == null || !fids.Any())
            {
                return false;
            }
            var idlist = fids.Distinct().Where(t => !string.IsNullOrWhiteSpace(t)).ToList();
            if (!idlist.Any()) return false;
            // Chuyển danh sách token thành chuỗi phân cách bởi dấu phẩy để dùng hàm FUNCSplitToTable
            string strFidlist = string.Join(",", idlist);
            // Gọi xuống Repository để thực thi Raw Query hoặc Stored Procedure
            return await _repo.DeactivateInvalidFcmAsync(strFidlist);
        }
    }
}
