using FTSvn.Bussiness.Service.Hrm.DM;
using FTSvn.Bussiness.Service.Hrm.Hr;
using FTSvn.Bussiness.Service.JobTran;
using Main.Utilities;
using Microsoft.Extensions.DependencyInjection;
using Share.Hrm.DM;
using Share.Hrm.Hr;
using Share.JobTran;
using Share.Permission;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace FTSvn.Bussiness.Cache
{
    public static class EmployeeViewCache
    {
        private static volatile bool _isLoaded = false;
        private static IServiceScopeFactory _scopeFactory = null!;
        private static readonly SemaphoreSlim _semaphore = new(1, 1);
        private static ConcurrentDictionary<string, EmployeeView> _cache = new ConcurrentDictionary<string, EmployeeView>(StringComparer.OrdinalIgnoreCase);

        private static void EnsureReady()
        {
            if (_scopeFactory == null)
                throw new InvalidOperationException("EmployeeViewCache chưa được khởi tạo qua pipeline khởi động.");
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
                List<EmployeeView> list;
                using (var scope = _scopeFactory.CreateScope())
                {
                    // Lấy các service scoped từ scope này
                    var service = scope.ServiceProvider.GetRequiredService<IHr_Employee_Info_ViewService>();
                    list = await service.GetEmployeeReload();
                }
                // Nếu service trả về null (lỗi kết nối/lỗi bất ngờ) -> return để bảo vệ cache cũ không bị mất
                if (list == null) return;

                

                // Tạo dictionary mới hoàn toàn (nếu list.Count == 0 thì newCache sẽ rỗng, giúp clear sạch cache cũ khi DB hết data)
                var newCache = new ConcurrentDictionary<string, EmployeeView>(StringComparer.OrdinalIgnoreCase);

                foreach (var item in list)
                {
                    if (!string.IsNullOrWhiteSpace(item.EMPLOYEE_ID))
                        newCache.TryAdd(item.EMPLOYEE_ID.Trim(), item);
                }

                Interlocked.Exchange(ref _cache, newCache);
                _isLoaded = true;

                //byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(_cache);
                //double mb = bytes.Length / (1024d * 1024d);

                //Console.WriteLine($"Bytes: {bytes.Length:N0}, Size: {mb:F2} MB");
            }
            finally { _semaphore.Release(); }
            // Tạo một scope tạm thời để dùng các Scoped Service
        }
        public static List<EmployeeView> GetAll()
        {
            return Volatile.Read(ref _cache).Values.ToList();
        }
        public static List<EmployeeView> SearchByName(string? keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return new List<EmployeeView>();

            var words = Functions.RemoveDiacritics(keyword)
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 0)
                return new List<EmployeeView>();

            return Volatile.Read(ref _cache).Values
                .Where(e =>
                {
                    var name = Functions.RemoveDiacritics(e.EMPLOYEE_NAME);
                    return words.All(w => name.Contains(w));
                })
                .OrderBy(e => e.EMPLOYEE_ID)
                .ToList();
        }
        public static EmployeeView? GetById(string employee_id)
        {
            if (string.IsNullOrWhiteSpace(employee_id))
                return null;
            // 1. Thử lấy giá trị từ Cache theo ngôn ngữ hiện tại
            if (_cache.TryGetValue(employee_id.Trim(), out var view))
            {
                return view; // Đã tìm thấy trong cache -> Trả về luôn
            }
            return null;
        }
        public static string GetName(string employee_id)
        {
            if (string.IsNullOrWhiteSpace(employee_id))
                return string.Empty;
            // 1. Thử lấy giá trị từ Cache theo ngôn ngữ hiện tại
            if (_cache.TryGetValue(employee_id.Trim(), out var view))
            {
                return view.EMPLOYEE_NAME; // Đã tìm thấy trong cache -> Trả về luôn
            }
            return string.Empty;
        }
    }

    public class EmployeeViewReloadTask : IStartupTask
    {
        public async Task ExecuteAsync(IServiceProvider sp)
        {
            var scopeFactory = sp.GetRequiredService<IServiceScopeFactory>();
            EmployeeViewCache.Initialize(scopeFactory);
            await EmployeeViewCache.ReloadAsync();
        }
    }
}
