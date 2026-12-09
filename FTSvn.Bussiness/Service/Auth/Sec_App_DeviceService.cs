using Azure.Core;
using FTSvn.Data.Entities.Auth;
using FTSvn.Data.Entities.Hrm.Hr;
using FTSvn.Data.Repositories.Auth;
using Main;
using Main.Utilities;
using Mapster;
using MapsterMapper;
using Share.Auth;
using Share.Hrm.Hr;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Net;
using System.Text;
//using static axRazor.Components.AxComboBox;

namespace FTSvn.Bussiness.Service.Auth
{
    public class Sec_App_DeviceService : Service<Sec_App_Device>, ISec_App_DeviceService
    {
        private readonly ISec_App_DeviceRepository _appRepo;
        private readonly ISec_User_Device_SessionRepository _sesRepo;
        public Sec_App_DeviceService(ISec_App_DeviceRepository appRepo, ISec_User_Device_SessionRepository sesRepo, IMapper mapper)
            : base(appRepo, mapper)
        {
            _appRepo = appRepo;
            _sesRepo = sesRepo;
        }

        public async Task syncDevice(Device_SessionModel request)
        {
            if (request == null || string.IsNullOrEmpty(request.DEVICE_ID))
            {
                throw new Exception("MSG_DEVICE_ID_NULL");
            }
            List<Sec_User_Device_Session> secEntities = new();
            using DbTransaction tran = await _appRepo.BeginTransactionAsync();
            try
            {
                var rowSes = await _sesRepo.GetDevice(request.DEVICE_ID);
                if (rowSes.Items != null && rowSes.Items.Count > 0)
                {
                    var userSession = rowSes.Items.FirstOrDefault(x => x.USER_ID == request.USER_ID);
                    if (userSession != null)
                    {
                        userSession.IS_STATE = true;
                        userSession.LAST_LOGIN_DATE = DateTime.Now;
                        userSession.LAST_ACCESS_DATE = DateTime.Now;
                        if (!string.IsNullOrWhiteSpace(request.REFRESH_TOKEN))
                        {
                            userSession.REFRESH_TOKEN = request.REFRESH_TOKEN;
                        }
                        if (request.REFRESH_TOKEN_EXPIRY_DATE != null && request.REFRESH_TOKEN_EXPIRY_DATE > DateTime.MinValue)
                        {
                            userSession.REFRESH_TOKEN_EXPIRY_DATE = request.REFRESH_TOKEN_EXPIRY_DATE;
                        }
                        if (!string.IsNullOrWhiteSpace(request.FCM_TOKEN))
                        {
                            userSession.FCM_TOKEN = request.FCM_TOKEN;
                        }
                        if (!string.IsNullOrWhiteSpace(request.IP_ADDRESS))
                        {
                            userSession.IP_ADDRESS = request.IP_ADDRESS;
                        }
                        secEntities.Add(_mapper.Map<Sec_User_Device_Session>(userSession));
                    }
                    foreach (var item in rowSes.Items) 
                    {
                        bool ischange = false;
                        if (!string.Equals(item.USER_ID, request.USER_ID, StringComparison.OrdinalIgnoreCase))
                        {
                            if (item.IS_STATE == true)
                            {
                                item.IS_STATE = false;
                                item.LAST_LOGOUT_DATE = DateTime.Now;
                                ischange = true;
                            }
                        }
                        if (ischange) {
                            secEntities.Add(_mapper.Map<Sec_User_Device_Session>(item));
                        }
                    }
                    await _sesRepo.Update(secEntities, tran);
                }
                /* Commit */
                await _appRepo.CommitTransactionAsync(tran);
            }
            catch (Exception)
            {
                /* Rollback */
                await _appRepo.RollbackTransactionAsync(tran);
                throw;
            }
        }
        public async Task<Sec_User_Device_SessionModel> createDevice(Device_SessionModel request)
        {
            if (request == null || string.IsNullOrEmpty(request.DEVICE_ID) || string.IsNullOrEmpty(request.USER_ID))
            {
                throw new Exception("MSG_DEVICE_ID_NULL");
            }
            Sec_App_Device entity = new();
            List<Sec_User_Device_Session> secEntities = new();
            var rowSes = await _sesRepo.GetDeviceUser(request.DEVICE_ID, request.USER_ID);
            if (rowSes.Items != null && rowSes.Items.Count > 0)
            {
                return rowSes.Items[0];
            }

            using DbTransaction tran = await _appRepo.BeginTransactionAsync();
            try
            {
                var rows = await _appRepo.GetById<Sec_App_Device>(request.DEVICE_ID);
                if (rows == null)
                {
                    // 2. Dùng Mapper để cập nhật các thuộc tính từ DTO vào Business Model hiện tại
                    _mapper.Map(request, entity); { 
                        entity.CREATED_DATE = DateTime.Now; 
                    }
                    // 3. Gọi Repository để thực hiện insert
                    _ = await _appRepo.Insert(entity, tran);
                }
                /* Tạo 1 dòng nhưng chưa active thiết bị do chưa đăng nhập hoàn tất */
                secEntities.Add(new Sec_User_Device_Session()
                {
                    PR_KEY = Guid.NewGuid(),
                    USER_ID = request.USER_ID,
                    DEVICE_ID = request.DEVICE_ID,
                    TOTP_SECRET = Functions.GeneratorSecret(),
                    FCM_TOKEN = request.FCM_TOKEN ?? string.Empty,
                    REFRESH_TOKEN = string.Empty,
                    REFRESH_TOKEN_EXPIRY_DATE = null,
                    IS_STATE = false,
                    IP_ADDRESS = request.IP_ADDRESS ?? string.Empty,
                    LAST_LOGIN_DATE = DateTime.Now,
                    LAST_ACCESS_DATE = DateTime.Now,
                    LAST_LOGOUT_DATE = null,
                });

                await _sesRepo.Insert(secEntities, tran);
                /* Commit */
                await _appRepo.CommitTransactionAsync(tran);

                return _mapper.Map<Sec_User_Device_SessionModel>(secEntities[0]);
            }
            catch (Exception)
            {
                /* Rollback */
                await _appRepo.RollbackTransactionAsync(tran);
                throw;
            }
            
        }

    }
}
