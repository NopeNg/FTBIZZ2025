using FTSvn.Bussiness.Service.Hrm.DM;
using FTSvn.Bussiness.Service.Sys;
using FTSvn.Data.Entities.Auth;
using Main;
using Microsoft.Extensions.DependencyInjection;
using Share.Constants;
using Share.Hrm.DM;
using Share.Permission;
using Share.Sys;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace FTSvn.Bussiness.Cache
{
    public static class SystemVarCache
    {
        private static volatile bool _isLoaded = false;
        private static IServiceScopeFactory _scopeFactory = null!;
        private static readonly SemaphoreSlim _semaphore = new(1, 1);
        private static ConcurrentDictionary<string, object> _cache = new ConcurrentDictionary<string, object>();

        private static void EnsureReady()
        {
            if (_scopeFactory == null)
                throw new InvalidOperationException("SystemVarCache chưa được khởi tạo qua pipeline khởi động.");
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
               
                List<SystemVarReload> list;
                using (var scope = _scopeFactory.CreateScope())
                {
                    // Lấy các service scoped từ scope này
                    var service = scope.ServiceProvider.GetRequiredService<ISys_SystemVarService>();
                    list = await service.GetSystemVarReload();
                }
                // Nếu service trả về null (lỗi kết nối/lỗi bất ngờ) -> return để bảo vệ cache cũ không bị mất
                if (list == null) return;

                // Tạo dictionary mới hoàn toàn (nếu list.Count == 0 thì newCache sẽ rỗng, giúp clear sạch cache cũ khi DB hết data)
                var newCache = new ConcurrentDictionary<string, object>(StringComparer.OrdinalIgnoreCase);
                foreach (var item in list)
                {
                    if (!string.IsNullOrWhiteSpace(item.VAR_NAME))
                    {
                        string key = item.VAR_NAME.Trim();
                        newCache[key] = item.VAR_VALUE;
                    }
                }

                Interlocked.Exchange(ref _cache, newCache);
                _isLoaded = true;
            }
            finally { _semaphore.Release(); }
            // Tạo một scope tạm thời để dùng các Scoped Service
        }
        public static ConcurrentDictionary<string, object> Get() => _cache;
        public static async Task<ConcurrentDictionary<string, object>> GetSystemVar() 
        {
            await LoadCache(); 
            return _cache;    
        }
        public static async Task<ConcurrentDictionary<string, object>> GetByHashSet(HashSet<string> hashlist)
        {
            await LoadCache();
            ConcurrentDictionary<string, object> result = new ConcurrentDictionary<string, object>();
            if (hashlist == null || !hashlist.Any()) return result;
            foreach (var key in hashlist)
            {
                if (_cache.TryGetValue(key, out var val) && val != null)
                {
                    result.TryAdd(key, val);
                }
            }
            return result;
        }
    }
    public class SystemVarReloadTask : IStartupTask
    {
        public async Task ExecuteAsync(IServiceProvider sp)
        {
            var scopeFactory = sp.GetRequiredService<IServiceScopeFactory>();
            SystemVarCache.Initialize(scopeFactory);
            await SystemVarCache.ReloadAsync();
        }
    }
    public class SystemVarCacheService : ISystemVarCacheService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        public SystemVarCacheService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;

            // Bơm thẳng scopeFactory sang SystemVarCache ngay từ lúc service được tạo
            // Đảm bảo không bao giờ bị null dù FTSMain có gọi trước AppInitializer!
            SystemVarCache.Initialize(scopeFactory);
        }
        public async Task<ConcurrentDictionary<string, object>> GetSystemVar() => await SystemVarCache.GetSystemVar();
    }
}
