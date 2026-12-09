using Main.Dtos;
using Main.Utilities;
using Newtonsoft.Json;
using Share.Bridge;
using Share.Constants;

namespace Share.Extensions
{
    public static class ClassExtension
    {
        public static bool TryApprovalStep<T>(this T item, string user_employee_id, Action<FrKey_Step>? onApproved = null)
            where T : class, new()
        {
            StepApproval Item = new StepApproval();
            //bool IsOnlyOneApprover = await JobTranCache.IsOnlyOneApprover(r.JOB_TRAN_ID);
            var listStepAccessor = AccessorCache.CreateField<T>("LIST_STEP");
            var nowStepAccessor = AccessorCache.CreateField<T>("STEP_NOW");
            var stepIdAccessor = AccessorCache.CreateField<T>("STEP_ID");
            var tranIdAccessor = AccessorCache.CreateField<T>("JOB_TRAN_ID");
            var CheckerIdAccessor = AccessorCache.CreateField<T>("EMPLOYEE_ID_CHECK");
            var NexterIdAccessor = AccessorCache.CreateField<T>("NEXT_EMPLOYEE_ID");
            var NexterNameAccessor = AccessorCache.CreateField<T>("NEXT_EMPLOYEE_NAME");
            var ApproverIdAccessor = AccessorCache.CreateField<T>("EMPLOYEE_ID_APPROVED");
            var StepEmployeeIdAccessor = AccessorCache.CreateField<T>("STEP_EMPLOYEE_ID");
            var JtStatusIdAccessor = AccessorCache.CreateField<T>("JOB_TRAN_STATUS_ID");
            var stepIdGetter = stepIdAccessor.Get(item);

            string listStep = listStepAccessor.Get(item)?.ToString() ?? string.Empty;
            string nowStep = nowStepAccessor.Get(item)?.ToString() ?? string.Empty;
            string tranId = tranIdAccessor.Get(item)?.ToString() ?? string.Empty;
            string statusId = JtStatusIdAccessor.Get(item)?.ToString() ?? string.Empty;
            if(tranId == Dm_Job_Tran.CHECK_IN_OUT_MAP || tranId == Dm_Job_Tran.EDIT_CHECK_IN_OUT)
            {
                ApproverIdAccessor = AccessorCache.CreateField<T>("APPROVED_EMPLOYEE_ID");
            }
            if (string.IsNullOrWhiteSpace(listStep) || stepIdGetter == null)
            {
                return false;
            }
            nowStep = nowStep.Replace(" ", "");
            int stepId = stepIdGetter as int? ?? 0;

            var nSteps = JsonConvert.DeserializeObject<List<FrKey_Step>>(nowStep);
            bool IsOnlyOneApprover = AppBridge.IsOnlyOneApprover(tranId);
            bool IsApprovedFromCancel = AppBridge.IsApprovedFromCancel(tranId);
            var dtStep = JsonConvert.DeserializeObject<List<FrKey_Step>>(listStep);
            if (IsApprovedFromCancel && statusId == "CANCEL")
            {
                /* Cho phép duyệt lại sau khi đã hủy đơn */
                var matchedStep = dtStep?.FirstOrDefault(x =>
                    string.Equals(x.STEP_EMPLOYEE_ID?.Trim(), user_employee_id?.Trim(), StringComparison.OrdinalIgnoreCase) &&
                    x.STEP_ID == stepId &&
                    x.JOB_TRAN_STATUS_ID == "APPROVED");

                if (matchedStep != null)
                {
                    if (Item != null)
                    {
                        Item.Step_Id = matchedStep.STEP_ID;
                        Item.Step_Employee_Id = matchedStep.STEP_EMPLOYEE_ID;
                        Item.Status_Id = matchedStep.JOB_TRAN_STATUS_ID;
                        Item.Employee_Id_Approved = matchedStep.STEP_EMPLOYEE_ID;
                        Item.Next_Employee_Id = string.Empty;
                    }
                    stepIdAccessor.Set(item, matchedStep.STEP_ID);
                    StepEmployeeIdAccessor.Set(item, user_employee_id);
                    ApproverIdAccessor.Set(item, user_employee_id);
                    NexterIdAccessor.Set(item, string.Empty);
                    NexterNameAccessor.Set(item, string.Empty);
                    JtStatusIdAccessor.Set(item, "APPROVED");

                    if (onApproved != null) onApproved.Invoke(matchedStep);
                    return true;
                }
            }
            else
            {
                if (nowStep.IndexOf(@"STEP_EMPLOYEE_ID:""" + user_employee_id + @""",") == -1 && nowStep.IndexOf(@"""STEP_EMPLOYEE_ID"":""" + user_employee_id + @""",") == -1)
                {
                    return false;
                }
                else
                {
                    /* Tìm bước duyệt hiện tại */
                    List<FrKey_Step> RowNow = nSteps?.Where(x => x.STEP_EMPLOYEE_ID == user_employee_id && x.STEP_ID > stepId).ToList() ?? new List<FrKey_Step>();
                    if (RowNow == null || RowNow.Count == 0)
                    {
                        return false;
                    }

                    /* Lấy giá trị mặc định */
                    string defaultEmpApproved = string.Empty;
                    if (string.Equals(tranId, "CHECK_IN_OUT_MAP", StringComparison.OrdinalIgnoreCase) || string.Equals(tranId, "EDIT_CHECK_IN_OUT", StringComparison.OrdinalIgnoreCase))
                    {
                        var ApproverDefaultAccessor = AccessorCache.CreateField<T>("APPROVED_EMPLOYEE_ID");
                        defaultEmpApproved = ApproverDefaultAccessor.Get(item)?.ToString() ?? string.Empty;
                    }
                    else
                    {
                        defaultEmpApproved = ApproverIdAccessor.Get(item)?.ToString() ?? string.Empty;
                    }
                    /* Bước duyệt hiện tại */
                    Item.Step_Id = RowNow[0].STEP_ID;
                    Item.Step_Employee_Id = RowNow[0].STEP_EMPLOYEE_ID;
                    Item.Status_Id = RowNow[0].JOB_TRAN_STATUS_ID;

                    /* Tìm bước duyệt kế tiếp */
                    List<FrKey_Step> RowStep = dtStep?.Where(x => x.STEP_ID > Item.Step_Id).ToList() ?? new List<FrKey_Step>();
                    if (RowStep.Count > 0)
                    {
                        Item.Next_Step_Id = RowStep[0].STEP_ID;
                        Item.Next_Employee_Id = RowStep[0].STEP_EMPLOYEE_ID;
                        Item.Next_Status_Id = RowStep[0].JOB_TRAN_STATUS_ID;
                        if (Item.Next_Status_Id == "APPROVED")
                        {
                            bool isAny = RowStep.Any(x => x.STEP_EMPLOYEE_ID == defaultEmpApproved && defaultEmpApproved != string.Empty);
                            if (isAny)
                            {
                                Item.Next_Employee_Id = defaultEmpApproved;
                            }
                        }
                    }
                    if (Item.Status_Id == "APPROVED")
                    {
                        Item.Employee_Id_Approved = defaultEmpApproved != string.Empty ? defaultEmpApproved : RowNow[0].STEP_EMPLOYEE_ID;
                        JtStatusIdAccessor.Set(item, "APPROVED");
                        ApproverIdAccessor.Set(item, user_employee_id);
                    }
                    else
                    {
                        /* Tìm người duyệt mặc định */
                        var RowAppoved = dtStep?.Where(x => x.STEP_ID > Item.Step_Id && x.JOB_TRAN_STATUS_ID == "APPROVED").ToList() ?? new List<FrKey_Step>();
                        if (RowAppoved.Count > 0)
                        {
                            Item.Employee_Id_Approved = defaultEmpApproved != string.Empty ? defaultEmpApproved : RowAppoved[0].STEP_EMPLOYEE_ID;
                        }
                        JtStatusIdAccessor.Set(item, "CHECKED");
                        CheckerIdAccessor.Set(item, user_employee_id);
                        ApproverIdAccessor.Set(item, Item.Employee_Id_Approved);
                    }
                    stepIdAccessor.Set(item, Item.Step_Id);
                    StepEmployeeIdAccessor.Set(item, user_employee_id);
                    NexterIdAccessor.Set(item, Item.Next_Employee_Id);
                    NexterNameAccessor.Set(item, AppBridge.GetEmployeeName(Item.Next_Employee_Id));
                    /* Sửa chỗ này thêm NexterNameAccessor từ Cache  */
                    if (onApproved != null) onApproved.Invoke(RowNow[0]);
                    return true;
                }
            }

            return false;
        }
        public static bool TryCancelStep<T>(this T item, string user_employee_id, Action<FrKey_Step>? onCancel = null)
            where T : class, new()
        {
            StepApproval Item = new StepApproval();
            //bool IsOnlyOneApprover = await JobTranCache.IsOnlyOneApprover(r.JOB_TRAN_ID);
            var listStepAccessor = AccessorCache.CreateField<T>("LIST_STEP");
            var nowStepAccessor = AccessorCache.CreateField<T>("STEP_NOW");
            var stepIdAccessor = AccessorCache.CreateField<T>("STEP_ID");
            var tranIdAccessor = AccessorCache.CreateField<T>("JOB_TRAN_ID");
            var CheckerIdAccessor = AccessorCache.CreateField<T>("EMPLOYEE_ID_CHECK");
            var NexterIdAccessor = AccessorCache.CreateField<T>("NEXT_EMPLOYEE_ID");
            var NexterNameAccessor = AccessorCache.CreateField<T>("NEXT_EMPLOYEE_NAME");
            var ApproverIdAccessor = AccessorCache.CreateField<T>("EMPLOYEE_ID_APPROVED");
            var StepEmployeeIdAccessor = AccessorCache.CreateField<T>("STEP_EMPLOYEE_ID");
            var JtStatusIdAccessor = AccessorCache.CreateField<T>("JOB_TRAN_STATUS_ID");
            var stepIdGetter = stepIdAccessor.Get(item);

            string listStep = listStepAccessor.Get(item)?.ToString() ?? string.Empty;
            string nowStep = nowStepAccessor.Get(item)?.ToString() ?? string.Empty;
            string tranId = tranIdAccessor.Get(item)?.ToString() ?? string.Empty;
            string statusId = JtStatusIdAccessor.Get(item)?.ToString() ?? string.Empty;
            if (tranId == Dm_Job_Tran.CHECK_IN_OUT_MAP || tranId == Dm_Job_Tran.EDIT_CHECK_IN_OUT)
            {
                ApproverIdAccessor = AccessorCache.CreateField<T>("APPROVED_EMPLOYEE_ID");
            }
            if (string.IsNullOrWhiteSpace(listStep) || stepIdGetter == null)
            {
                return false;
            }
            nowStep = nowStep.Replace(" ", "");
            int stepId = stepIdGetter as int? ?? 0;

            var nSteps = JsonConvert.DeserializeObject<List<FrKey_Step>>(nowStep);
            bool IsOnlyOneApprover = AppBridge.IsOnlyOneApprover(tranId);
            bool IsCancelFromApproved = AppBridge.IsCancelFromApproved(tranId);
            var dtStep = JsonConvert.DeserializeObject<List<FrKey_Step>>(listStep);
            if (IsCancelFromApproved && statusId == "APPROVED")
            {
                /* Cho phép Cancel sau khi đã duyệt */
                var matchedStep = dtStep?.FirstOrDefault(x =>
                    string.Equals(x.STEP_EMPLOYEE_ID?.Trim(), user_employee_id?.Trim(), StringComparison.OrdinalIgnoreCase) &&
                    x.STEP_ID == stepId &&
                    (x.JOB_TRAN_STATUS_ID == "APPROVED" || x.JOB_TRAN_STATUS_ID == "CANCEL"));

                if (matchedStep != null)
                {
                    if (Item != null)
                    {
                        Item.Step_Id = matchedStep.STEP_ID;
                        Item.Step_Employee_Id = matchedStep.STEP_EMPLOYEE_ID;
                        Item.Status_Id = matchedStep.JOB_TRAN_STATUS_ID;
                    }
                    stepIdAccessor.Set(item, matchedStep.STEP_ID);
                    StepEmployeeIdAccessor.Set(item, user_employee_id);
                    if (statusId == "APPROVED")
                    {
                        ApproverIdAccessor.Set(item, user_employee_id);
                    }
                    JtStatusIdAccessor.Set(item, "CANCEL");
                    NexterIdAccessor.Set(item, Item!.Next_Employee_Id);
                    NexterNameAccessor.Set(item, AppBridge.GetEmployeeName(Item.Next_Employee_Id));
                    if (onCancel != null) onCancel.Invoke(matchedStep);
                    return true;
                }
            }
            else
            {
                if (nowStep.IndexOf(@"STEP_EMPLOYEE_ID:""" + user_employee_id + @""",") == -1 && nowStep.IndexOf(@"""STEP_EMPLOYEE_ID"":""" + user_employee_id + @""",") == -1)
                {
                    return false;
                }
                else
                {
                    /* Tìm bước duyệt hiện tại */
                    FrKey_Step? RowNow = nSteps?.FirstOrDefault(x => x.STEP_EMPLOYEE_ID == user_employee_id);
                    if (RowNow == null)
                    {
                        return false;
                    }
                    /* Bước duyệt hiện tại */
                    Item.Step_Id = RowNow.STEP_ID;
                    Item.Step_Employee_Id = RowNow.STEP_EMPLOYEE_ID;
                    Item.Status_Id = RowNow.JOB_TRAN_STATUS_ID;

                    stepIdAccessor.Set(item, Item.Step_Id);
                    StepEmployeeIdAccessor.Set(item, user_employee_id);
                    NexterIdAccessor.Set(item, Item!.Next_Employee_Id);
                    NexterNameAccessor.Set(item, AppBridge.GetEmployeeName(Item.Next_Employee_Id));
                    JtStatusIdAccessor.Set(item, "CANCEL");

                    if (onCancel != null) onCancel.Invoke(RowNow);
                    return true;
                }
            }

            return false;
        }

    }
}
