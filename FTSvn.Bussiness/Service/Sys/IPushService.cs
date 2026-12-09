using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using FTSvn.Bussiness.Service.Auth;
using FTSvn.Data.Repositories.Sys;
using Main;
using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Share.Constants;
using Share.Sys;
using Share.Utilities;
using System;
using System.Collections.Generic;
using System.Text;

namespace FTSvn.Bussiness.Service.Sys
{
    public interface IPushService {
        Task<PushResultToken> Send(List<PushToken> request);
        Task<PushResultToken> SendRequest(PushRequest request);
        Task<PushResultToken> SendMulticast(PushNotify request);
        Task<PushResultFid> SendFid(List<PushToken> request);
        Task<PushResultFid> SendRequestFid(PushRequest request);
        Task<PushResultFid> SendMulticastFid(PushNotify request);
        Task<PushResultFid> SendMulticastFid(List<PushNotify> requests);
    }
    public class PushService: IPushService
    {
        private const int PreviewMaxLength = 100;
        protected readonly IMapper _mapper;
        private readonly ISec_UserDeviceSessionService _sesionService;
        
        public PushService(IMapper mapper, ISec_UserDeviceSessionService sessionService)
        {
            _mapper = mapper;
            _sesionService = sessionService;
        }

        /// <summary>
        /// Cắt nội dung đầy đủ thành preview ngắn để hiển thị trên notification bar.
        /// Cắt theo ranh giới từ (word boundary) để không bị đứt giữa chừng.
        /// </summary>
        private static string BuildPreview(string? fullBody, int maxLength = PreviewMaxLength)
        {
            if (string.IsNullOrWhiteSpace(fullBody)) return string.Empty;

            var normalized = fullBody.Replace("\r\n", " ").Replace("\n", " ").Trim();
            if (normalized.Length <= maxLength) return normalized;

            var truncated = normalized.Substring(0, maxLength);
            var lastSpace = truncated.LastIndexOf(' ');
            if (lastSpace > 0) truncated = truncated[..lastSpace];

            return $"{truncated}…";
        }

        private static Dictionary<string, string> BuildData(string? body, string? deepLink, Dictionary<string, string>? extra = null)
        {
            var data = new Dictionary<string, string>
            {
                { "click_action", "FLUTTER_NOTIFICATION_CLICK" },
                { "body",        body ?? string.Empty },
                { "deepLink",    string.IsNullOrWhiteSpace(deepLink) ? "FTSVN://notifications" : deepLink }
            };

            if (extra != null)
                foreach (var kv in extra)
                    data[kv.Key] = kv.Value;

            return data;
        }

        #region Gửi thông báo qua Token (phiên bản cũ < v3.5.0) 
        /// <summary>
        /// Send: Thông báo có tiêu đề, nội dung, link => đều khác nhau.
        /// </summary>
        public async Task<PushResultToken> Send(List<PushToken> request)
        {
            if (request == null || request.Count == 0)
            {
                throw new Exception("Danh sách thiết bị không được để trống.");
            }

            if (FirebaseApp.DefaultInstance == null)
            {
                throw new Exception("Firebase chưa được cấu hình.");
            }

            var devices = request
                .Where(x => !string.IsNullOrWhiteSpace(x.Token))
                .ToList();

            if (devices.Count == 0)
            {
                throw new Exception("Không có token hợp lệ.");
            }
            #pragma warning disable CS0618
            var allMessages = devices.Select(device => new Message
            {
                Token = device.Token,
                Notification = new Notification
                {
                    Title = device.Title,
                    Body = BuildPreview(device.Body)   // preview ngắn
                },
                Android = new AndroidConfig { Priority = Priority.High },
                Apns = new ApnsConfig
                {
                    Headers = new Dictionary<string, string> { { "apns-priority", "10" } },
                    Aps = new Aps { ContentAvailable = true, Sound = "default", Badge = 1, MutableContent = true }
                },
                Data = BuildData(device.Body, device.DeepLink, device.Data)
            }).ToList();
            #pragma warning restore CS0618

            int successCount = 0;
            int failureCount = 0;
            var invalidTokens = new List<string>();
            var failedTokens = new List<object>();

            // Chia batch tối đa 500 messages/lần (giới hạn Firebase)
            var batches = allMessages
                .Select((msg, index) => new { msg, index })
                .GroupBy(x => x.index / 500)
                .Select(g => g.Select(x => x.msg).ToList())
                .ToList();

            foreach (var batch in batches)
            {
                var result = await FirebaseMessaging.DefaultInstance.SendEachAsync(batch);

                successCount += result.SuccessCount;
                failureCount += result.FailureCount;

                for (int i = 0; i < result.Responses.Count; i++)
                {
                    var response = result.Responses[i];

                    if (response.IsSuccess)
                        continue;
                    #pragma warning disable CS0618
                    var token = batch[i].Token;
                    #pragma warning restore CS0618
                    failedTokens.Add(new
                    {
                        Token = token,
                        Error = response.Exception?.Message
                    });

                    if (response.Exception is FirebaseMessagingException firebaseEx)
                    {
                        if (firebaseEx.MessagingErrorCode == MessagingErrorCode.Unregistered)
                        {
                            invalidTokens.Add(token);
                        }
                    }
                    else if ((response.Exception?.Message ?? "").Contains("Requested entity was not found", StringComparison.OrdinalIgnoreCase))
                    {
                        invalidTokens.Add(token);
                    }
                }
            }

            invalidTokens = invalidTokens.Distinct().ToList();
            if (invalidTokens.Any())
            {
                await _sesionService.DeactivateInvalidFcmAsync(invalidTokens);
            }

            return new PushResultToken
            {
                TotalDevices = devices.Count,
                SuccessCount = successCount,
                FailureCount = failureCount,
                InvalidTokenCount = invalidTokens.Count,
                InvalidTokens = invalidTokens,
                FailedTokenCount = failedTokens.Count,
                FailedTokens = failedTokens
            };
        }
        /// <summary>
        /// SendRequest: Gửi thông báo có link khác nhau, tiêu đề và nội dung giống nhau
        /// </summary>
        public async Task<PushResultToken> SendRequest(PushRequest request)
        {
            if (request?.Devices == null || !request.Devices.Any())
            {
                throw new Exception("Dữ liệu request hoặc danh sách thiết bị không được để trống.");
            }

            if (FirebaseApp.DefaultInstance == null)
            {
                throw new Exception("Firebase chưa được cấu hình.");
            }

            if (string.IsNullOrWhiteSpace(request.Title))
            {
                throw new Exception("Tiêu đề không được để trống.");
            }

            if (string.IsNullOrWhiteSpace(request.Body))
            {
                throw new Exception("Nội dung không được để trống.");
            }

            var devices = request.Devices
                .Where(x => !string.IsNullOrWhiteSpace(x.Token))
                .ToList();

            if (!devices.Any())
            {
                throw new Exception("Không có token hợp lệ.");
            }
            #pragma warning disable CS0618
            var allMessages = devices.Select(device => new Message
            {
                Token = device.Token,
                Notification = new Notification
                {
                    Title = request.Title,
                    Body = BuildPreview(request.Body)
                },
                Android = new AndroidConfig { Priority = Priority.High },
                Apns = new ApnsConfig
                {
                    Headers = new Dictionary<string, string> { { "apns-priority", "10" } },
                    Aps = new Aps { ContentAvailable = true, Sound = "default", Badge = 1, MutableContent = true }
                },
                Data = BuildData(request.Body, device.DeepLink, device.Data)
            }).ToList();
            #pragma warning restore CS0618
            int successCount = 0;
            int failureCount = 0;
            var invalidTokens = new List<string>();
            var failedTokens = new List<object>();

            // Chia batch tối đa 500 messages/lần (giới hạn Firebase)
            var batches = allMessages
                .Select((msg, index) => new { msg, index })
                .GroupBy(x => x.index / 500)
                .Select(g => g.Select(x => x.msg).ToList())
                .ToList();

            foreach (var batch in batches)
            {
                var result = await FirebaseMessaging.DefaultInstance.SendEachAsync(batch);

                successCount += result.SuccessCount;
                failureCount += result.FailureCount;

                for (int i = 0; i < result.Responses.Count; i++)
                {
                    var response = result.Responses[i];

                    if (response.IsSuccess)
                        continue;
                    #pragma warning disable CS0618
                    var token = batch[i].Token;
                    #pragma warning restore CS0618
                    failedTokens.Add(new
                    {
                        Token = token,
                        Error = response.Exception?.Message
                    });

                    if (response.Exception is FirebaseMessagingException firebaseEx)
                    {
                        if (firebaseEx.MessagingErrorCode == MessagingErrorCode.Unregistered
                            || firebaseEx.MessagingErrorCode == MessagingErrorCode.InvalidArgument)
                        {
                            invalidTokens.Add(token);
                        }
                    }
                    else
                    {
                        var errorMessage = response.Exception?.Message ?? string.Empty;
                        if (errorMessage.Contains("Requested entity was not found", StringComparison.OrdinalIgnoreCase))
                        {
                            invalidTokens.Add(token);
                        }
                    }
                }
            }

            invalidTokens = invalidTokens.Distinct().ToList();
            if (invalidTokens.Any())
            {
                await _sesionService.DeactivateInvalidFcmAsync(invalidTokens);
            }

            return new PushResultToken
            {
                TotalDevices = devices.Count,
                SuccessCount = successCount,
                FailureCount = failureCount,
                InvalidTokenCount = invalidTokens.Count,
                InvalidTokens = invalidTokens,
                FailedTokenCount = failedTokens.Count,
                FailedTokens = failedTokens
            };
        }
        /// <summary>
        /// SendMulticast: Thông báo đẩy có chung title, nội dung, và link
        /// </summary>
        public async Task<PushResultToken> SendMulticast(PushNotify request)
        {
            if (request == null || request.Tokens.Count == 0)
            {
                throw new Exception("Danh sách thiết bị không được để trống.");
            }
            if (string.IsNullOrWhiteSpace(request.Title))
            {
                throw new Exception("Tiêu đề không được để trống.");
            }
            if (string.IsNullOrWhiteSpace(request.Body))
            {
                throw new Exception("Nội dung không được để trống.");
            }
            if (FirebaseApp.DefaultInstance == null)
            {
                throw new Exception("FireBase chưa được cấu hình.");
            }

            var tokens = request.Tokens
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct()
                .ToList();

            int successCount = 0;
            int failureCount = 0;

            var invalidTokens = new List<string>();
            var failedTokens = new List<object>();

            var batches = tokens
                .Select((token, index) => new { token, index })
                .GroupBy(x => x.index / 500)
                .Select(g => g.Select(x => x.token).ToList())
                .ToList();
            foreach (var batch in batches)
            {
                #pragma warning disable CS0618
                var message = new MulticastMessage
                {
                    Tokens = batch,
                    Notification = new Notification
                    {
                        Title = request.Title,
                        Body = BuildPreview(request.Body)
                    },
                    Android = new AndroidConfig
                    {
                        Priority = Priority.High
                    },

                    Apns = new ApnsConfig
                    {
                        Headers = new Dictionary<string, string>
                        {
                            { "apns-priority", "10" }
                        },
                        Aps = new Aps
                        {
                            ContentAvailable = true,
                            Sound = "default", // SỬA: Thêm sound cho Multicast iOS
                            Badge = 1,          // SỬA: Thêm badge cho Multicast iOS
                            MutableContent = true

                        }
                    },

                    Data = BuildData(request.Body, request.DeepLink, request.Data)
                };
                #pragma warning restore CS0618
                var response = await FirebaseMessaging.DefaultInstance.SendEachForMulticastAsync(message);

                successCount += response.SuccessCount;
                failureCount += response.FailureCount;

                for (int i = 0; i < response.Responses.Count; i++)
                {
                    var item = response.Responses[i];

                    if (item.IsSuccess)
                        continue;

                    var token = batch[i];

                    failedTokens.Add(new
                    {
                        Token = token,
                        Error = item.Exception?.Message
                    });

                    if (item.Exception is FirebaseMessagingException firebaseEx)
                    {
                        if (firebaseEx.MessagingErrorCode == MessagingErrorCode.Unregistered)
                        {
                            invalidTokens.Add(token);

                        }
                    }
                    else
                    {
                        var errorMessage = item.Exception?.Message ?? string.Empty;

                        if (errorMessage.Contains("Requested entity was not found", StringComparison.OrdinalIgnoreCase))
                        {
                            invalidTokens.Add(token);
                        }
                    }
                }
            }

            invalidTokens = invalidTokens.Distinct().ToList();
            if (invalidTokens.Any())
            {
                await _sesionService.DeactivateInvalidFcmAsync(invalidTokens);
            }

            return new PushResultToken
            {
                TotalDevices = tokens.Count,
                SuccessCount = successCount,
                FailureCount = failureCount,
                InvalidTokenCount = invalidTokens.Count,
                InvalidTokens = invalidTokens,
                FailedTokenCount = failedTokens.Count,
                FailedTokens = failedTokens
            };
        }
        #endregion


        #region Gửi thông báo qua FID (phiên bản mới từ 3.6.0) 
        /// <summary>
        /// Send: Thông báo có tiêu đề, nội dung, link => đều khác nhau.
        /// </summary>
        public async Task<PushResultFid> SendFid(List<PushToken> request)
        {
            if (request == null || request.Count == 0)
            {
                throw new Exception(_sesionService.TranslateSys("MSG_LIST_PUSH_REQUEST_INVALID", "Danh List<PushToken> không được để trống."));
            }

            if (FirebaseApp.DefaultInstance == null)
            {
                throw new Exception(_sesionService.TranslateSys("MSG_FIREBASE_INSTANCE_INVALID", "Firebase chưa được cấu hình."));
            }

            var devices = request
                .Where(x => !string.IsNullOrWhiteSpace(x.Fid))
                .ToList();

            if (devices.Count == 0)
            {
                throw new Exception(_sesionService.TranslateSys("MSG_FID_INVALID", "Chưa có Fid không hợp lệ"));
            }

            var allMessages = devices.Select(device => new Message
            {
                Fid = device.Fid,
                Notification = new Notification
                {
                    Title = device.Title,
                    Body = BuildPreview(device.Body)   // preview ngắn
                },
                Android = new AndroidConfig { Priority = Priority.High },
                Apns = new ApnsConfig
                {
                    Headers = new Dictionary<string, string> { { "apns-priority", "10" } },
                    Aps = new Aps { ContentAvailable = true, Sound = "default", Badge = 1, MutableContent = true }
                },
                Data = BuildData(device.Body, device.DeepLink, device.Data)
            }).ToList();

            int successCount = 0;
            int failureCount = 0;
            var invalidFids = new List<string>();
            var failedFids = new List<object>();

            // Chia batch tối đa 500 messages/lần (giới hạn Firebase)
            var batches = allMessages
                .Select((msg, index) => new { msg, index })
                .GroupBy(x => x.index / 500)
                .Select(g => g.Select(x => x.msg).ToList())
                .ToList();

            foreach (var batch in batches)
            {
                var result = await FirebaseMessaging.DefaultInstance.SendEachAsync(batch);

                successCount += result.SuccessCount;
                failureCount += result.FailureCount;

                for (int i = 0; i < result.Responses.Count; i++)
                {
                    var response = result.Responses[i];

                    if (response.IsSuccess)
                        continue;

                    var fid = batch[i].Fid;

                    failedFids.Add(new
                    {
                        Fid = fid,
                        Error = response.Exception?.Message
                    });

                    if (response.Exception is FirebaseMessagingException firebaseEx)
                    {
                        if (firebaseEx.MessagingErrorCode == MessagingErrorCode.Unregistered)
                        {
                            invalidFids.Add(fid);
                        }
                    }
                    else if ((response.Exception?.Message ?? "").Contains("Requested entity was not found", StringComparison.OrdinalIgnoreCase))
                    {
                        invalidFids.Add(fid);
                    }
                }
            }

            invalidFids = invalidFids.Distinct().ToList();
            if (invalidFids.Any())
            {
                await _sesionService.DeactivateInvalidFcmAsync(invalidFids);
            }

            return new PushResultFid
            {
                TotalDevices = devices.Count,
                SuccessCount = successCount,
                FailureCount = failureCount,
                InvalidFidCount = invalidFids.Count,
                InvalidFids = invalidFids,
                FailedFidCount = failedFids.Count,
                FailedFids = failedFids
            };
        }
        /// <summary>
        /// SendRequest: Gửi thông báo có link khác nhau, tiêu đề và nội dung giống nhau
        /// </summary>
        public async Task<PushResultFid> SendRequestFid(PushRequest request)
        {
            if (request?.Devices == null || !request.Devices.Any())
            {
                throw new Exception(_sesionService.TranslateSys("MSG_LIST_PUSH_REQUEST_INVALID", "Dữ liệu request hoặc danh sách thiết bị không được để trống."));
            }

            if (FirebaseApp.DefaultInstance == null)
            {
                throw new Exception(_sesionService.TranslateSys("MSG_FIREBASE_INSTANCE_INVALID", "Firebase chưa được cấu hình."));
            }

            if (string.IsNullOrWhiteSpace(request.Title))
            {
                throw new Exception(_sesionService.TranslateSys("MSG_FID_TITLE_INVALID", "Tiêu đề không được để trống."));
            }

            if (string.IsNullOrWhiteSpace(request.Body))
            {
                throw new Exception(_sesionService.TranslateSys("MSG_FID_BODY_INVALID", "Nội dung không được để trống."));
            }

            var devices = request.Devices
                .Where(x => !string.IsNullOrWhiteSpace(x.Fid))
                .ToList();

            if (!devices.Any())
            {
                throw new Exception(_sesionService.TranslateSys("MSG_FID_INVALID", "Chưa có Fid không hợp lệ"));
            }

            var allMessages = devices.Select(device => new Message
            {
                Fid = device.Fid,
                Notification = new Notification
                {
                    Title = request.Title,
                    Body = BuildPreview(request.Body)
                },
                Android = new AndroidConfig { Priority = Priority.High },
                Apns = new ApnsConfig
                {
                    Headers = new Dictionary<string, string> { { "apns-priority", "10" } },
                    Aps = new Aps { ContentAvailable = true, Sound = "default", Badge = 1, MutableContent = true }
                },
                Data = BuildData(request.Body, device.DeepLink, device.Data)
            }).ToList();

            int successCount = 0;
            int failureCount = 0;
            var invalidFids = new List<string>();
            var failedFids = new List<object>();

            // Chia batch tối đa 500 messages/lần (giới hạn Firebase)
            var batches = allMessages
                .Select((msg, index) => new { msg, index })
                .GroupBy(x => x.index / 500)
                .Select(g => g.Select(x => x.msg).ToList())
                .ToList();

            foreach (var batch in batches)
            {
                var result = await FirebaseMessaging.DefaultInstance.SendEachAsync(batch);

                successCount += result.SuccessCount;
                failureCount += result.FailureCount;

                for (int i = 0; i < result.Responses.Count; i++)
                {
                    var response = result.Responses[i];

                    if (response.IsSuccess)
                        continue;

                    var fid = batch[i].Fid;

                    failedFids.Add(new
                    {
                        Fid = fid,
                        Error = response.Exception?.Message
                    });

                    if (response.Exception is FirebaseMessagingException firebaseEx)
                    {
                        if (firebaseEx.MessagingErrorCode == MessagingErrorCode.Unregistered
                            || firebaseEx.MessagingErrorCode == MessagingErrorCode.InvalidArgument)
                        {
                            invalidFids.Add(fid);
                        }
                    }
                    else
                    {
                        var errorMessage = response.Exception?.Message ?? string.Empty;
                        if (errorMessage.Contains("Requested entity was not found", StringComparison.OrdinalIgnoreCase))
                        {
                            invalidFids.Add(fid);
                        }
                    }
                }
            }

            invalidFids = invalidFids.Distinct().ToList();
            if (invalidFids.Any())
            {
                await _sesionService.DeactivateInvalidFcmAsync(invalidFids);
            }

            return new PushResultFid
            {
                TotalDevices = devices.Count,
                SuccessCount = successCount,
                FailureCount = failureCount,
                InvalidFidCount = invalidFids.Count,
                InvalidFids = invalidFids,
                FailedFidCount = failedFids.Count,
                FailedFids = failedFids
            };
        }
        /// <summary>
        /// SendMulticast: Thông báo đẩy có chung title, nội dung, và link
        /// </summary>
        public async Task<PushResultFid> SendMulticastFid(PushNotify request)
            => await SendMulticastFid(new List<PushNotify> { request });

        /// <summary>
        /// SendMulticast: danh sách Thông báo đẩy có chung title, nội dung, và link
        /// </summary>
        public async Task<PushResultFid> SendMulticastFid(List<PushNotify> requests)
        {
            if (requests == null || !requests.Any())
            {
                throw new Exception(_sesionService.TranslateSys("MSG_LIST_PUSH_REQUEST_INVALID", "Dữ liệu request hoặc danh sách thiết bị không được để trống."));
            }
            if (FirebaseApp.DefaultInstance == null)
            {
                throw new Exception(_sesionService.TranslateSys("MSG_FIREBASE_INSTANCE_INVALID", "Firebase chưa được cấu hình."));
            }

            int totalDevices = 0;
            int successCount = 0;
            int failureCount = 0;

            var invalidFids = new List<string>();
            var failedFids = new List<object>();

            for (int reqIndex = 0; reqIndex < requests.Count; reqIndex++)
            {
                var request = requests[reqIndex];

                // Kiểm tra request hoặc danh sách thiết bị rỗng -> bỏ qua
                if (request == null || request.Fids == null || request.Fids.Count == 0)
                {
                    failedFids.Add(new
                    {
                        RequestIndex = reqIndex,
                        Fids = request?.Fids,
                        Error = _sesionService.TranslateSys("MSG_LIST_PUSH_REQUEST_INVALID_INDEX", "Dữ liệu request hoặc thiết bị không được để trống tại vị trí: ") + $"{reqIndex}"
                    });
                    failureCount++;
                    continue;
                }

                // Kiểm tra Tiêu đề -> Không throw mà ghi nhận lỗi, tăng failureCount và continue
                if (string.IsNullOrWhiteSpace(request.Title))
                {
                    failedFids.Add(new
                    {
                        RequestIndex = reqIndex,
                        Fids = request.Fids,
                        Error = _sesionService.TranslateSys("MSG_FID_TITLE_INVALID_INDEX", "Tiêu đề không được để trống tại vị trí: ") + $"{reqIndex}"
                    });
                    failureCount++;
                    continue;
                }

                // Kiểm tra Nội dung -> Không throw mà ghi nhận lỗi, tăng failureCount và continue
                if (string.IsNullOrWhiteSpace(request.Body))
                {
                    failedFids.Add(new
                    {
                        RequestIndex = reqIndex,
                        Fids = request.Fids,
                        Error = _sesionService.TranslateSys("MSG_FID_BODY_INVALID_INDEX", "Nội dung không được để trống tại vị trí: ") + $"{reqIndex}"
                    });
                    failureCount++;
                    continue;
                }

                var fids = request.Fids
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Distinct()
                    .ToList();

                if (!fids.Any()) continue;

                totalDevices += fids.Count;

                var batches = fids
                    .Select((fid, index) => new { fid, index })
                    .GroupBy(x => x.index / 500)
                    .Select(g => g.Select(x => x.fid).ToList())
                    .ToList();

                foreach (var batch in batches)
                {
                    var message = new MulticastMessage
                    {
                        Fids = batch,
                        Notification = new Notification
                        {
                            Title = request.Title,
                            Body = BuildPreview(request.Body)
                        },
                        Android = new AndroidConfig
                        {
                            Priority = Priority.High
                        },
                        Apns = new ApnsConfig
                        {
                            Headers = new Dictionary<string, string>
                            {
                                { "apns-priority", "10" }
                            },
                            Aps = new Aps
                            {
                                ContentAvailable = true,
                                Sound = "default",
                                Badge = 1,
                                MutableContent = true
                            }
                        },
                        Data = BuildData(request.Body, request.DeepLink, request.Data)
                    };

                    var response = await FirebaseMessaging.DefaultInstance.SendEachForMulticastAsync(message);

                    successCount += response.SuccessCount;
                    failureCount += response.FailureCount;

                    for (int i = 0; i < response.Responses.Count; i++)
                    {
                        var item = response.Responses[i];

                        if (item.IsSuccess)
                            continue;

                        var fid = batch[i];

                        failedFids.Add(new
                        {
                            RequestIndex = reqIndex,
                            Fid = fid,
                            Error = item.Exception?.Message
                        });

                        if (item.Exception is FirebaseMessagingException firebaseEx)
                        {
                            if (firebaseEx.MessagingErrorCode == MessagingErrorCode.Unregistered)
                            {
                                invalidFids.Add(fid);
                            }
                        }
                        else
                        {
                            var errorMessage = item.Exception?.Message ?? string.Empty;

                            if (errorMessage.Contains("Requested entity was not found", StringComparison.OrdinalIgnoreCase))
                            {
                                invalidFids.Add(fid);
                            }
                        }
                    }
                }
            }

            invalidFids = invalidFids.Distinct().ToList();
            if (invalidFids.Any())
            {
                await _sesionService.DeactivateInvalidFcmAsync(invalidFids);
            }

            return new PushResultFid
            {
                TotalDevices = totalDevices,
                SuccessCount = successCount,
                FailureCount = failureCount,
                InvalidFidCount = invalidFids.Count,
                InvalidFids = invalidFids,
                FailedFidCount = failedFids.Count,
                FailedFids = failedFids
            };
        }

        #endregion


    }
}
