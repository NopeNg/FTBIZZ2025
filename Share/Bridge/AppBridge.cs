using Share.Hrm.Hr;
using System;
using System.Collections.Generic;
using System.Text;

namespace Share.Bridge
{
    public static class AppBridge
    {
        // 1. Phần dành cho Translate
        public static Func<string, string, string> TranslateSysFunc { get; set; } = (valId, text) => !string.IsNullOrEmpty(text) ? text : valId;
        public static Func<string, string, string, string> TranslateFunc { get; set; } = (frmId, valId, text) => !string.IsNullOrEmpty(text) ? text : valId;

        // 2. Chỗ để dành cho các loại cache tương lai sau này (Ví dụ: Config, User Info...)
        // public static Func<int, string> GetUserNameFunc { get; set; } = id => string.Empty;

        // Các hàm gọi chung để Repository xài
        public static string TranslateSys(string valId, string text) => TranslateSysFunc(valId, text);
        public static string Translate(string frmId, string valId, string text) => TranslateFunc(frmId, valId, text);

        /* JobTranCache.IsOnlyOneApprover  */
        public static Func<string, bool> IsOnlyOneApproverFunc { get; set; } = (jobtranid) => false;
        public static bool IsOnlyOneApprover(string jobtranid) => IsOnlyOneApproverFunc(jobtranid);

        /* JobTranCache.IsCancelFromApproved  */
        public static Func<string, bool> IsCancelFromApprovedFunc { get; set; } = (job_tran_id) => false;
        public static bool IsCancelFromApproved(string job_tran_id) => IsCancelFromApprovedFunc(job_tran_id);

        /* JobTranCache.IsApprovedFromCancel  */
        public static Func<string, bool> IsApprovedFromCancelFunc { get; set; } = (jobtranid) => false;
        public static bool IsApprovedFromCancel(string jobtranid) => IsApprovedFromCancelFunc(jobtranid);

        /* JobTranCache.IsUserJTBranch  */
        public static Func<string, bool> IsUserJTBranchFunc { get; set; } = (jobtranid) => false;
        public static bool IsUserJTBranch(string jobtranid) => IsUserJTBranchFunc(jobtranid);

        /* JobTranCache.IsUserJTBranch  */
        public static Func<string, string> GetEmployeeNameFunc { get; set; } = (employeeid) => string.Empty;
        public static string GetEmployeeName(string employeeid) => GetEmployeeNameFunc(employeeid);
    }
}
