using FTSvn.Bussiness.Service.JobTran;
using Main;
using Main.Utilities;
using Microsoft.Extensions.DependencyInjection;
using Share.JobTran;
using Share.Permission;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace FTSvn.Bussiness.Cache
{
    public static class JobTranCache
    {
        private static volatile bool _isLoaded = false;
        private static IServiceScopeFactory _scopeFactory = null!;
        private static readonly SemaphoreSlim _semaphore = new(1, 1);
        private static ConcurrentDictionary<string, JobTran_Setting> _cache = new ConcurrentDictionary<string, JobTran_Setting>(StringComparer.OrdinalIgnoreCase);

        private static void EnsureReady()
        {
            if (_scopeFactory == null)
                throw new InvalidOperationException("JTBranchCache chưa được khởi tạo qua pipeline khởi động.");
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
                List<JobTranReload> list;
                using (var scope = _scopeFactory.CreateScope())
                {
                    var service = scope.ServiceProvider.GetRequiredService<IJob_TranService>();
                    list = await service.GetAllActiveAsync();
                }
                // Nếu service trả về null (lỗi kết nối/lỗi bất ngờ) -> return để bảo vệ cache cũ không bị mất
                if (list == null) return;

                // Tạo dictionary mới hoàn toàn (nếu list.Count == 0 thì newCache sẽ rỗng, giúp clear sạch cache cũ khi DB hết data)
                var newCache = new ConcurrentDictionary<string, JobTran_Setting>(StringComparer.OrdinalIgnoreCase);

                var groups = list
                       .Where(b => !string.IsNullOrWhiteSpace(b.JOB_TRAN_ID))
                       .GroupBy(b => b.JOB_TRAN_ID.Trim());
                foreach (var g in groups)
                {
                    string key = g.Key;
                    var firstItem = g.First();

                    var setting = new JobTran_Setting
                    {
                        IsCancelFromApproved = firstItem.IS_CANCEL_FROM_APPROVED,
                        IsApprovedFromCancel = firstItem.IS_APPROVED_FROM_CANCEL,
                        IsOnlyOneApprover = firstItem.IS_ONLY_ONE_APPROVER,
                        IsUserJTBranch = firstItem.IS_USE_JT_BRANCH
                    };
                    newCache[key] = setting;
                }
                // Hoán đổi an toàn bằng Interlocked.
                Interlocked.Exchange(ref _cache, newCache);

                _isLoaded = true;
            }
            finally { _semaphore.Release(); }
            // Tạo một scope tạm thời để dùng các Scoped Service
        }

        /// <summary>
        /// Hàm Validate Rule khi duyệt đơn
        /// </summary>
        /// <typeparam name="TView"></typeparam>
        /// <param name="row">Dòng đơn dữ liệu</param>
        /// <param name="employee_id_userInfo">Truyền tài khoảng người đăng nhập</param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        /// <exception cref="Exception"></exception>
        public static async Task IsOnlyOneApproverRules<TView>(TView row, string employee_id_userInfo) 
            where TView : class, new()
        {
            var jobTranIdGetter = AccessorCache.GetGetter<TView>("JOB_TRAN_ID");
            var statusIdGetter = AccessorCache.GetGetter<TView>("JOB_TRAN_STATUS_ID");
            var stepEmpIdGetter = AccessorCache.GetGetter<TView>("STEP_EMPLOYEE_ID");
            var nextEmpIdGetter = AccessorCache.GetGetter<TView>("NEXT_EMPLOYEE_ID");

            if (jobTranIdGetter == null)
                throw new InvalidOperationException($"Type {typeof(TView).Name} does not contain property 'JOB_TRAN_ID'.");
            if (statusIdGetter == null)
                throw new InvalidOperationException($"Type {typeof(TView).Name} does not contain property 'JOB_TRAN_STATUS_ID'.");
            if (stepEmpIdGetter == null)
                throw new InvalidOperationException($"Type {typeof(TView).Name} does not contain property 'STEP_EMPLOYEE_ID'.");
            
            /* nextEmpIdGetter = null vẫn cho chạy bình thường, ko chặn */

            string jobTranId = jobTranIdGetter(row)?.ToString()?.Trim() ?? string.Empty;
            string statusId = statusIdGetter(row)?.ToString()?.Trim() ?? string.Empty;
            string stepEmployeeId = stepEmpIdGetter(row)?.ToString()?.Trim() ?? string.Empty;
            string nextEmployeeId = nextEmpIdGetter?.Invoke(row)?.ToString()?.Trim() ?? string.Empty;
            bool IsOnlyOneApprover = await JobTranCache.IsOnlyOneApprover(jobTranId);

            /* Nếu đơn đang ở trạng thái APPROVED:
             * - Chỉ người đã duyệt (STEP_EMPLOYEE_ID) mới được thực hiện thao tác tiếp (ví dụ: Hủy từ APPROVED).
             * - Không áp dụng rule này cho trạng thái CANCEL vì sau khi Hủy, STEP_EMPLOYEE_ID
             *   là người đã hủy, không phải người có quyền duyệt lại tiếp theo.
             */
            if (statusId == "APPROVED" && stepEmployeeId != employee_id_userInfo)
            {
                throw new Exception("MSG_TRANSACTION_NOT_HAVE_PERMISSION");
            }

            /* Nếu cấu hình chỉ có 1 người duyệt (IsOnlyOneApprover):
             * - Kiểm tra qua NEXT_EMPLOYEE_ID để xác định đúng người có quyền thực hiện bước tiếp theo.
             * - Rule này áp dụng cho mọi trạng thái, bao gồm cả khi duyệt lại từ CANCEL.
             * - Bỏ qua nếu NEXT_EMPLOYEE_ID rỗng (ví dụ: sau khi đã duyệt xong, NEXT_EMPLOYEE_ID = "").
             */
            if (IsOnlyOneApprover && nextEmpIdGetter != null && 
                !string.IsNullOrWhiteSpace(nextEmployeeId) && 
                nextEmployeeId != employee_id_userInfo)
            {
                throw new Exception("MSG_TRANSACTION_NOT_HAVE_PERMISSION");
            }
        }
        public static async Task<JobTran_Setting> Get(string Job_Tran_Id)
        {
            if (string.IsNullOrWhiteSpace(Job_Tran_Id))
                return new JobTran_Setting();
            await LoadCache();
            // 1. Thử lấy giá trị từ Cache theo ngôn ngữ hiện tại
            if (_cache.TryGetValue(Job_Tran_Id, out var setting))
            {
                return setting; // Đã tìm thấy trong cache -> Trả về luôn
            }
            return new JobTran_Setting();
        }
        public static JobTran_Setting GetSetting(string Job_Tran_Id)
        {
            if (string.IsNullOrWhiteSpace(Job_Tran_Id))
                return new JobTran_Setting();

            // 1. Thử lấy giá trị từ Cache theo ngôn ngữ hiện tại
            if (_cache.TryGetValue(Job_Tran_Id, out var setting))
            {
                return setting; // Đã tìm thấy trong cache -> Trả về luôn
            }
            return new JobTran_Setting();
        }
        public static async Task<bool> IsOnlyOneApprover(string Job_Tran_Id)
            => !string.IsNullOrWhiteSpace(Job_Tran_Id) && (await Get(Job_Tran_Id)).IsOnlyOneApprover;
        public static async Task<bool> IsCancelFromApproved(string Job_Tran_Id)
            => !string.IsNullOrWhiteSpace(Job_Tran_Id) && (await Get(Job_Tran_Id)).IsCancelFromApproved;
        public static async Task<bool> IsApprovedFromCancel(string Job_Tran_Id)
             => !string.IsNullOrWhiteSpace(Job_Tran_Id) && (await Get(Job_Tran_Id)).IsApprovedFromCancel;
        public static async Task<bool> IsUserJTBranch(string Job_Tran_Id)
            => !string.IsNullOrWhiteSpace(Job_Tran_Id) && (await Get(Job_Tran_Id)).IsUserJTBranch;

    }

    public class JobTranCacheReloadTask : IStartupTask
    {
        public async Task ExecuteAsync(IServiceProvider sp)
        {
            var scopeFactory = sp.GetRequiredService<IServiceScopeFactory>();
            JobTranCache.Initialize(scopeFactory);
            await JobTranCache.ReloadAsync();
        }
    }
}
