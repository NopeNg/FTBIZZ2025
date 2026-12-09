using Main.Extensions;
using Main.Utilities;
using Microsoft.IdentityModel.Tokens;
using Share.Auth;
using Share.Constants;
using Share.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace Share.JobTran
{
    [Table("JOB_TRANSACTION")]
    public class Job_TransactionModel
    {
        [Key][JsonPropertyName("PR_KEY")] public Guid PR_KEY { get; set; }
        [JsonPropertyName("FR_KEY")] public Guid FR_KEY { get; set; }
        [JsonPropertyName("FR_KEY_REFERENCE")] public string FR_KEY_REFERENCE { get; set; } = string.Empty;
        [JsonPropertyName("JOB_TRAN_ID")] public string JOB_TRAN_ID { get; set; } = string.Empty;
        [JsonPropertyName("JOB_TRAN_DATE")] public DateTime JOB_TRAN_DATE { get; set; } = DateTime.Now;
        [JsonPropertyName("JOB_TRAN_STATUS_ID")] public string JOB_TRAN_STATUS_ID { get; set; } = string.Empty;
        [JsonPropertyName("CONFIRM_STATUS_ID")] public string CONFIRM_STATUS_ID { get; set; } = string.Empty;
        [JsonPropertyName("TYPE_PLAN")] public string TYPE_PLAN { get; set; } = string.Empty;
        [JsonPropertyName("IS_SEND_MANAGER")] public bool IS_SEND_MANAGER { get; set; }
        [JsonPropertyName("EMPLOYEE_ID")] public string EMPLOYEE_ID { get; set; } = string.Empty;
        [JsonPropertyName("EMPLOYEE_ID_TRANSF")] public string EMPLOYEE_ID_TRANSF { get; set; } = string.Empty;
        [JsonPropertyName("EMPLOYEE_ID_ASSIGN")] public string EMPLOYEE_ID_ASSIGN { get; set; } = string.Empty;
        [JsonPropertyName("EMPLOYEE_ID_ASSIGN_LIST")] public string EMPLOYEE_ID_ASSIGN_LIST { get; set; } = string.Empty;
        [JsonPropertyName("EMPLOYEE_ID_APPROVED")] public string EMPLOYEE_ID_APPROVED { get; set; } = string.Empty;
        [JsonPropertyName("PR_ORGANIZATION_ID")] public string PR_ORGANIZATION_ID { get; set; } = string.Empty;
        [JsonPropertyName("ORGANIZATION_ID")] public string ORGANIZATION_ID { get; set; } = string.Empty;
        [JsonPropertyName("USER_ID")] public string USER_ID { get; set; } = string.Empty;
        [JsonPropertyName("JOB_COMMENT")] public string JOB_COMMENT { get; set; } = string.Empty;
        [JsonPropertyName("JOB_ATTACH_FILE_URL")] public string JOB_ATTACH_FILE_URL { get; set; } = string.Empty;
        [JsonPropertyName("EMPLOYEE_ID_ASSIGN_LIST_EXCLUDE")] public string EMPLOYEE_ID_ASSIGN_LIST_EXCLUDE { get; set; } = string.Empty;
        [JsonPropertyName("EMPLOYEE_ID_ASSIGN_ATTENDED")] public string EMPLOYEE_ID_ASSIGN_ATTENDED { get; set; } = string.Empty;


        // --- Các trường JOIN lấy tên hiển thị ---
        [JsonPropertyName("JOB_TRAN_NAME")] public string JOB_TRAN_NAME { get; set; } = string.Empty;         // Từ JOB_TRAN
        [JsonPropertyName("JOB_TRAN_STATUS_NAME")] public string JOB_TRAN_STATUS_NAME { get; set; } = string.Empty;   // Từ JOB_TRAN_STATUS
        [JsonPropertyName("EMPLOYEE_NAME")] public string EMPLOYEE_NAME { get; set; } = string.Empty;        // Tên người tạo (INFO)
        [JsonPropertyName("EMPLOYEE_NAME_TRANSF")] public string EMPLOYEE_NAME_TRANSF { get; set; } = string.Empty;  // Tên người gửi tin (INFO_ASS)
        [JsonPropertyName("EMPLOYEE_NAME_ASSIGN")] public string EMPLOYEE_NAME_ASSIGN { get; set; } = string.Empty;  // Tên người nhận tin (INFO_ASS)
        // [JsonPropertyName("EMPLOYEE_NAME_APPROVED")] public string EMPLOYEE_NAME_APPROVED { get; set; } = string.Empty;// Tên người duyệt cuối (INFO_APP)
        // [JsonPropertyName("PR_ORGANIZATION_NAME")] public string PR_ORGANIZATION_NAME { get; set; } = string.Empty;  // Từ DM_PR_HR_ORGANIZATION
        // [JsonPropertyName("ORGANIZATION_NAME")] public string ORGANIZATION_NAME { get; set; } = string.Empty;    // Từ DM_ORGANIZATION

        /* Cột giả gán dữ liệu tính toán */
        [JsonPropertyName("State")] public RowState State { get; set; } = RowState.Unchanged;
        [JsonPropertyName("LIST_VIEW")] public string LIST_VIEW { get; set; } = string.Empty;
        [JsonPropertyName("LIST_STEP")] public string LIST_STEP { get; set; } = string.Empty;
        [JsonPropertyName("NEXT_STEP_ID")] public int NEXT_STEP_ID { get; set; }
        [JsonPropertyName("NEXT_EMPLOYEE_ID")] public string NEXT_EMPLOYEE_ID { get; set; } = string.Empty;
    }
    public class TransactionProcess
    {
        [JsonPropertyName("JOB_TRAN_DATE")] public DateTime JOB_TRAN_DATE { get; set; } = DateTime.Now;
        [JsonPropertyName("JOB_TRAN_STATUS_ID")] public string JOB_TRAN_STATUS_ID { get; set; } = string.Empty;
        [JsonPropertyName("CONFIRM_STATUS_ID")] public string CONFIRM_STATUS_ID { get; set; } = string.Empty;
        [JsonPropertyName("EMPLOYEE_ID_TRANSF")] public string EMPLOYEE_ID_TRANSF { get; set; } = string.Empty;
        [JsonPropertyName("EMPLOYEE_ID_ASSIGN")] public string EMPLOYEE_ID_ASSIGN { get; set; } = string.Empty;
        [JsonPropertyName("JOB_COMMENT")] public string JOB_COMMENT { get; set; } = string.Empty;
        [JsonPropertyName("EMPLOYEE_NAME")] public string EMPLOYEE_NAME { get; set; } = string.Empty;
        [JsonPropertyName("EMPLOYEE_ID_TRANSF_NAME")] public string EMPLOYEE_ID_TRANSF_NAME { get; set; } = string.Empty;
        [JsonPropertyName("EMPLOYEE_NAME_TRANSF_OTHER")] public string EMPLOYEE_NAME_TRANSF_OTHER { get; set; } = string.Empty;
        [JsonPropertyName("EMPLOYEE_ID_ASSIGN_NAME")] public string EMPLOYEE_ID_ASSIGN_NAME { get; set; } = string.Empty;
        [JsonPropertyName("JOB_TRAN_STATUS_NAME")] public string JOB_TRAN_STATUS_NAME { get; set; } = string.Empty;
        
    }

    public class FrKeyRefRequest
    {
        [JsonPropertyName("FR_KEY_REFERENCE")]
        public string FR_KEY_REFERENCE { get; set; } = string.Empty;
        [JsonPropertyName("JOB_TRAN_ID")]
        public string JOB_TRAN_ID { get; set; } = string.Empty;
        [JsonPropertyName("TYPE_PLAN")]
        public string TYPE_PLAN { get; set; } = string.Empty;
    }
    public static class Job_TransactionExtensions
    {
        /// <summary>
        /// 1.1 Bảng lưu vết ngầm gắn liền với instance của Dictionary với PR_KEY.
        /// </summary>
        private static readonly ConditionalWeakTable<Dictionary<(string, string), List<Job_TransactionModel>>, HashSet<Guid>> _prKeyStore = new();
        /// <summary>
        /// 1.2 Bảng lưu vết ngầm gắn liền với instance của Dictionary với List historys.
        /// </summary>
        private static readonly ConditionalWeakTable<Dictionary<(string, string), List<Job_TransactionModel>>, List<Job_TransactionModel>> _listStore = new();

        /// <summary>
        /// 2.Chuyển đổi từ List sang Dictionary (Có cùng tham chiếu).
        /// Khi edit thì cả 2 cùng thay đổi (ngoại trừ add và remove).
        /// </summary>
        /// <param name="historys"></param>
        /// <returns></returns>
        public static Dictionary<(string, string), List<Job_TransactionModel>> BuildDictionary(this List<Job_TransactionModel> historys)
        {
            var dict = new Dictionary<(string, string), List<Job_TransactionModel>>();
            var prKeySet = new HashSet<Guid>();

            if (historys != null)
            {
                foreach (var item in historys.Where(x => x != null))
                {
                    if (item.PR_KEY != Guid.Empty) prKeySet.Add(item.PR_KEY);

                    var key = (item.FR_KEY_REFERENCE, item.JOB_TRAN_ID);
                    if (!dict.TryGetValue(key, out var list))
                    {
                        list = new List<Job_TransactionModel>();
                        dict[key] = list;
                    }
                    list.Add(item);
                }
                _prKeyStore.AddOrUpdate(dict, prKeySet);
            }
            return dict;
        }
        /// <summary>
        /// 2.1 Chuyển đổi từ List sang Dictionary không task
        /// </summary>
        /// <param name="historys"></param>
        /// <returns></returns>
        public static Dictionary<(string, string), List<Job_TransactionModel>> ToGroupedDictionary(this List<Job_TransactionModel> historys)
        {
            return BuildDictionary(historys);
        }
        /// <summary>
        /// 2.2 Chuyển đổi từ List sang Dictionary có dùng task
        /// </summary>
        /// <param name="historys"></param>
        /// <returns></returns>
        public static async Task<Dictionary<(string, string), List<Job_TransactionModel>>> ToGroupedDictionary(this Task<List<Job_TransactionModel>> taskHistorys)
        {
            var historys = await taskHistorys;
            return BuildDictionary(historys);
        }

        /// <summary>
        /// 3.Thêm mới đồng thời 1 dòng vào Dict và Models (không chấp nhận trùng PR_KEY)
        /// </summary>
        /// <param name="dict"></param>
        /// <param name="newItem"></param>
        /// <exception cref="InvalidOperationException"></exception>
        public static void AddTransaction(this Dictionary<(string, string), List<Job_TransactionModel>> dict, Job_TransactionModel newItem)
        {
            if (newItem == null) return;

            if (_prKeyStore.TryGetValue(dict, out var prKeySet))
            {
                if (newItem.PR_KEY != Guid.Empty && !prKeySet.Add(newItem.PR_KEY))
                    throw new InvalidOperationException($"Trùng PR_KEY: {newItem.PR_KEY}");
            }

            var key = (newItem.FR_KEY_REFERENCE, newItem.JOB_TRAN_ID);
            if (!dict.TryGetValue(key, out var list))
            {
                list = new List<Job_TransactionModel>();
                dict[key] = list;
            }
            list.Add(newItem);
        }
        
        /// <summary>
        /// 4. Xóa bớt đồng thời 1 dòng trong Dict và Models
        /// </summary>
        /// <param name="dict"></param>
        /// <param name="itemToRemove"></param>
        public static void RemoveTransaction(this Dictionary<(string, string), List<Job_TransactionModel>> dict, Job_TransactionModel itemToRemove)
        {
            if (itemToRemove == null) return;

            if (_prKeyStore.TryGetValue(dict, out var prKeySet))
            {
                prKeySet.Remove(itemToRemove.PR_KEY);
            }

            var key = (itemToRemove.FR_KEY_REFERENCE, itemToRemove.JOB_TRAN_ID);
            if (dict.TryGetValue(key, out var list))
            {
                list.Remove(itemToRemove);
                if (list.Count == 0) dict.Remove(key);
            }
        }
        /// <summary>
        /// 5. Hàm lấy lại danh sách phẳng cuối cùng (đã bao gồm toàn bộ Thêm, Xóa, Sửa) để mang đi update DB
        /// </summary>
        /// <param name="dict"></param>
        /// <returns></returns>
        public static List<Job_TransactionModel> GetList(this Dictionary<(string, string), List<Job_TransactionModel>> dict)
        {
            if (dict == null) return new List<Job_TransactionModel>();
            return dict.Values.SelectMany(x => x).Where(x => x != null).ToList();
        }
        public static Job_TransactionModel AddSubmit<T>(this List<Job_TransactionModel> historys, T row, Action<Job_TransactionModel> action = null!)
            where T : class
        {
            var prKeyAccessor = AccessorCache.CreatePrimaryKey<T>();
            var empIdAccessor = AccessorCache.CreateField<T>("EMPLOYEE_ID");
            var empIdRegAccessor = AccessorCache.CreateField<T>("EMPLOYEE_ID_REG");
            var tranIdAccessor = AccessorCache.CreateField<T>("JOB_TRAN_ID");
            var statusIdAccessor = AccessorCache.CreateField<T>("JOB_TRAN_STATUS_ID");
            var stepEmpIdAccessor = AccessorCache.CreateField<T>("STEP_EMPLOYEE_ID");
            var nextIdAccessor = AccessorCache.CreateField<T>("NEXT_EMPLOYEE_ID");
            var checkerIdAccessor = AccessorCache.CreateField<T>("EMPLOYEE_ID_CHECK");
            var approverIdAccessor = AccessorCache.CreateField<T>("EMPLOYEE_ID_APPROVED");
            var typePlanAccessor = AccessorCache.CreateField<T>("TYPE_PLAN");
            var listViewAccessor = AccessorCache.CreateField<T>("LIST_VIEW");
            var listStepAccessor = AccessorCache.CreateField<T>("LIST_STEP");
            var stepIdAccessor = AccessorCache.CreateField<T>("STEP_ID");

            string fr_key = prKeyAccessor.Get(row)?.ToString() ?? string.Empty;
            Guid guidfr_key = prKeyAccessor.Get(row) as Guid? ?? Guid.Empty;
            string employeeId = empIdAccessor.Get(row)?.ToString() ?? string.Empty;
            string employeeIdReg = empIdRegAccessor.Get(row)?.ToString() ?? string.Empty;
            string stepEmpId = stepEmpIdAccessor.Get(row)?.ToString() ?? string.Empty;
            string nexterId = nextIdAccessor.Get(row)?.ToString() ?? string.Empty;
            string checkerId = checkerIdAccessor.Get(row)?.ToString() ?? string.Empty;
            string approverId = approverIdAccessor.Get(row)?.ToString() ?? string.Empty;
            int stepId = stepIdAccessor.Get(row) as int? ?? 0;
            string AssignId = string.IsNullOrWhiteSpace(nexterId) ? checkerId : nexterId;
            if (string.IsNullOrWhiteSpace(AssignId))
            {
                AssignId = approverId;
            }
            /* Đoạn Linq này cần tối ưu cho vòng for tránh lag (làm sau)  */
            string Assignlist = new string [] { employeeId, stepEmpId, nexterId, checkerId, approverId }.ToUniqueString();

            /* row là 1 chứng từ */
            var item = new Job_TransactionModel()
            {
                PR_KEY = Guid.CreateVersion7(),
                FR_KEY = guidfr_key,
                FR_KEY_REFERENCE = fr_key,
                TYPE_PLAN = typePlanAccessor.Get(row)?.ToString() ?? string.Empty,
                EMPLOYEE_ID = string.IsNullOrWhiteSpace(employeeId) ? employeeIdReg : employeeId,
                JOB_TRAN_ID = tranIdAccessor.Get(row)?.ToString() ?? string.Empty,
                CONFIRM_STATUS_ID = Job_Tran_Status_Const.CHECK,
                JOB_TRAN_STATUS_ID = Job_Tran_Status_Const.CHECK,
                JOB_COMMENT = string.Empty,
                IS_SEND_MANAGER = true,
                EMPLOYEE_ID_TRANSF = UserContext.employeeId,
                EMPLOYEE_ID_ASSIGN = AssignId,
                EMPLOYEE_ID_APPROVED = approverId,
                EMPLOYEE_ID_ASSIGN_LIST = Assignlist,
                EMPLOYEE_ID_ASSIGN_ATTENDED = string.IsNullOrWhiteSpace(employeeId) ? employeeIdReg : employeeId,
                LIST_VIEW = listViewAccessor.Get(row)?.ToString() ?? string.Empty,
                LIST_STEP = listStepAccessor.Get(row)?.ToString() ?? string.Empty,
                NEXT_STEP_ID = stepId + 1,
                State = RowState.Added
            };

            //item["JOB_COMMENT"] = comment;
            //item["EMPLOYEE_ID_ASSIGN_LIST"] = list;

            /* Gán dữ liệu quy trình duyệt để tính toán - không cần lưu trữ */
            //foreach (DataRow ro in this.DataTable.Rows)
            //{
            //    if (fr_key == ro["FR_KEY_REFERENCE"].ToString() && job_tran_id == ro["JOB_TRAN_ID"].ToString())
            //    {
            //        ro["CONFIRM_STATUS_ID"] = Job_Tran_Status_Const.CHECK;
            //    }
            //}

            // Thực thi action tùy chỉnh (nếu có) trước khi add vào list
            action?.Invoke(item);
            // Thêm vào danh sách historys
            historys.Add(item);

            return item;
        }
        public static Job_TransactionModel AddWithdraw<T>(this Dictionary<(string, string), List<Job_TransactionModel>> dict, T row, Action<Job_TransactionModel> action = null!)
            where T : class
        {
            var prKeyAccessor = AccessorCache.CreatePrimaryKey<T>();
            var empIdAccessor = AccessorCache.CreateField<T>("EMPLOYEE_ID");
            var empIdRegAccessor = AccessorCache.CreateField<T>("EMPLOYEE_ID_REG");
            var tranIdAccessor = AccessorCache.CreateField<T>("JOB_TRAN_ID");
            var statusIdAccessor = AccessorCache.CreateField<T>("JOB_TRAN_STATUS_ID");
            var stepEmpIdAccessor = AccessorCache.CreateField<T>("STEP_EMPLOYEE_ID");
            var nextIdAccessor = AccessorCache.CreateField<T>("NEXT_EMPLOYEE_ID");
            var checkerIdAccessor = AccessorCache.CreateField<T>("EMPLOYEE_ID_CHECK");
            var approverIdAccessor = AccessorCache.CreateField<T>("EMPLOYEE_ID_APPROVED");
            var typePlanAccessor = AccessorCache.CreateField<T>("TYPE_PLAN");
            var listViewAccessor = AccessorCache.CreateField<T>("LIST_VIEW");
            var listStepAccessor = AccessorCache.CreateField<T>("LIST_STEP");
            var stepIdAccessor = AccessorCache.CreateField<T>("STEP_ID");

            string fr_key = prKeyAccessor.Get(row)?.ToString() ?? string.Empty;
            Guid guidfr_key = prKeyAccessor.Get(row) as Guid? ?? Guid.Empty;
            string tranId = tranIdAccessor.Get(row)?.ToString() ?? string.Empty;
            string employeeId = empIdAccessor.Get(row)?.ToString() ?? string.Empty;
            string employeeIdReg = empIdRegAccessor.Get(row)?.ToString() ?? string.Empty;
            string stepEmpId = stepEmpIdAccessor.Get(row)?.ToString() ?? string.Empty;
            string nexterId = nextIdAccessor.Get(row)?.ToString() ?? string.Empty;
            string checkerId = checkerIdAccessor.Get(row)?.ToString() ?? string.Empty;
            string approverId = approverIdAccessor.Get(row)?.ToString() ?? string.Empty;
            int stepId = stepIdAccessor.Get(row) as int? ?? 0;
            string AssignId = string.IsNullOrWhiteSpace(nexterId) ? checkerId : nexterId;
            if (string.IsNullOrWhiteSpace(AssignId))
            {
                AssignId = approverId;
            }
            string Assignlist = new string[] { }.ToUniqueString();

            /* row là 1 chứng từ */
            var item = new Job_TransactionModel()
            {
                PR_KEY = Guid.CreateVersion7(),
                FR_KEY = guidfr_key,
                FR_KEY_REFERENCE = fr_key,
                TYPE_PLAN = typePlanAccessor.Get(row)?.ToString() ?? string.Empty,
                EMPLOYEE_ID = string.IsNullOrWhiteSpace(employeeId) ? employeeIdReg : employeeId,
                JOB_TRAN_ID = tranId,
                CONFIRM_STATUS_ID = Job_Tran_Status_Const.CHECKED,
                JOB_TRAN_STATUS_ID = Job_Tran_Status_Const.WITHDRAW,
                JOB_COMMENT = string.Empty,
                IS_SEND_MANAGER = true,
                EMPLOYEE_ID_TRANSF = UserContext.employeeId,
                EMPLOYEE_ID_ASSIGN = AssignId,
                EMPLOYEE_ID_APPROVED = approverId,
                EMPLOYEE_ID_ASSIGN_LIST = Assignlist,
                EMPLOYEE_ID_ASSIGN_ATTENDED = string.IsNullOrWhiteSpace(employeeId) ? employeeIdReg : employeeId,
                LIST_VIEW = listViewAccessor.Get(row)?.ToString() ?? string.Empty,
                LIST_STEP = listStepAccessor.Get(row)?.ToString() ?? string.Empty,
                NEXT_STEP_ID = stepId + 1,
                State = RowState.Added,
            };

            
            // Thực thi action tùy chỉnh (nếu có) trước khi add vào list
            action?.Invoke(item);
            // Thêm vào danh sách historys
            dict.AddTransaction(item);
            /* Gán dữ liệu quy trình duyệt để tính toán - không cần lưu trữ */
            if (dict.TryGetValue((fr_key, tranId), out var items) && items != null) {
                foreach (var it in items) {
                    if(it != null){
                        it.CONFIRM_STATUS_ID = Job_Tran_Status_Const.CHECKED;
                        it.State = RowState.Modified;
                    }
                }
            }
            return item;
        }
        
        //public static Job_TransactionModel AddApprove<T>(this Dictionary<(string, string), List<Job_TransactionModel>> dict, T row, Action<Job_TransactionModel> action = null!)
        //    where T : class
        //{
        //    var prKeyAccessor = AccessorCache.CreatePrimaryKey<T>();
        //    var empIdAccessor = AccessorCache.CreateField<T>("EMPLOYEE_ID");
        //    var empIdRegAccessor = AccessorCache.CreateField<T>("EMPLOYEE_ID_REG");
        //    var tranIdAccessor = AccessorCache.CreateField<T>("JOB_TRAN_ID");
        //    var statusIdAccessor = AccessorCache.CreateField<T>("JOB_TRAN_STATUS_ID");
        //    var stepEmpIdAccessor = AccessorCache.CreateField<T>("STEP_EMPLOYEE_ID");
        //    var nextIdAccessor = AccessorCache.CreateField<T>("NEXT_EMPLOYEE_ID");
        //    var checkerIdAccessor = AccessorCache.CreateField<T>("EMPLOYEE_ID_CHECK");
        //    var approverIdAccessor = AccessorCache.CreateField<T>("EMPLOYEE_ID_APPROVED");
        //    var typePlanAccessor = AccessorCache.CreateField<T>("TYPE_PLAN");
        //    var listViewAccessor = AccessorCache.CreateField<T>("LIST_VIEW");
        //    var listStepAccessor = AccessorCache.CreateField<T>("LIST_STEP");
        //    var stepIdAccessor = AccessorCache.CreateField<T>("STEP_ID");

        //    string fr_key = prKeyAccessor.Get(row)?.ToString() ?? string.Empty;
        //    Guid guidfr_key = prKeyAccessor.Get(row) as Guid? ?? Guid.Empty;
        //    string tranId = tranIdAccessor.Get(row)?.ToString() ?? string.Empty;
        //    string employeeId = empIdAccessor.Get(row)?.ToString() ?? string.Empty;
        //    string employeeIdReg = empIdRegAccessor.Get(row)?.ToString() ?? string.Empty;
        //    string statusId = statusIdAccessor.Get(row)?.ToString() ?? string.Empty;
        //    string stepEmpId = stepEmpIdAccessor.Get(row)?.ToString() ?? string.Empty;
        //    string nexterId = nextIdAccessor.Get(row)?.ToString() ?? string.Empty;
        //    string checkerId = checkerIdAccessor.Get(row)?.ToString() ?? string.Empty;
        //    string approverId = approverIdAccessor.Get(row)?.ToString() ?? string.Empty;
        //    int stepId = stepIdAccessor.Get(row) as int? ?? 0;
        //    string AssignId = string.Empty;
        //    if (statusId == Job_Tran_Status_Const.APPROVED)
        //    {
        //        AssignId = !string.IsNullOrWhiteSpace(employeeIdReg) ? employeeIdReg : employeeId;
        //    }
        //    else
        //    {
        //        AssignId = string.IsNullOrWhiteSpace(nexterId) ? approverId : nexterId;
        //        if (string.IsNullOrWhiteSpace(AssignId))
        //        {
        //            AssignId = approverId;
        //        }
        //    }
        //    string Assignlist = new string[] { }.ToUniqueString();

        //    /* row là 1 chứng từ */
        //    var item = new Job_TransactionModel()
        //    {
        //        PR_KEY = Guid.CreateVersion7(),
        //        FR_KEY = guidfr_key,
        //        FR_KEY_REFERENCE = fr_key,
        //        TYPE_PLAN = typePlanAccessor.Get(row)?.ToString() ?? string.Empty,
        //        EMPLOYEE_ID = string.IsNullOrWhiteSpace(employeeId) ? employeeIdReg : employeeId,
        //        JOB_TRAN_ID = tranId,
        //        CONFIRM_STATUS_ID = (statusId == Job_Tran_Status_Const.APPROVED) ? Job_Tran_Status_Const.CHECKED : Job_Tran_Status_Const.CHECK,
        //        JOB_TRAN_STATUS_ID = (statusId == Job_Tran_Status_Const.APPROVED) ? Job_Tran_Status_Const.APPROVED : Job_Tran_Status_Const.CHECKED,
        //        JOB_COMMENT = string.Empty,
        //        IS_SEND_MANAGER = true,
        //        EMPLOYEE_ID_TRANSF = UserContext.employeeId,
        //        EMPLOYEE_ID_ASSIGN = AssignId,
        //        EMPLOYEE_ID_APPROVED = approverId,
        //        EMPLOYEE_ID_ASSIGN_LIST = Assignlist,
        //        EMPLOYEE_ID_ASSIGN_ATTENDED = string.IsNullOrWhiteSpace(employeeId) ? employeeIdReg : employeeId,
        //        LIST_VIEW = listViewAccessor.Get(row)?.ToString() ?? string.Empty,
        //        LIST_STEP = listStepAccessor.Get(row)?.ToString() ?? string.Empty,
        //        NEXT_STEP_ID = stepId + 1,
        //        State = RowState.Added,
        //    };


        //    // Thực thi action tùy chỉnh (nếu có) trước khi add vào list
        //    action?.Invoke(item);
        //    // Thêm vào danh sách historys
        //    dict.AddTransaction(item);
        //    /* Gán dữ liệu quy trình duyệt để tính toán - không cần lưu trữ */
        //    if (dict.TryGetValue((fr_key, tranId), out var items) && items != null)
        //    {
        //        foreach (var it in items)
        //        {
        //            if (it != null)
        //            {
        //                it.CONFIRM_STATUS_ID = (statusId == Job_Tran_Status_Const.APPROVED) ? Job_Tran_Status_Const.CHECKED : Job_Tran_Status_Const.CHECK;
        //                it.State = RowState.Modified;
        //            }
        //        }
        //    }
        //    return item;
        //}

        public static Job_TransactionModel AddSubmit<T>(this RowModel<Job_TransactionModel> models, T row, Action<Job_TransactionModel> action = null!)
            where T : class
        {
            var prKeyAccessor = AccessorCache.CreatePrimaryKey<T>();
            var empIdAccessor = AccessorCache.CreateField<T>("EMPLOYEE_ID");
            var empIdRegAccessor = AccessorCache.CreateField<T>("EMPLOYEE_ID_REG");
            var tranIdAccessor = AccessorCache.CreateField<T>("JOB_TRAN_ID");
            var statusIdAccessor = AccessorCache.CreateField<T>("JOB_TRAN_STATUS_ID");
            var stepEmpIdAccessor = AccessorCache.CreateField<T>("STEP_EMPLOYEE_ID");
            var nextIdAccessor = AccessorCache.CreateField<T>("NEXT_EMPLOYEE_ID");
            var checkerIdAccessor = AccessorCache.CreateField<T>("EMPLOYEE_ID_CHECK");
            var approverIdAccessor = AccessorCache.CreateField<T>("EMPLOYEE_ID_APPROVED");
            var typePlanAccessor = AccessorCache.CreateField<T>("TYPE_PLAN");
            var listViewAccessor = AccessorCache.CreateField<T>("LIST_VIEW");
            var listStepAccessor = AccessorCache.CreateField<T>("LIST_STEP");
            var stepIdAccessor = AccessorCache.CreateField<T>("STEP_ID");

            string fr_key = prKeyAccessor.Get(row)?.ToString() ?? string.Empty;
            Guid guidfr_key = prKeyAccessor.Get(row) as Guid? ?? Guid.Empty;
            string employeeId = empIdAccessor.Get(row)?.ToString() ?? string.Empty;
            string employeeIdReg = empIdRegAccessor.Get(row)?.ToString() ?? string.Empty;
            string stepEmpId = stepEmpIdAccessor.Get(row)?.ToString() ?? string.Empty;
            string nexterId = nextIdAccessor.Get(row)?.ToString() ?? string.Empty;
            string checkerId = checkerIdAccessor.Get(row)?.ToString() ?? string.Empty;
            string approverId = approverIdAccessor.Get(row)?.ToString() ?? string.Empty;
            int stepId = stepIdAccessor.Get(row) as int? ?? 0;
            string AssignId = string.IsNullOrWhiteSpace(nexterId) ? checkerId : nexterId;
            if (string.IsNullOrWhiteSpace(AssignId))
            {
                AssignId = approverId;
            }
            /* Đoạn Linq này cần tối ưu cho vòng for tránh lag (làm sau)  */
            string Assignlist = new string[] { employeeId, stepEmpId, nexterId, checkerId, approverId }.ToUniqueString();

            /* row là 1 chứng từ */
            var item = new Job_TransactionModel()
            {
                PR_KEY = Guid.CreateVersion7(),
                FR_KEY = guidfr_key,
                FR_KEY_REFERENCE = fr_key,
                TYPE_PLAN = typePlanAccessor.Get(row)?.ToString() ?? string.Empty,
                EMPLOYEE_ID = string.IsNullOrWhiteSpace(employeeId) ? employeeIdReg : employeeId,
                JOB_TRAN_ID = tranIdAccessor.Get(row)?.ToString() ?? string.Empty,
                CONFIRM_STATUS_ID = Job_Tran_Status_Const.CHECK,
                JOB_TRAN_STATUS_ID = Job_Tran_Status_Const.CHECK,
                JOB_COMMENT = string.Empty,
                IS_SEND_MANAGER = true,
                EMPLOYEE_ID_TRANSF = UserContext.employeeId,
                EMPLOYEE_ID_ASSIGN = AssignId,
                EMPLOYEE_ID_APPROVED = approverId,
                EMPLOYEE_ID_ASSIGN_LIST = Assignlist,
                EMPLOYEE_ID_ASSIGN_ATTENDED = string.IsNullOrWhiteSpace(employeeId) ? employeeIdReg : employeeId,
                LIST_VIEW = listViewAccessor.Get(row)?.ToString() ?? string.Empty,
                LIST_STEP = listStepAccessor.Get(row)?.ToString() ?? string.Empty,
                NEXT_STEP_ID = stepId + 1
            };

            // Thực thi action tùy chỉnh (nếu có) trước khi add vào list
            action?.Invoke(item);
            // Thêm vào danh sách historys
            models.Add(item);

            return item;
        }
        public static Job_TransactionModel AddWithdraw<T>(this RowModel<Job_TransactionModel> models, T row, Action<Job_TransactionModel> action = null!)
            where T : class
        {
            var prKeyAccessor = AccessorCache.CreatePrimaryKey<T>();
            var empIdAccessor = AccessorCache.CreateField<T>("EMPLOYEE_ID");
            var empIdRegAccessor = AccessorCache.CreateField<T>("EMPLOYEE_ID_REG");
            var tranIdAccessor = AccessorCache.CreateField<T>("JOB_TRAN_ID");
            var statusIdAccessor = AccessorCache.CreateField<T>("JOB_TRAN_STATUS_ID");
            var stepEmpIdAccessor = AccessorCache.CreateField<T>("STEP_EMPLOYEE_ID");
            var nextIdAccessor = AccessorCache.CreateField<T>("NEXT_EMPLOYEE_ID");
            var checkerIdAccessor = AccessorCache.CreateField<T>("EMPLOYEE_ID_CHECK");
            var approverIdAccessor = AccessorCache.CreateField<T>("EMPLOYEE_ID_APPROVED");
            var typePlanAccessor = AccessorCache.CreateField<T>("TYPE_PLAN");
            var listViewAccessor = AccessorCache.CreateField<T>("LIST_VIEW");
            var listStepAccessor = AccessorCache.CreateField<T>("LIST_STEP");
            var stepIdAccessor = AccessorCache.CreateField<T>("STEP_ID");

            string fr_key = prKeyAccessor.Get(row)?.ToString() ?? string.Empty;
            Guid guidfr_key = prKeyAccessor.Get(row) as Guid? ?? Guid.Empty;
            string tranId = tranIdAccessor.Get(row)?.ToString() ?? string.Empty;
            string employeeId = empIdAccessor.Get(row)?.ToString() ?? string.Empty;
            string employeeIdReg = empIdRegAccessor.Get(row)?.ToString() ?? string.Empty;
            string stepEmpId = stepEmpIdAccessor.Get(row)?.ToString() ?? string.Empty;
            string nexterId = nextIdAccessor.Get(row)?.ToString() ?? string.Empty;
            string checkerId = checkerIdAccessor.Get(row)?.ToString() ?? string.Empty;
            string approverId = approverIdAccessor.Get(row)?.ToString() ?? string.Empty;
            int stepId = stepIdAccessor.Get(row) as int? ?? 0;
            string AssignId = string.IsNullOrWhiteSpace(nexterId) ? checkerId : nexterId;
            if (string.IsNullOrWhiteSpace(AssignId))
            {
                AssignId = approverId;
            }
            string Assignlist = new string[] { }.ToUniqueString();

            /* row là 1 chứng từ */
            var item = new Job_TransactionModel()
            {
                PR_KEY = Guid.CreateVersion7(),
                FR_KEY = guidfr_key,
                FR_KEY_REFERENCE = fr_key,
                TYPE_PLAN = typePlanAccessor.Get(row)?.ToString() ?? string.Empty,
                EMPLOYEE_ID = string.IsNullOrWhiteSpace(employeeId) ? employeeIdReg : employeeId,
                JOB_TRAN_ID = tranId,
                CONFIRM_STATUS_ID = Job_Tran_Status_Const.CHECKED,
                JOB_TRAN_STATUS_ID = Job_Tran_Status_Const.WITHDRAW,
                JOB_COMMENT = string.Empty,
                IS_SEND_MANAGER = true,
                EMPLOYEE_ID_TRANSF = UserContext.employeeId,
                EMPLOYEE_ID_ASSIGN = AssignId,
                EMPLOYEE_ID_APPROVED = approverId,
                EMPLOYEE_ID_ASSIGN_LIST = Assignlist,
                EMPLOYEE_ID_ASSIGN_ATTENDED = string.IsNullOrWhiteSpace(employeeId) ? employeeIdReg : employeeId,
                LIST_VIEW = listViewAccessor.Get(row)?.ToString() ?? string.Empty,
                LIST_STEP = listStepAccessor.Get(row)?.ToString() ?? string.Empty,
                NEXT_STEP_ID = stepId + 1
            };


            // Thực thi action tùy chỉnh (nếu có) trước khi add vào list
            action?.Invoke(item);
            // Thêm vào danh sách historys
            models.Add(item);

            var items = models.FindEntriesByIndex([fr_key, tranId]);
            /* Gán dữ liệu quy trình duyệt để tính toán - không cần lưu trữ */
            if (items != null && items.Count > 0)
            {
                foreach (var it in items)
                {
                    if (it != null)
                    {
                        it.Set("CONFIRM_STATUS_ID", Job_Tran_Status_Const.CHECKED);
                    }
                }
            }
            return item;
        }
        public static Job_TransactionModel AddApprove<T>(this RowModel<Job_TransactionModel> models, T row, Action<Job_TransactionModel> action = null!)
            where T : class
        {
            var prKeyAccessor = AccessorCache.CreatePrimaryKey<T>();
            var empIdAccessor = AccessorCache.CreateField<T>("EMPLOYEE_ID");
            var empIdRegAccessor = AccessorCache.CreateField<T>("EMPLOYEE_ID_REG");
            var tranIdAccessor = AccessorCache.CreateField<T>("JOB_TRAN_ID");
            var statusIdAccessor = AccessorCache.CreateField<T>("JOB_TRAN_STATUS_ID");
            var stepEmpIdAccessor = AccessorCache.CreateField<T>("STEP_EMPLOYEE_ID");
            var nextIdAccessor = AccessorCache.CreateField<T>("NEXT_EMPLOYEE_ID");
            var checkerIdAccessor = AccessorCache.CreateField<T>("EMPLOYEE_ID_CHECK");
            var approverIdAccessor = AccessorCache.CreateField<T>("EMPLOYEE_ID_APPROVED");
            var typePlanAccessor = AccessorCache.CreateField<T>("TYPE_PLAN");
            var listViewAccessor = AccessorCache.CreateField<T>("LIST_VIEW");
            var listStepAccessor = AccessorCache.CreateField<T>("LIST_STEP");
            var stepIdAccessor = AccessorCache.CreateField<T>("STEP_ID");

            string fr_key = prKeyAccessor.Get(row)?.ToString() ?? string.Empty;
            Guid guidfr_key = prKeyAccessor.Get(row) as Guid? ?? Guid.Empty;
            string tranId = tranIdAccessor.Get(row)?.ToString() ?? string.Empty;
            string employeeId = empIdAccessor.Get(row)?.ToString() ?? string.Empty;
            string employeeIdReg = empIdRegAccessor.Get(row)?.ToString() ?? string.Empty;
            string statusId = statusIdAccessor.Get(row)?.ToString() ?? string.Empty;
            string stepEmpId = stepEmpIdAccessor.Get(row)?.ToString() ?? string.Empty;
            string nexterId = nextIdAccessor.Get(row)?.ToString() ?? string.Empty;
            string checkerId = checkerIdAccessor.Get(row)?.ToString() ?? string.Empty;
            string approverId = approverIdAccessor.Get(row)?.ToString() ?? string.Empty;
            int stepId = stepIdAccessor.Get(row) as int? ?? 0;
            string AssignId = string.Empty;
            if (statusId == Job_Tran_Status_Const.APPROVED)
            {
                AssignId = !string.IsNullOrWhiteSpace(employeeIdReg) ? employeeIdReg : employeeId;
            }
            else
            {
                AssignId = string.IsNullOrWhiteSpace(nexterId) ? approverId : nexterId;
                if (string.IsNullOrWhiteSpace(AssignId))
                {
                    AssignId = approverId;
                }
            }
            string Assignlist = new string[] { }.ToUniqueString();

            /* row là 1 chứng từ */
            var item = new Job_TransactionModel()
            {
                PR_KEY = Guid.CreateVersion7(),
                FR_KEY = guidfr_key,
                FR_KEY_REFERENCE = fr_key,
                TYPE_PLAN = typePlanAccessor.Get(row)?.ToString() ?? string.Empty,
                EMPLOYEE_ID = string.IsNullOrWhiteSpace(employeeId) ? employeeIdReg : employeeId,
                JOB_TRAN_ID = tranId,
                CONFIRM_STATUS_ID = (statusId == Job_Tran_Status_Const.APPROVED) ? Job_Tran_Status_Const.CHECKED : Job_Tran_Status_Const.CHECK,
                JOB_TRAN_STATUS_ID = (statusId == Job_Tran_Status_Const.APPROVED) ? Job_Tran_Status_Const.APPROVED : Job_Tran_Status_Const.CHECKED,
                JOB_COMMENT = string.Empty,
                IS_SEND_MANAGER = true,
                EMPLOYEE_ID_TRANSF = UserContext.employeeId,
                EMPLOYEE_ID_ASSIGN = AssignId,
                EMPLOYEE_ID_APPROVED = approverId,
                EMPLOYEE_ID_ASSIGN_LIST = Assignlist,
                EMPLOYEE_ID_ASSIGN_ATTENDED = string.IsNullOrWhiteSpace(employeeId) ? employeeIdReg : employeeId,
                LIST_VIEW = listViewAccessor.Get(row)?.ToString() ?? string.Empty,
                LIST_STEP = listStepAccessor.Get(row)?.ToString() ?? string.Empty,
                NEXT_STEP_ID = stepId + 1
            };


            // Thực thi action tùy chỉnh (nếu có) trước khi add vào list
            action?.Invoke(item);
            // Thêm vào danh sách historys
            models.Add(item);

            var items = models.FindEntriesByIndex([fr_key, tranId]);
            /* Gán dữ liệu quy trình duyệt để tính toán - không cần lưu trữ */
            if (items != null && items.Count > 0)
            {
                foreach (var it in items)
                {
                    if (it != null)
                    {
                        it.Set("CONFIRM_STATUS_ID", (statusId == Job_Tran_Status_Const.APPROVED) ? Job_Tran_Status_Const.CHECKED : Job_Tran_Status_Const.CHECK);
                    }
                }
            }
            return item;
        }
        public static Job_TransactionModel AddCancel<T>(this RowModel<Job_TransactionModel> models, T row, Action<Job_TransactionModel> action = null!)
            where T : class
        {
            var prKeyAccessor = AccessorCache.CreatePrimaryKey<T>();
            var empIdAccessor = AccessorCache.CreateField<T>("EMPLOYEE_ID");
            var empIdRegAccessor = AccessorCache.CreateField<T>("EMPLOYEE_ID_REG");
            var tranIdAccessor = AccessorCache.CreateField<T>("JOB_TRAN_ID");
            var statusIdAccessor = AccessorCache.CreateField<T>("JOB_TRAN_STATUS_ID");
            var stepEmpIdAccessor = AccessorCache.CreateField<T>("STEP_EMPLOYEE_ID");
            var nextIdAccessor = AccessorCache.CreateField<T>("NEXT_EMPLOYEE_ID");
            var checkerIdAccessor = AccessorCache.CreateField<T>("EMPLOYEE_ID_CHECK");
            var approverIdAccessor = AccessorCache.CreateField<T>("EMPLOYEE_ID_APPROVED");
            var typePlanAccessor = AccessorCache.CreateField<T>("TYPE_PLAN");
            var listViewAccessor = AccessorCache.CreateField<T>("LIST_VIEW");
            var listStepAccessor = AccessorCache.CreateField<T>("LIST_STEP");
            var stepIdAccessor = AccessorCache.CreateField<T>("STEP_ID");

            string fr_key = prKeyAccessor.Get(row)?.ToString() ?? string.Empty;
            Guid guidfr_key = prKeyAccessor.Get(row) as Guid? ?? Guid.Empty;
            string tranId = tranIdAccessor.Get(row)?.ToString() ?? string.Empty;
            string employeeId = empIdAccessor.Get(row)?.ToString() ?? string.Empty;
            string employeeIdReg = empIdRegAccessor.Get(row)?.ToString() ?? string.Empty;
            string statusId = statusIdAccessor.Get(row)?.ToString() ?? string.Empty;
            string stepEmpId = stepEmpIdAccessor.Get(row)?.ToString() ?? string.Empty;
            string nexterId = nextIdAccessor.Get(row)?.ToString() ?? string.Empty;
            string checkerId = checkerIdAccessor.Get(row)?.ToString() ?? string.Empty;
            string approverId = approverIdAccessor.Get(row)?.ToString() ?? string.Empty;
            int stepId = stepIdAccessor.Get(row) as int? ?? 0;
            string AssignId = !string.IsNullOrWhiteSpace(employeeIdReg) ? employeeIdReg : employeeId;
            string Assignlist = new string[] { }.ToUniqueString();

            /* row là 1 chứng từ */
            var item = new Job_TransactionModel()
            {
                PR_KEY = Guid.CreateVersion7(),
                FR_KEY = guidfr_key,
                FR_KEY_REFERENCE = fr_key,
                TYPE_PLAN = typePlanAccessor.Get(row)?.ToString() ?? string.Empty,
                EMPLOYEE_ID = string.IsNullOrWhiteSpace(employeeId) ? employeeIdReg : employeeId,
                JOB_TRAN_ID = tranId,
                CONFIRM_STATUS_ID = Job_Tran_Status_Const.CHECKED,
                JOB_TRAN_STATUS_ID = Job_Tran_Status_Const.CANCEL,
                JOB_COMMENT = string.Empty,
                IS_SEND_MANAGER = true,
                EMPLOYEE_ID_TRANSF = UserContext.employeeId,
                EMPLOYEE_ID_ASSIGN = AssignId,
                EMPLOYEE_ID_APPROVED = approverId,
                EMPLOYEE_ID_ASSIGN_LIST = Assignlist,
                EMPLOYEE_ID_ASSIGN_ATTENDED = string.IsNullOrWhiteSpace(employeeId) ? employeeIdReg : employeeId,
                LIST_VIEW = listViewAccessor.Get(row)?.ToString() ?? string.Empty,
                LIST_STEP = listStepAccessor.Get(row)?.ToString() ?? string.Empty,
                NEXT_STEP_ID = stepId + 1
            };


            // Thực thi action tùy chỉnh (nếu có) trước khi add vào list
            action?.Invoke(item);
            // Thêm vào danh sách historys
            models.Add(item);

            var items = models.FindEntriesByIndex([fr_key, tranId]);
            /* Gán dữ liệu quy trình duyệt để tính toán - không cần lưu trữ */
            if (items != null && items.Count > 0)
            {
                foreach (var it in items)
                {
                    if (it != null)
                    {
                        it.Set("CONFIRM_STATUS_ID", Job_Tran_Status_Const.CHECKED);
                    }
                }
            }
            return item;
        }

    }
}
