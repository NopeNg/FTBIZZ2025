using FTSvn.Bussiness.Service.Auth;
using FTSvn.Bussiness.Service.Hrm.DM;
using Microsoft.Extensions.DependencyInjection;
using Share.Auth;
using Share.Hrm.DM;
using Share.Permission;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace FTSvn.Bussiness.Cache
{
    public static class UserGroupCache
    {
        private static volatile bool _isLoaded = false;
        private static IServiceScopeFactory _scopeFactory = null!;
        private static readonly SemaphoreSlim _semaphore = new(1, 1);
        private static ConcurrentDictionary<string, UserGroupReload> _cache = new ConcurrentDictionary<string, UserGroupReload>(StringComparer.OrdinalIgnoreCase);

        private static void EnsureReady()
        {
            if (_scopeFactory == null)
                throw new InvalidOperationException("PrOrgCache chưa được khởi tạo qua pipeline khởi động.");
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
                
                List<UserGroupReload> list;
                using (var scope = _scopeFactory.CreateScope())
                {
                    // Lấy các service scoped từ scope này
                    var service = scope.ServiceProvider.GetRequiredService<ISec_User_GroupService>();
                    list = await service.GetAllActiveAsync();
                }
                // Nếu service trả về null (lỗi kết nối/lỗi bất ngờ) -> return để bảo vệ cache cũ không bị mất
                if (list == null) return;

                // Tạo cây cache nháp hoàn toàn độc lập (Local Temp Cache)
                var newCache = new ConcurrentDictionary<string, UserGroupReload>(StringComparer.OrdinalIgnoreCase);

                var groups = list
                    .Where(b => !string.IsNullOrWhiteSpace(b.USER_GROUP_ID))
                    .GroupBy(b => b.USER_GROUP_ID.Trim());
                foreach (var g in groups)
                {
                    string key = g.Key;
                    var firstItem = g.First();
                    var r = newCache.GetOrAdd(key, _ => firstItem);
                }

                Interlocked.Exchange(ref _cache, newCache);
                _isLoaded = true;
            }
            finally { _semaphore.Release(); }
            // Tạo một scope tạm thời để dùng các Scoped Service
        }

        public static async Task<UserGroupReload> Get(string UserGroupId)
        {
            if (string.IsNullOrWhiteSpace(UserGroupId))
                return new UserGroupReload();
            await LoadCache();
            // 1. Thử lấy giá trị từ Cache theo ngôn ngữ hiện tại
            if (_cache.TryGetValue(UserGroupId, out var group))
            {
                return group; // Đã tìm thấy trong cache -> Trả về luôn
            }
            return new UserGroupReload();
        }
    }
    public class UserGroupReloadTask : IStartupTask
    {
        public async Task ExecuteAsync(IServiceProvider sp)
        {
            var scopeFactory = sp.GetRequiredService<IServiceScopeFactory>();
            UserGroupCache.Initialize(scopeFactory);
            await UserGroupCache.ReloadAsync();
        }
    }
}
