using FTSvn.Bussiness.Service.Hrm.DM;
using FTSvn.Bussiness.Service.JobTran;
using FTSvn.Data.Entities.Hrm.DM;
using Microsoft.Extensions.DependencyInjection;
using Share.Hrm.DM;
using Share.JobTran;
using Share.Permission;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace FTSvn.Bussiness.Cache
{
    public static class OrgCache
    {
        private static volatile bool _isLoaded = false;
        private static IServiceScopeFactory _scopeFactory = null!;
        private static readonly SemaphoreSlim _semaphore = new(1, 1);
        private static ConcurrentDictionary<string, OrgReload> _cache = new ConcurrentDictionary<string, OrgReload>(StringComparer.OrdinalIgnoreCase);

        private static void EnsureReady()
        {
            if (_scopeFactory == null)
                throw new InvalidOperationException("OrgCache chưa được khởi tạo qua pipeline khởi động.");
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
                List<OrgReload> list;
                using (var scope = _scopeFactory.CreateScope())
                {
                    // Lấy các service scoped từ scope này
                    var service = scope.ServiceProvider.GetRequiredService<IDm_OrganizationService>();
                    list = await service.GetOrgReload();
                }
                // Nếu service trả về null (lỗi kết nối/lỗi bất ngờ) -> return để bảo vệ cache cũ không bị mất
                if (list == null) return;

                // Tạo dictionary mới hoàn toàn (nếu list.Count == 0 thì newCache sẽ rỗng, giúp clear sạch cache cũ khi DB hết data)
                var newCache = new ConcurrentDictionary<string, OrgReload>(StringComparer.OrdinalIgnoreCase);

                var groups = list
                    .Where(b => !string.IsNullOrWhiteSpace(b.ORGANIZATION_ID))
                    .GroupBy(b => b.ORGANIZATION_ID.Trim());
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

        public static async Task<OrgReload> Get(string Org_Id)
        {
            if (string.IsNullOrWhiteSpace(Org_Id))
                return new OrgReload();
            await LoadCache();
            // 1. Thử lấy giá trị từ Cache theo ngôn ngữ hiện tại
            if (_cache.TryGetValue(Org_Id, out var org))
            {
                return org; // Đã tìm thấy trong cache -> Trả về luôn
            }
            return new OrgReload();
        }
        public static async Task<string> GetListChildOrganizationID(string Org_Id)
        {
            OrgReload rs = await Get(Org_Id);
            return rs.ListChildOrganizationID;
        }
        public static async Task<string> GetParentOrganizationID(string Org_Id)
        {
            OrgReload rs = await Get(Org_Id);
            return rs.ParentOrganizationID;
        }
        

    }
    public class OrgCacheReloadTask : IStartupTask
    {
        public async Task ExecuteAsync(IServiceProvider sp)
        {
            var scopeFactory = sp.GetRequiredService<IServiceScopeFactory>();
            OrgCache.Initialize(scopeFactory);
            await OrgCache.ReloadAsync();
        }
    }
}
