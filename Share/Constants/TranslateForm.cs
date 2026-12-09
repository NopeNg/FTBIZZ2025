using Share.Hrm.Leave;
using Share.Hrm.TK;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace Share.Constants
{
    public static class TranslateForm
    {
        public static Type? GetTranslateForm(string formId)
        {
            // Dùng switch biểu thức (switch expression) cho nó hiện đại và ngắn gọn
            Type? modelType = formId.ToUpper() switch
            {
                "HR_TIME_CHECKINOUT_MAP" => typeof(HrTimeCheckinoutMapModel),
                "HR_TIME_WORK_V4" => typeof(HrTimeWorkV4Model),
                "HR_EMPLOYEE_LEAVE_ABOUT" => typeof(LeaveAboutModel),
                _ => null
            };

            return modelType;
        }
    }
}
