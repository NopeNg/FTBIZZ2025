using FTSvn.Bussiness.Service.Hrm.DM;
using Microsoft.Extensions.DependencyInjection;
using Share.Hrm.DM;
using Share.Permission;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace FTSvn.Bussiness.Cache
{
    public static class PrOrgCache
    {
        private static volatile bool _isLoaded = false;
        private static IServiceScopeFactory _scopeFactory = null!;
        private static readonly SemaphoreSlim _semaphore = new(1, 1);
        private static ConcurrentDictionary<string, PrOrgReload> _cache = new ConcurrentDictionary<string, PrOrgReload>(StringComparer.OrdinalIgnoreCase);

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
                List<PrOrgReload> list;
                using (var scope = _scopeFactory.CreateScope())
                {
                    // Lấy các service scoped từ scope này
                    var service = scope.ServiceProvider.GetRequiredService<IDm_Pr_Hr_OrganizationService>();
                    list = await service.GetPrOrgReload();
                }

                // Nếu service trả về null (lỗi kết nối/lỗi bất ngờ) -> return để bảo vệ cache cũ không bị mất
                if (list == null) return;
                // Tạo dictionary mới hoàn toàn (nếu list.Count == 0 thì newCache sẽ rỗng, giúp clear sạch cache cũ khi DB hết data)
                var newCache = new ConcurrentDictionary<string, PrOrgReload>(StringComparer.OrdinalIgnoreCase);

                var groups = list
                    .Where(b => !string.IsNullOrWhiteSpace(b.PR_ORGANIZATION_ID))
                    .GroupBy(b => b.PR_ORGANIZATION_ID.Trim());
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

        public static async Task<PrOrgReload> Get(string Pr_OrgId)
        {
            if (string.IsNullOrWhiteSpace(Pr_OrgId))
                return new PrOrgReload();
            await LoadCache();
            // 1. Thử lấy giá trị từ Cache theo ngôn ngữ hiện tại
            if (_cache.TryGetValue(Pr_OrgId, out var prOrg))
            {
                return prOrg; // Đã tìm thấy trong cache -> Trả về luôn
            }
            return new PrOrgReload();
        }
        public static async Task<string> GetListChildPrOrg(string Pr_OrgId)
        {
            PrOrgReload rs = await Get(Pr_OrgId);
            return rs.PR_LIST_CHILD_ORGANIZATION_ID;
        }
    }

    public class PrOrgCacheReloadTask : IStartupTask
    {
        public async Task ExecuteAsync(IServiceProvider sp)
        {
            var scopeFactory = sp.GetRequiredService<IServiceScopeFactory>();
            PrOrgCache.Initialize(scopeFactory);
            await PrOrgCache.ReloadAsync();
        }
    }

}
