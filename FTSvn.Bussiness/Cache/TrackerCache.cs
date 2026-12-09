using FTSvn.Bussiness.Service.Auth;
using FTSvn.Bussiness.Service.Sys;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Share.Auth;
using Share.Permission;
using Share.Sys;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace FTSvn.Bussiness.Cache
{
    public static class TrackerCache
    {
        private static volatile bool _isLoaded = false;
        private static IServiceScopeFactory _scopeFactory = null!;
        private static readonly SemaphoreSlim _semaphore = new(1, 1);
        private static ConcurrentDictionary<string, DateTime> _cache = new ConcurrentDictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);

        // Action để nhận danh sách bảng thay đổi và tự xử lý bên ngoài
        private static Action<List<string>>? _onTablesChangedCallback;
        private static CancellationTokenSource? _cts;

        private static void EnsureReady()
        {
            if (_scopeFactory == null)
                throw new InvalidOperationException("TrackerCache chưa được khởi tạo qua pipeline khởi động.");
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
                var newCache = new ConcurrentDictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);

                using (var scope = _scopeFactory.CreateScope())
                {
                    // Lấy các service scoped từ scope này
                    var service = scope.ServiceProvider.GetRequiredService<ISys_Cache_TrackerService>();

                    // Gọi logic của bạn
                    List<TrackerReload> list = await service.GetTrackerReload();
                    if (list != null)
                    {
                        foreach (var item in list)
                        {
                            if (!string.IsNullOrWhiteSpace(item.ID))
                            {
                                string key = item.ID.Trim();
                                newCache[key] = item.LAST;
                            }
                        }
                    }
                }
                Interlocked.Exchange(ref _cache, newCache);
                _isLoaded = true;
            }
            finally { _semaphore.Release(); }
            // Tạo một scope tạm thời để dùng các Scoped Service
        }

        public static ConcurrentDictionary<string, DateTime> Get() => _cache;

        /// <summary>
        /// Kiểm tra thay đổi: So sánh cache cũ với dữ liệu mới từ DB.
        /// Trả về danh sách các ID (tên bảng) đã bị thay đổi thời gian LAST.
        /// </summary>
        public static async Task<List<string>> CheckAndRefreshAsync()
        {
            var changedTables = new List<string>();

            await _semaphore.WaitAsync();
            try
            {
                List<TrackerReload> latestList;
                using (var scope = _scopeFactory.CreateScope())
                {
                    var service = scope.ServiceProvider.GetRequiredService<ISys_Cache_TrackerService>();
                    latestList = await service.GetTrackerReload();
                }

                if (latestList == null) return changedTables;

                var newCache = new ConcurrentDictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);

                foreach (var item in latestList) 
                {
                    if (string.IsNullOrWhiteSpace(item.ID)) continue;
                    string key = item.ID.Trim();
                    newCache[key] = item.LAST;

                    // So sánh với cache cũ
                    if (_cache.TryGetValue(key, out var oldLast))
                    {
                        if (item.LAST > oldLast)
                        {
                            changedTables.Add(key);
                        }
                    }
                    else
                    {
                        // Bảng mới xuất hiện lần đầu
                        changedTables.Add(key);
                    }
                }

                // Hoán đổi cache mới thành cache cũ cho lần so sánh sau
                Interlocked.Exchange(ref _cache, newCache);
                _isLoaded = true;
            }
            finally
            {
                _semaphore.Release();
            }

            return changedTables;
        }

        /// <summary>
        /// Kích hoạt cơ chế tự động quét ngầm định kỳ (Thay thế BackgroundService)
        /// </summary>
        /// <param name="period">Chu kỳ quét (ví dụ: 3 phút)</param>
        /// <param name="onChanged">Hành động xử lý khi có bảng thay đổi</param>
        public static void StartAutoRefresh(TimeSpan period, Action<List<string>> onChanged)
        {
            _onTablesChangedCallback = onChanged;
            _cts = new CancellationTokenSource();

            // Chạy task ngầm dùng PeriodicTimer ngay trong lòng class cache
            _ = Task.Run(async () =>
            {
                using var timer = new PeriodicTimer(period);
                try
                {
                    while (await timer.WaitForNextTickAsync(_cts.Token))
                    {
                        var changedTables = await CheckAndRefreshAsync();
                        if (changedTables != null && changedTables.Count > 0)
                        {
                            // Bắn sự kiện ra ngoài để tầng nghiệp vụ tự gọi các cache tương ứng
                            _onTablesChangedCallback?.Invoke(changedTables);
                        }
                    }
                }
                catch (OperationCanceledException) { }
            }, _cts.Token);
        }

    }

    public class TrackerReloadTask : IStartupTask
    {
        public async Task ExecuteAsync(IServiceProvider sp)
        {
            var scopeFactory = sp.GetRequiredService<IServiceScopeFactory>();
            TrackerCache.Initialize(scopeFactory);

            // 1. Nạp cache lần đầu khi khởi động
            await TrackerCache.ReloadAsync();
            // 2. Lấy IConfiguration từ DI container
            var configuration = sp.GetRequiredService<IConfiguration>();

            // Đọc số phút từ appsettings.json, nếu không tìm thấy hoặc lỗi thì mặc định là 3 phút
            int intervalMinutes = configuration.GetValue<int>("CacheSettings:TrackerSyncIntervalMinutes");
            if (intervalMinutes <= 0)
            {
                intervalMinutes = 3;
            }

            // 3. Kích hoạt luôn timer ngầm kiểm tra mỗi 3 phút
            TrackerCache.StartAutoRefresh(TimeSpan.FromMinutes(3), async changedTables =>
            {
                // Dùng HashSet để gom nhóm và tự động loại bỏ các hàm reload bị trùng lặp
                var reloadActions = new HashSet<Func<Task>>();

                foreach (var tableName in changedTables)
                {
                    switch (tableName.ToUpper())
                    {
                        case "SYS_SYSTEMVAR":
                            // Gọi hàm reload của bảng SystemVar ở đây
                            reloadActions.Add(SystemVarCache.ReloadAsync);
                            break;
                        case "SYS_TRANSLATE":
                            reloadActions.Add(SysTranslateCache.ReloadAsync);
                            break;
                        case "SEC_USER_GROUP":
                            reloadActions.Add(UserGroupCache.ReloadAsync);
                            break;
                        case "DM_ORGANIZATION":
                            reloadActions.Add(OrgCache.ReloadAsync);
                            break;
                        case "DM_PR_HR_ORGANIZATION":
                            reloadActions.Add(PrOrgCache.ReloadAsync);
                            break;
                        case "JOB_TRAN":
                            reloadActions.Add(JobTranCache.ReloadAsync);
                            break;
                        case "JT_BRANCH":
                            {
                                reloadActions.Add(BranchStepCache.ReloadAsync);
                                reloadActions.Add(JTBranchCache.ReloadAsync);
                                break;
                            }
                        case "JT_BRANCH_STEP":
                            {
                                reloadActions.Add(BranchStepCache.ReloadAsync);
                                reloadActions.Add(JTBranchCache.ReloadAsync);
                                break;
                            }
                        case "JOB_TRAN_ROLE_ASSIGMENT":
                            {
                                reloadActions.Add(RoleOrgCache.ReloadAsync);
                                reloadActions.Add(BranchStepCache.ReloadAsync);
                                reloadActions.Add(JTBranchCache.ReloadAsync);
                                break;
                            }
                        case "JT_ROLE_SETUP":
                            reloadActions.Add(RoleSetupCache.ReloadAsync);
                            break;
                        case "SEC_USER":
                            reloadActions.Add(PermissionCache.ReloadAsync);
                            break;
                        case "SEC_PERMISSION_API":
                            reloadActions.Add(PermissionCache.ReloadAsync);
                            break;
                        case "HR_EMPLOYEE_INFO":
                            {
                                reloadActions.Add(PermissionCache.ReloadAsync);
                                reloadActions.Add(EmployeeViewCache.ReloadAsync);
                                break;
                            }
                        case "HR_EMPLOYEE_SIGN":
                            reloadActions.Add(PermissionCache.ReloadAsync);
                            break;
                    }
                }
                // Thực thi lần lượt các hàm reload đã được gom nhóm và khử trùng lặp
                foreach (var action in reloadActions)
                {
                    await action();
                }

            });
        }
    }
}
