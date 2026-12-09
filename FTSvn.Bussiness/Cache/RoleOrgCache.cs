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
    public static class RoleOrgCache
    {
        private static volatile bool _isLoaded = false;
        private static IServiceScopeFactory _scopeFactory = null!;
        private static readonly SemaphoreSlim _semaphore = new(1, 1);
        private static ConcurrentDictionary<string, Dictionary<string, List<EmployeeOrgInfo>>> _roleOrgCache =
            new ConcurrentDictionary<string, Dictionary<string, List<EmployeeOrgInfo>>>(StringComparer.OrdinalIgnoreCase);

        private static void EnsureReady()
        {
            if (_scopeFactory == null)
                throw new InvalidOperationException("RoleOrgCache chưa được khởi tạo qua pipeline khởi động.");
        }
        /// <summary>
        /// Được gọi tự động khi task khởi chạy, không sợ lặp
        /// </summary>
        /// <param name="scopeFactory"></param>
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
                List<RoleAssigment> roleAssigments;
                using (var scope = _scopeFactory.CreateScope())
                {
                    // Lấy các service scoped từ scope này
                    var cacheService = scope.ServiceProvider.GetRequiredService<IJob_Tran_Role_AssigmentService>();
                    // Gọi logic của bạn
                    roleAssigments = await cacheService.GetAllActiveAsync();
                }
                // Nếu service trả về null (lỗi kết nối/lỗi bất ngờ) -> return để bảo vệ cache cũ không bị mất
                if (roleAssigments == null) return;

                // Tạo dictionary mới hoàn toàn (nếu list.Count == 0 thì newCache sẽ rỗng, giúp clear sạch cache cũ khi DB hết data)
                var tempCache = new Dictionary<string, Dictionary<string, HashSet<string>>>(StringComparer.OrdinalIgnoreCase);
                var empNameCache = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                var indexTracker = new Dictionary<string, Dictionary<string, decimal>>(StringComparer.OrdinalIgnoreCase);

                foreach (var item in roleAssigments)
                {
                    string roleId = item.ROLE_ID?.Trim() ?? string.Empty;
                    string empId = item.EMPLOYEE_ID?.Trim() ?? string.Empty;
                    string empName = item.EMPLOYEE_NAME?.Trim() ?? string.Empty;
                    decimal indexView = item.INDEX_VIEW;
                    string listChild = item.LIST_CHILD_PR_ORGANIZATION_ID;

                    if (string.IsNullOrEmpty(roleId) || string.IsNullOrEmpty(empId)) continue;
                    if (!string.IsNullOrEmpty(empName))
                    {
                        empNameCache[empId] = empName;
                    }

                    if (!tempCache.TryGetValue(roleId, out var orgMap))
                    {
                        orgMap = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
                        tempCache[roleId] = orgMap;
                        indexTracker[roleId] = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
                    }

                    if (string.IsNullOrEmpty(listChild)) continue;

                    string[] orgIds = listChild.Split(',');
                    for (int j = 0; j < orgIds.Length; j++)
                    {
                        string cleanOrg = orgIds[j].Trim('\'', ' ', '"');
                        if (string.IsNullOrEmpty(cleanOrg)) continue;

                        var tracker = indexTracker[roleId];

                        if (tracker.TryGetValue(cleanOrg, out decimal existingIndex))
                        {
                            if (indexView > existingIndex)
                            {
                                orgMap[cleanOrg] = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                                tracker[cleanOrg] = indexView;
                            }
                            else if (indexView < existingIndex)
                            {
                                continue;
                            }
                        }
                        else
                        {
                            tracker[cleanOrg] = indexView;
                        }

                        if (!orgMap.TryGetValue(cleanOrg, out var empSet))
                        {
                            empSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                            orgMap[cleanOrg] = empSet;
                        }
                        empSet.Add(empId);
                    }
                }

                var finalCache = new ConcurrentDictionary<string, Dictionary<string, List<EmployeeOrgInfo>>>(StringComparer.OrdinalIgnoreCase);
                foreach (var r in tempCache)
                {
                    var orgMap = new Dictionary<string, List<EmployeeOrgInfo>>(StringComparer.OrdinalIgnoreCase);
                    foreach (var o in r.Value)
                    {
                        var list = new List<EmployeeOrgInfo>(o.Value.Count);
                        foreach (var id in o.Value)
                        {
                            if (empNameCache.TryGetValue(id, out var name))
                            {
                                list.Add(new EmployeeOrgInfo { EmployeeId = id, EmployeeName = name });
                            }
                        }
                        orgMap[o.Key] = list;
                    }
                    finalCache[r.Key] = orgMap;
                }

                // Hoán đổi cache an toàn (Interlocked)
                Interlocked.Exchange(ref _roleOrgCache, finalCache);
                _isLoaded = true;
            }
            finally { _semaphore.Release(); }
            // Tạo một scope tạm thời để dùng các Scoped Service
        }
        public static async Task<List<EmployeeOrgInfo>> GetEmployeeInfos(string roleId, string orgId)
        {
            await LoadCache();

            if (string.IsNullOrWhiteSpace(roleId) || string.IsNullOrWhiteSpace(orgId))
                return new List<EmployeeOrgInfo>();

            if (_roleOrgCache.TryGetValue(roleId.Trim(), out var orgMap))
            {
                if (orgMap.TryGetValue(orgId.Trim(), out var empList))
                {
                    return empList;
                }
            }
            return new List<EmployeeOrgInfo>();
        }
    }

    public class RoleOrgCacheReloadTask : IStartupTask
    {
        public async Task ExecuteAsync(IServiceProvider sp)
        {
            var scopeFactory = sp.GetRequiredService<IServiceScopeFactory>();
            RoleOrgCache.Initialize(scopeFactory);
            await RoleOrgCache.ReloadAsync();
        }
    }
}
