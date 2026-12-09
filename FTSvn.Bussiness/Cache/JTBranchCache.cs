using FTSvn.Bussiness.Service.JobTran;
using Main;
using Main.Dtos;
using Main.Utilities;
using Main.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Share.Constants;
using Share.Hrm.Hr;
using Share.JobTran;
using Share.Permission;
using System.Collections.Concurrent;
using System.Data;
using System.Linq.Dynamic.Core;

namespace FTSvn.Bussiness.Cache
{
    public static class JTBranchCache
    {
        private static volatile bool _isLoaded = false;
        private static IServiceScopeFactory _scopeFactory = null!;
        private static readonly SemaphoreSlim _semaphore = new(1, 1);
        private static ConcurrentDictionary<string, List<BranchRule>> _cache = new ConcurrentDictionary<string, List<BranchRule>>(StringComparer.OrdinalIgnoreCase);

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

        public static async Task<List<BranchRule>> Get(string jobTranId)
        {
            if (string.IsNullOrWhiteSpace(jobTranId))
                return new List<BranchRule>();

            await LoadCache();
            // 1. Thử lấy giá trị từ Cache theo ngôn ngữ hiện tại
            if (_cache.TryGetValue(jobTranId.Trim(), out var setting))
            {
                return setting; // Đã tìm thấy trong cache -> Trả về luôn
            }
            return new List<BranchRule>();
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
                List<JT_BranchModel> branches;
                using (var scope = _scopeFactory.CreateScope())
                {
                    // Lấy các service scoped từ scope này
                    var jtBranchService = scope.ServiceProvider.GetRequiredService<IJT_BranchService>();
                    branches = await jtBranchService.GetAllActiveAsync();
                }
                // Nếu service trả về null (lỗi kết nối/lỗi bất ngờ) -> return để bảo vệ cache cũ không bị mất
                if (branches == null) return;

                // Tạo dictionary mới hoàn toàn (nếu list.Count == 0 thì newCache sẽ rỗng, giúp clear sạch cache cũ khi DB hết data)
                var newCache = new ConcurrentDictionary<string, List<BranchRule>>(StringComparer.OrdinalIgnoreCase);

                var groupedRules = branches
                            .Where(b => !string.IsNullOrWhiteSpace(b.JOB_TRAN_ID))
                            .GroupBy(b => b.JOB_TRAN_ID.Trim());
                foreach (var group in groupedRules)
                {
                    string jobTranId = group.Key;

                    var newRulesList = group.Select(b => new BranchRule
                    {
                        BranchId = b.BRANCH_ID,
                        JobTranId = jobTranId,
                        BranchOrder = b.BRANCH_ORDER,
                        Condition = b.CONDITION,
                        ConditionLinq = b.LINQ_CONDITION
                    }).ToList();

                    if (newRulesList.Count > 0)
                    {
                        newCache[jobTranId] = newRulesList;
                    }
                }
                // Thay thế an toàn bằng Interlocked
                Interlocked.Exchange(ref _cache, newCache);
                _isLoaded = true;
            }
            finally { _semaphore.Release(); }
            // Tạo một scope tạm thời để dùng các Scoped Service

        }
        public static async Task<Dictionary<string, string>> Expression<TView>(TView model, string idField) where TView : class
        {
            if (model == null) return new Dictionary<string, string>();
            return await Expression<TView>(new List<TView> { model }, idField);
        }
        public static async Task<Dictionary<string, string>> Expression<TView>(List<TView> models, string idField) where TView : class
        {
            var keyBranchMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            if (models == null || models.Count == 0 || string.IsNullOrWhiteSpace(idField))
                return keyBranchMap;

            // Dùng AccessorCache có sẵn của bạn để lấy Getter siêu tốc
            var jobTranIdGetter = AccessorCache.GetGetter<TView>("JOB_TRAN_ID");
            var idGetter = AccessorCache.GetGetter<TView>(idField);

            if (jobTranIdGetter == null || idGetter == null)
                return keyBranchMap;

            // Gom nhóm qua delegate biên dịch (lần đầu cache lại, các lần sau chạy tốc độ native)
            var rowsByJobTran = models
                .Where(m => !string.IsNullOrWhiteSpace(jobTranIdGetter(m)?.ToString()))
                .GroupBy(m => jobTranIdGetter(m)?.ToString()?.Trim() ?? string.Empty);

            foreach (var group in rowsByJobTran)
            {
                string jobTranId = group.Key ?? string.Empty;
                if (string.IsNullOrWhiteSpace(jobTranId))
                    continue;

                var rulesFromCache = (await Get(jobTranId))?.AsReadOnly();
                if (rulesFromCache == null || rulesFromCache.Count == 0)
                    continue;

                var conditionalRules = rulesFromCache
                    .Where(r => r.BranchOrder > 1 && !string.IsNullOrWhiteSpace(r.ConditionLinq))
                    .ToList();

                var defaultRule = rulesFromCache
                    .FirstOrDefault(r => r.BranchOrder <= 1 || string.IsNullOrEmpty(r.ConditionLinq));

                string defaultBranchId = defaultRule != null ? defaultRule.BranchId : "DEFAULT";
                var processedKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                foreach (var rule in conditionalRules)
                {
                    if (string.IsNullOrWhiteSpace(rule.ConditionLinq)) continue;

                    var unprocessedGroup = group.Where(m =>
                    {
                        string keyValue = idGetter(m)?.ToString() ?? string.Empty;
                        return !string.IsNullOrEmpty(keyValue) && !processedKeys.Contains(keyValue);
                    });

                    var matchedByCondition = unprocessedGroup.AsQueryable().Where(rule.ConditionLinq).ToList();

                    foreach (var model in matchedByCondition)
                    {
                        string keyValue = idGetter(model)?.ToString() ?? string.Empty;
                        if (!string.IsNullOrEmpty(keyValue) && !processedKeys.Contains(keyValue))
                        {
                            keyBranchMap[keyValue] = rule.BranchId;
                            processedKeys.Add(keyValue);
                        }
                    }
                }

                foreach (var model in group)
                {
                    string keyValue = idGetter(model)?.ToString() ?? string.Empty;
                    if (!string.IsNullOrEmpty(keyValue) && !processedKeys.Contains(keyValue))
                    {
                        keyBranchMap[keyValue] = defaultBranchId;
                        processedKeys.Add(keyValue);
                    }
                }
            }

            return keyBranchMap;
        }
        private static int GetStatusPriority(string status)
        {
            switch (status)
            {
                case "APPROVED":
                    return 3;
                case "CHECKED":
                    return 2;
                case "VIEW":
                    return 1;
                default:
                    return 0;
            }
        }
        private static List<FrKey_Step> MergeStepsList(List<FrKey_Step> list)
        {
            if (list == null || list.Count == 0) return list ?? new();

            // 1. Đếm số lượng MÃ NGƯỜI DUYỆT KHÁC NHAU (Distinct) trên mỗi STEP_ID (Không tính giá trị trống)
            var stepUserCounts = list
                .GroupBy(r => r.STEP_ID)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(r => r.STEP_EMPLOYEE_ID)
                          .Where(emp => !string.IsNullOrWhiteSpace(emp))
                          .Distinct()
                          .Count()
                );

            // 2. Sắp xếp dữ liệu theo STEP_ID ASC, STEP_EMPLOYEE_ID ASC
            var sortedList = list
                .OrderBy(x => x.STEP_ID)
                .ThenBy(x => x.STEP_EMPLOYEE_ID)
                .ToList();

            List<FrKey_Step> finalRows = new List<FrKey_Step>();

            for (int i = 0; i < sortedList.Count; i++)
            {
                var currentRow = sortedList[i];
                int currentStep = currentRow.STEP_ID;
                string currentEmp = currentRow.STEP_EMPLOYEE_ID.Trim();

                // Trường hợp A: Mã người duyệt hiện tại bị TRỐNG -> GIỮ LUÔN
                if (string.IsNullOrWhiteSpace(currentEmp))
                {
                    finalRows.Add(currentRow);
                    continue;
                }

                // Trường hợp B: Cấp hiện tại là CẤP ĐA (Từ 2 người khác nhau trở lên) -> GIỮ
                if (stepUserCounts.ContainsKey(currentStep) && stepUserCounts[currentStep] > 1)
                {
                    finalRows.Add(currentRow);
                    continue;
                }

                // Trường hợp C: Dòng cuối cùng của finalRows cũng là cấp đơn cùng mã người duyệt -> GỘP VÀO LUÔN
                if (finalRows.Count > 0)
                {
                    var lastKept = finalRows[finalRows.Count - 1];
                    int lastStep = lastKept.STEP_ID;
                    string lastEmp = lastKept.STEP_EMPLOYEE_ID.Trim();

                    if (!string.IsNullOrWhiteSpace(lastEmp) &&
                        stepUserCounts.ContainsKey(lastStep) &&
                        stepUserCounts[lastStep] == 1 &&
                        lastEmp == currentEmp)
                    {
                        if (GetStatusPriority(currentRow.JOB_TRAN_STATUS_ID) >
                            GetStatusPriority(lastKept.JOB_TRAN_STATUS_ID))
                        {
                            finalRows[finalRows.Count - 1] = currentRow;
                        }
                        continue;
                    }
                }

                // Trường hợp D: Dòng cuối cùng của danh sách -> GIỮ
                if (i == sortedList.Count - 1)
                {
                    finalRows.Add(currentRow);
                }
                else
                {
                    var nextRow = sortedList[i + 1];
                    int nextStep = nextRow.STEP_ID;
                    string nextEmp = nextRow.STEP_EMPLOYEE_ID.Trim();

                    // Điều kiện rút bớt: Cùng mã nhân viên, cấp kế tiếp là cấp đơn
                    if (stepUserCounts.ContainsKey(nextStep) &&
                        stepUserCounts[nextStep] == 1 &&
                        currentEmp == nextEmp)
                    {
                        string currentStatus = currentRow.JOB_TRAN_STATUS_ID;
                        string nextStatus = nextRow.JOB_TRAN_STATUS_ID;

                        int currentPriority = GetStatusPriority(currentStatus);
                        int nextPriority = GetStatusPriority(nextStatus);

                        // Nếu dòng sau có priority cao hơn => bỏ dòng hiện tại
                        if (nextPriority > currentPriority)
                        {
                            continue;
                        }
                        else
                        {
                            // Giữ dòng hiện tại, bỏ dòng sau
                            finalRows.Add(currentRow);
                            i++; // skip next row
                            continue;
                        }
                    }
                    else
                    {
                        finalRows.Add(currentRow);
                    }
                }
            }

            // 3. Đánh lại STEP_ID tuần tự từ 1 trở đi
            if (finalRows.Count > 0)
            {
                int newStepCounter = -1;
                string lastOldStepId = "INITIAL_VALUE";

                foreach (var row in finalRows)
                {
                    string currentOldStepId = row.STEP_ID.ToString();

                    if (currentOldStepId != lastOldStepId)
                    {
                        newStepCounter++;
                        lastOldStepId = currentOldStepId;
                    }
                    row.STEP_ID = newStepCounter;
                }
                return finalRows;
            }

            return list;
        }
        public static string GetDataHash(List<FrKey_Step> FrkeyLists)
        {
            List<JObject> shortJsonList = shortListJObject(FrkeyLists);
            string shortJson = JsonConvert.SerializeObject(shortJsonList);
            return Functions.Hash512UTF8(shortJson);
        }
        public static List<JObject> shortListJObject(List<FrKey_Step> FrkeyLists)
        {
            return FrkeyLists.Select(item => new JObject
            {
                { ((int)FrKey_Step_Column.STEP_ID).ToString(), item.STEP_ID },
                { ((int)FrKey_Step_Column.STEP_EMPLOYEE_ID).ToString(), item.STEP_EMPLOYEE_ID },
                { ((int)FrKey_Step_Column.JOB_TRAN_STATUS_ID).ToString(), item.JOB_TRAN_STATUS_ID },
                { ((int)FrKey_Step_Column.IS_OVER_STEP).ToString(), item.IS_OVER_STEP },
                { ((int)FrKey_Step_Column.IS_DEFAUT).ToString(), item.IS_DEFAUT },
                { ((int)FrKey_Step_Column.IS_AUTHORIZED).ToString(), item.IS_AUTHORIZED },
                { ((int)FrKey_Step_Column.STATUS_AUTHORIZED).ToString(), item.STATUS_AUTHORIZED },
                { ((int)FrKey_Step_Column.ACTIVE).ToString(), item.ACTIVE },
                { ((int)FrKey_Step_Column.IS_REQUIRE).ToString(), item.IS_REQUIRE },
                { ((int)FrKey_Step_Column.IS_SEND_EMAIL).ToString(), item.IS_SEND_EMAIL },
                { ((int)FrKey_Step_Column.IS_SEND_FCM).ToString(), item.IS_SEND_FCM },
                { ((int)FrKey_Step_Column.IS_ZALO).ToString(), item.IS_ZALO },
                { ((int)FrKey_Step_Column.IS_WECOM).ToString(), item.IS_WECOM },
                { ((int)FrKey_Step_Column.LIST_EMAIL_CC).ToString(), item.LIST_EMAIL_CC },
                { ((int)FrKey_Step_Column.IS_ATTACH_FILE).ToString(), item.IS_ATTACH_FILE }
            }).ToList();
        }
        private static FrKey_Step? FirstOrDefaultChecker(List<FrKey_Step> frKey_Steps)
        {
            return frKey_Steps.Where(x => (x.JOB_TRAN_STATUS_ID == Job_Tran_Status_Const.CHECKED || x.JOB_TRAN_STATUS_ID == Job_Tran_Status_Const.SUBMIT) && x.STEP_ID == 1)
                .OrderByDescending(x => x.IS_DEFAUT) // true (1) sẽ nằm ở đầu, false (0) ở sau
                .FirstOrDefault();
        }
        private static FrKey_Step? FirstOrDefaultApprover(List<FrKey_Step> frKey_Steps)
        {
            return frKey_Steps.Where(x => x.JOB_TRAN_STATUS_ID == Job_Tran_Status_Const.APPROVED || x.JOB_TRAN_STATUS_ID == Job_Tran_Status_Const.ACCEPT)
                .OrderByDescending(x => x.IS_DEFAUT) // true lên đầu tiên
                .FirstOrDefault();
        }
        private static (FrKey_Step? checker, FrKey_Step? approver, FrKey_Step? nexter) FirstOrDefaultNext(List<FrKey_Step> frKey_Steps)
        {
            FrKey_Step? checker = FirstOrDefaultChecker(frKey_Steps);
            FrKey_Step? approver = FirstOrDefaultApprover(frKey_Steps);
            FrKey_Step? nexter = checker;
            // 2. Nếu điều kiện 1 không có (null), chạy sang điều kiện tìm STEP_ID nhỏ nhất
            if (checker == null)
            {
                int minStepId = frKey_Steps.Min(x => x.STEP_ID);
                FrKey_Step? minNext = frKey_Steps.Where(x => x.STEP_ID == minStepId)
                    .OrderByDescending(x => x.IS_DEFAUT)
                    .FirstOrDefault();

                if (approver != null && minNext != null && minNext.STEP_ID == approver.STEP_ID && minNext.JOB_TRAN_STATUS_ID == approver.JOB_TRAN_STATUS_ID && minNext.STEP_EMPLOYEE_ID == approver.STEP_EMPLOYEE_ID)
                {
                    nexter = approver;
                }
                else
                {
                    nexter = (minNext != null) ? minNext : nexter;
                }
                
            }
            return (checker, approver, nexter);
        }
        private static async Task CreateStart(List<FrKey_Step> resultList, BranchStep start)
        {
            FrKey_Step item = new FrKey_Step
            {
                STEP_ID = 0,
                STEP_EMPLOYEE_ID = start.RoleId,
                JOB_TRAN_STATUS_ID = start.Status,
                IS_OVER_STEP = start.IsOverStep ? 1 : 0,
                IS_DEFAUT = start.IsDefault ? 1 : 0,
                IS_AUTHORIZED = 0,
                STATUS_AUTHORIZED = string.Empty,
                ACTIVE = start.IsActive ? 1 : 0,
                IS_REQUIRE = start.IsRequire ? 1 : 0,
                IS_SEND_EMAIL = start.IsSendEmail ? 1 : 0,
                IS_SEND_FCM = start.IsSendFCM ? 1 : 0,
                IS_ZALO = start.IsZalo ? 1 : 0,
                IS_WECOM = start.IsWecom ? 1 : 0,
                LIST_EMAIL_CC = start.EmailCc,
                IS_ATTACH_FILE = start.IsAttachFile ? 1 : 0,
                /* Cột không được lưu trong json */
                STEP_EMPLOYEE_NAME = string.Empty
            };
            resultList.Add(item);
        }
        private static async Task CreateRuns(List<FrKey_Step> resultList, List<BranchStep> Runs, string pr_orgId)
        {
            for (int i = 0; i < Runs.Count; i++)
            {
                BranchStep runer = Runs[i];
                List<EmployeeOrgInfo> employeeOrgs = await RoleOrgCache.GetEmployeeInfos(runer.RoleId, pr_orgId);
                foreach (EmployeeOrgInfo empOrgInfo in employeeOrgs)
                {
                    var item = new FrKey_Step
                    {
                        STEP_ID = i + 1,
                        STEP_EMPLOYEE_ID = empOrgInfo.EmployeeId,
                        JOB_TRAN_STATUS_ID = runer.Status,
                        IS_OVER_STEP = runer.IsOverStep ? 1 : 0,
                        IS_DEFAUT = runer.IsDefault ? 1 : 0,
                        IS_AUTHORIZED = 0,
                        STATUS_AUTHORIZED = string.Empty,
                        ACTIVE = runer.IsActive ? 1 : 0,
                        IS_REQUIRE = runer.IsRequire ? 1 : 0,
                        IS_SEND_EMAIL = runer.IsSendEmail ? 1 : 0,
                        IS_SEND_FCM = runer.IsSendFCM ? 1 : 0,
                        IS_ZALO = runer.IsZalo ? 1 : 0,
                        IS_WECOM = runer.IsWecom ? 1 : 0,
                        LIST_EMAIL_CC = runer.EmailCc,
                        IS_ATTACH_FILE = runer.IsAttachFile ? 1 : 0,
                        /* Cột không được lưu trong json */
                        STEP_EMPLOYEE_NAME = empOrgInfo.EmployeeName
                    };
                    resultList.Add(item);
                }
            }
        }
        public static async Task GetStepAsync<TView>(this IServiceBase ob, IJT_FrKey_StepService jt_FrStep, TView model, Action<TView, ManagerStep>? setInfo = null) where TView : class
            => await ob.GetStepsAsync<TView>(jt_FrStep, new List<TView> { model }, setInfo);
        public static async Task GetStepsAsync<TView>(this IServiceBase ob, IJT_FrKey_StepService jt_FrStep, List<TView> models, Action<TView, ManagerStep>? setInfo = null) 
            where TView : class
        {
            if (models == null || models.Count == 0) return;
            string idField = ob.IdField;
            // 1. Lấy cache expression chi nhánh cho toàn bộ DataTable
            Dictionary<string, string> branchDict = await Expression<TView>(models, idField);

            // Dictionary gom nhóm gọn gàng, không cần khai báo capacity rườm rà
            var hashInfoMap = new Dictionary<string, HashStepMap>(StringComparer.OrdinalIgnoreCase);

            var idGetter = AccessorCache.GetGetter<TView>(idField);
            var prIdGetter = AccessorCache.GetGetter<TView>("PR_ORGANIZATION_ID");
            var jtIdGetter = AccessorCache.GetGetter<TView>("JOB_TRAN_ID");
            // Mảng lưu datahash tương ứng với từng dòng của dt để vòng sau gán cho nhanh
            string[] rowHashes = new string[models.Count];
            // 2. Duyệt qua DataTable để tính toán, serialize và gom unique datahash
            for (int idx = 0; idx < models.Count; idx++)
            {
                TView m = models[idx];
                string keyValue = idGetter(m)?.ToString() ?? string.Empty;
                if (string.IsNullOrWhiteSpace(keyValue)) continue;

                string pr_orgId = prIdGetter(m)?.ToString()?.Trim() ?? string.Empty;
                if (string.IsNullOrWhiteSpace(pr_orgId)) continue;

                string jobTranId = jtIdGetter(m)?.ToString()?.Trim() ?? string.Empty;
                if (string.IsNullOrWhiteSpace(jobTranId)) continue;

                if (!branchDict.TryGetValue(keyValue, out string? branchId) || branchId is null) continue;

                var steps = await BranchStepCache.GetSteps(branchId);
                if (steps.Starts == null || steps.Runs == null) continue;

                List<FrKey_Step> resultList = new List<FrKey_Step>();
                if (steps.Starts.Count > 0)
                {
                    await CreateStart(resultList, steps.Starts[0]);
                    await CreateRuns(resultList, steps.Runs, pr_orgId);
                }

                resultList = MergeStepsList(resultList);
                string datahash = GetDataHash(resultList);

                if (string.IsNullOrEmpty(datahash)) continue;

                rowHashes[idx] = datahash;
                List<FrKey_Step> listRuns = resultList
                .Where(r => r.STEP_EMPLOYEE_ID != null)
                .Where(r => r.STEP_ID != 0).ToList();
                if (!hashInfoMap.ContainsKey(datahash))
                {
                    string listView = string.Join(",", listRuns.Where(r => r.STEP_EMPLOYEE_ID != null).Select(r => r.STEP_EMPLOYEE_ID).Distinct());
                    string originalJson = JsonConvert.SerializeObject(resultList.HideName());
                    
                    /* Nếu không có người duyệt thì bỏ qua đơn này, trả về như cũ */
                    if(listRuns.Count == 0)
                    {
                        continue;
                    }

                    hashInfoMap[datahash] = new HashStepMap()
                    {
                        ListView = listView,
                        ListStepJson = resultList.ToSerialize(false),
                        UpdateStepJson = resultList.ToSerialize(true),
                        ListRuns = listRuns
                    };
                }
            }

            if (hashInfoMap.Count == 0) return;

            // 3. Load 1 cục toàn bộ các unique datahash từ DB lên hoặc tạo mới DB 
            Dictionary<string, string> hashToFrKeyMap = await jt_FrStep.GetOrCreate(hashInfoMap);

            // 4. Vòng lặp cuối cùng: Dùng mảng rowHashes map thẳng vào dt cực nhanh
            for (int idx = 0; idx < models.Count; idx++)
            {
                string datahash = rowHashes[idx];
                if (string.IsNullOrEmpty(datahash)) continue;

                if (!hashToFrKeyMap.TryGetValue(datahash, out string? frKeyStepVal) || frKeyStepVal == null) continue;
                var info = hashInfoMap[datahash];

                var itemker = FirstOrDefaultNext(info.ListRuns);
                var m = models[idx];
                ManagerStep managerStep = new ManagerStep
                {
                    FrKeyStep = new Guid(frKeyStepVal),
                    employeeIdCheck = itemker.checker?.STEP_EMPLOYEE_ID ?? string.Empty,
                    employeeNameCheck = itemker.checker?.STEP_EMPLOYEE_NAME ?? string.Empty,
                    employeeIdApproved = itemker.approver?.STEP_EMPLOYEE_ID ?? string.Empty,
                    employeeNameApproved = itemker.approver?.STEP_EMPLOYEE_NAME ?? string.Empty,
                    nextEmployeeId = itemker.nexter?.STEP_EMPLOYEE_ID ?? string.Empty,
                    nextEmployeeName = itemker.nexter?.STEP_EMPLOYEE_NAME ?? string.Empty,
                    listView = info.ListView,
                    listStep = info.ListStepJson,
                };
                if (setInfo != null)
                {
                    setInfo(m, managerStep);
                }
            }
        }
        
    }

    public class JTBranchCacheReloadTask : IStartupTask
    {
        public async Task ExecuteAsync(IServiceProvider sp)
        {
            var scopeFactory = sp.GetRequiredService<IServiceScopeFactory>();
            JTBranchCache.Initialize(scopeFactory);
            await JTBranchCache.ReloadAsync();
        }
    }
}
