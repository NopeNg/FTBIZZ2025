using FTSvn.Bussiness.Service.JobTran;
using Main;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Share.Constants;
using Share.Hrm.Hr;
using Share.JobTran;
using Share.Permission;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace FTSvn.Bussiness.Cache
{
    public static class BranchStepCache
    {
        private static volatile bool _isLoaded = false;
        private static IServiceScopeFactory _scopeFactory = null!;
        private static readonly SemaphoreSlim _semaphore = new(1, 1);
        private static ConcurrentDictionary<string, List<BranchStep>> _draftCache = new ConcurrentDictionary<string, List<BranchStep>>(StringComparer.OrdinalIgnoreCase);
        private static ConcurrentDictionary<string, List<BranchStep>> _stepCache = new ConcurrentDictionary<string, List<BranchStep>>(StringComparer.OrdinalIgnoreCase);

        private static void EnsureReady()
        {
            if (_scopeFactory == null)
                throw new InvalidOperationException("BranchStepCache chưa được khởi tạo qua pipeline khởi động.");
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
                List<BranchStepReload> branchSteps;
                using (var scope = _scopeFactory.CreateScope())
                {
                    var cacheService = scope.ServiceProvider.GetRequiredService<IJT_Branch_StepService>();
                    branchSteps = await cacheService.GetAllActiveAsync();
                }
                // Nếu service trả về null (lỗi kết nối/lỗi bất ngờ) -> return để bảo vệ cache cũ không bị mất
                if (branchSteps == null) return;

                /* nếu branchSteps.Count == 0 Thì vẫn cho phép chạy và Cache về rỗng */
                var newDraftCache = new ConcurrentDictionary<string, List<BranchStep>>(StringComparer.OrdinalIgnoreCase);
                var newStepCache = new ConcurrentDictionary<string, List<BranchStep>>(StringComparer.OrdinalIgnoreCase);
                
                var groupedByBranch = branchSteps
                        .Where(x => !string.IsNullOrWhiteSpace(x.BRANCH_ID))
                        .GroupBy(x => x.BRANCH_ID.Trim());

                foreach (var group in groupedByBranch)
                {
                    string branchId = group.Key;
                    // 1. Phân loại nhóm DRAFT
                    var draftList = group
                        .Where(x => string.Equals(x.STEP_STATUS?.Trim(), Job_Tran_Status_Const.DRAFT, StringComparison.OrdinalIgnoreCase))
                        .Select(x => new BranchStep
                        {
                            RoleId = x.ROLE_ID?.Trim() ?? string.Empty,
                            StepId = x.STEP_TYPE?.Trim() ?? string.Empty,
                            Status = x.STEP_STATUS?.Trim() ?? string.Empty,
                            IsOverStep = x.IS_OVER_STEP,
                            IsDefault = x.IS_DEFAUT,
                            IsActive = x.IS_ACTIVE,
                            IsRequire = x.IS_REQUIRE,
                            IsSendEmail = x.IS_SEND_EMAIL,
                            IsSendFCM = x.IS_SEND_FCM,
                            IsZalo = x.IS_ZALO,
                            IsWecom = x.IS_WECOM,
                            EmailCc = x.LIST_EMAIL_CC?.Trim() ?? string.Empty,
                            IsAttachFile = x.IS_ATTACH_FILE,
                        })
                        .ToList();

                    if (draftList.Count > 0)
                    {
                        newDraftCache[branchId] = draftList;
                    }
                    // 2. Phân loại nhóm duyệt còn lại (CHECKED, APPROVED,...)
                    var stepList = group
                        .Where(x => !string.Equals(x.STEP_STATUS?.Trim(), Job_Tran_Status_Const.DRAFT, StringComparison.OrdinalIgnoreCase))
                        .Select(x => new BranchStep
                        {
                            RoleId = x.ROLE_ID?.Trim() ?? string.Empty,
                            Status = x.STEP_STATUS?.Trim() ?? string.Empty,
                            StepId = x.STEP_TYPE?.Trim() ?? string.Empty,
                            IsOverStep = x.IS_OVER_STEP,
                            IsDefault = x.IS_DEFAUT,
                            IsActive = x.IS_ACTIVE,
                            IsRequire = x.IS_REQUIRE,
                            IsSendEmail = x.IS_SEND_EMAIL,
                            IsSendFCM = x.IS_SEND_FCM,
                            IsZalo = x.IS_ZALO,
                            IsWecom = x.IS_WECOM,
                            EmailCc = x.LIST_EMAIL_CC?.Trim() ?? string.Empty,
                            IsAttachFile = x.IS_ATTACH_FILE,
                        })
                        .ToList();

                    if (stepList.Count > 0)
                    {
                        newStepCache[branchId] = stepList;
                    }
                }

                Interlocked.Exchange(ref _draftCache, newDraftCache);
                Interlocked.Exchange(ref _stepCache, newStepCache);
                _isLoaded = true;
            }
            finally { _semaphore.Release(); }
            // Tạo một scope tạm thời để dùng các Scoped Service

        }

        public static async Task<List<BranchStep>> GetDraftSteps(string branchId)
        {
            await LoadCache();
            if (_draftCache.TryGetValue(branchId?.Trim() ?? "", out var list))
                return list;
            return new List<BranchStep>();
        }

        public static async Task<(List<BranchStep> Starts, List<BranchStep> Runs)> GetSteps(string branchId)
        {
            await LoadCache();

            string key = branchId?.Trim() ?? "";

            _draftCache.TryGetValue(key, out var starts);
            _stepCache.TryGetValue(key, out var runs);

            return (
                starts ?? new List<BranchStep>(),
                runs ?? new List<BranchStep>()
            );
        }
    }

    public class BranchStepCacheReloadTask : IStartupTask
    {
        public async Task ExecuteAsync(IServiceProvider sp)
        {
            var scopeFactory = sp.GetRequiredService<IServiceScopeFactory>();
            BranchStepCache.Initialize(scopeFactory);
            await BranchStepCache.ReloadAsync();
        }
    }
}
