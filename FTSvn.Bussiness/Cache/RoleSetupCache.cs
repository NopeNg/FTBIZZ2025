using FTSvn.Bussiness.Service.JobTran;
using Main;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Share.Hrm.Hr;
using Share.JobTran;
using Share.Permission;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace FTSvn.Bussiness.Cache
{
    public static class RoleSetupCache
    {
        private static volatile bool _isLoaded = false;
        private static IServiceScopeFactory _scopeFactory = null!;
        private static readonly SemaphoreSlim _semaphore = new(1, 1);
        // Key ngoài: JOB_TRAN_ID
        // Dictionary bên trong: Key = ROLE_ID, Value = RoleSetupInfo
        private static ConcurrentDictionary<string, Dictionary<string, RoleSetupInfo>> _cache =
            new ConcurrentDictionary<string, Dictionary<string, RoleSetupInfo>>(StringComparer.OrdinalIgnoreCase);
        private static void EnsureReady()
        {
            if (_scopeFactory == null)
                throw new InvalidOperationException("RoleSetupCache chưa được khởi tạo qua pipeline khởi động.");
        }

        // Được gọi tự động khi task khởi chạy, không sợ lặp
        internal static void Initialize(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
            EnsureReady();
        }

        public static async Task LoadCache()
        {
            if (_isLoaded)
            {
                return;
            }
            await ReloadAsync();
        }
        public static async Task ReloadAsync()
        {
            await _semaphore.WaitAsync();
            try
            {
                List<RoleSetupReload> roleSetups;
                using (var scope = _scopeFactory.CreateScope())
                {
                    // Lấy các service scoped từ scope này
                    var cacheService = scope.ServiceProvider.GetRequiredService<IJT_Role_SetupService>();
                    roleSetups = await cacheService.GetAllActiveAsync();
                }
                // Nếu service trả về null (lỗi kết nối/lỗi bất ngờ) -> return để bảo vệ cache cũ không bị mất
                if (roleSetups == null) return;

                // Tạo dictionary mới hoàn toàn (nếu list.Count == 0 thì newCache sẽ rỗng, giúp clear sạch cache cũ khi DB hết data)
                var newCache = new ConcurrentDictionary<string, Dictionary<string, RoleSetupInfo>>(StringComparer.OrdinalIgnoreCase);
                foreach (var item in roleSetups)
                {
                    string jobTranId = item.JOB_TRAN_ID?.Trim() ?? string.Empty;
                    string roleId = item.ROLE_ID?.Trim() ?? string.Empty;

                    if (string.IsNullOrEmpty(jobTranId) || string.IsNullOrEmpty(roleId))
                        continue;

                    if (!newCache.TryGetValue(jobTranId, out var roleMap))
                    {
                        roleMap = new Dictionary<string, RoleSetupInfo>(StringComparer.OrdinalIgnoreCase);
                        newCache[jobTranId] = roleMap;
                    }
                    roleMap[roleId] = new RoleSetupInfo
                    {
                        IS_SEND_EMAIL = item.IS_SEND_EMAIL,
                        IS_SEND_FCM = item.IS_SEND_FCM,
                        IS_ZALO = item.IS_ZALO,
                        IS_WECOM = item.IS_WECOM
                    };
                }
                
                Interlocked.Exchange(ref _cache, newCache);
                _isLoaded = true;
            }
            finally {
                // 3. Thằng đầu tiên làm xong, nhả khóa. 
                // Các thằng đang xếp hàng chờ lần lượt được thả ra. 
                // Lúc chúng nó lao vào dùng thì cache đã có sẵn dữ liệu mới tinh do thằng đầu tiên vừa nạp!
                _semaphore.Release(); 
            }
        }

        /// <summary>
        /// Lấy toàn bộ danh sách thiết lập role theo JobTranId
        /// </summary>
        public static async Task<Dictionary<string, RoleSetupInfo>> GetByJobTran(string jobTranId)
        {
            await LoadCache();

            if (string.IsNullOrWhiteSpace(jobTranId))
                return new Dictionary<string, RoleSetupInfo>();

            if (_cache.TryGetValue(jobTranId.Trim(), out var roleMap))
            {
                return roleMap;
            }
            return new Dictionary<string, RoleSetupInfo>();
        }

        /// <summary>
        /// Lấy chi tiết cấu hình thiết lập của 1 Role cụ thể trong 1 JobTranId
        /// </summary>
        public static async Task<RoleSetupInfo?> Get(string jobTranId, string roleId)
        {
            await LoadCache();

            if (string.IsNullOrWhiteSpace(jobTranId) || string.IsNullOrWhiteSpace(roleId))
                return null;

            if (_cache.TryGetValue(jobTranId.Trim(), out var roleMap))
            {
                if (roleMap.TryGetValue(roleId.Trim(), out var setupInfo))
                {
                    return setupInfo;
                }
            }
            return null;
        }
    }

    public class RoleSetupCacheReloadTask : IStartupTask
    {
        public async Task ExecuteAsync(IServiceProvider sp)
        {
            var scopeFactory = sp.GetRequiredService<IServiceScopeFactory>();
            RoleSetupCache.Initialize(scopeFactory);
            await RoleSetupCache.ReloadAsync();
        }
    }
}
