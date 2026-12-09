using System;
using System.Collections.Generic;
using System.Text;

namespace Share.Constants
{
    /// <summary>
    /// Thông tin đầy đủ của 1 alias.
    /// </summary>
    public sealed record TableAlias(string Alias, string Table);
    /// <summary>
    /// Đại diện cho 1 alias. Tự chuyển thành string (= Alias) khi dùng trực tiếp,
    /// gọi .Get() để lấy đầy đủ thông tin { Alias, Table }.
    /// </summary>
    public sealed class AliasRef
    {
        public string Alias { get; }
        public string Table { get; }

        public AliasRef(string alias, string table)
        {
            Alias = alias;
            Table = table;
        }

        /// <summary>Trả về đầy đủ thông tin alias { Key, Table }.</summary>
        public TableAlias Get() => new TableAlias(Alias, Table);

        // Cho phép dùng Aliases.SA_NEW như 1 string bình thường (nội suy, nối chuỗi, gán biến string...)
        public override string ToString() => Alias;
        public static implicit operator string(AliasRef aliasRef) => aliasRef.Alias;
    }
    public static class Aliases
    {
        public static readonly AliasRef MM = new("MM", "MOBILE_MENU");
        public static readonly AliasRef MMG = new("MMG", "MOBILE_MENU_GROUP");
        public static readonly AliasRef PrOrg = new("PrOrg", "DM_PR_HR_ORGANIZATION");
        public static readonly AliasRef HrOrg = new("HrOrg", "UView_PrHrOrganizationParent");
        public static readonly AliasRef DmPos = new("DmPos", "DM_POSITION");
        public static readonly AliasRef FrStep = new("FrStep", "JOB_TRAN_FRKEY_STEP");
        public static readonly AliasRef JtStatus = new("JtStatus", "JOB_TRAN_STATUS");
        
        /* HR */
        public static readonly AliasRef HR_INFO = new("HR_INFO", "HR_EMPLOYEE_INFO");
        public static readonly AliasRef HrInfo = new("HrInfo", "HR_EMPLOYEE_INFO");
        public static readonly AliasRef HrStep = new("HrStep", "HR_EMPLOYEE_INFO");
        public static readonly AliasRef HrNext = new("HrNext", "HR_EMPLOYEE_INFO");
        public static readonly AliasRef HrApprover = new("HrApprover", "HR_EMPLOYEE_INFO");
        public static readonly AliasRef DmHrLR = new("DmHrLR", "DM_HR_LEAVE_REASON");
        // CHỖ DUY NHẤT CẦN SỬA khi thêm/bớt alias mới — mỗi alias 1 dòng
        public static readonly AliasRef TK_TYPE = new("TK_TYPE", "PR_TIMEKEEPING_TYPE");
        public static readonly AliasRef SA_NEW = new("SA_NEW", "PR_EMPLOYEE_SALARY_NEW");
        public static readonly AliasRef SA_LOCK = new("SA_LOCK", "PR_EMPLOYEE_SALARY_LOCK");
        public static readonly AliasRef SAC = new("SAC", "SYS_APP_CONFIG");
        public static readonly AliasRef JtFA = new("JtFA", "JOB_TRAN_FILE_ATTACH");
        


        // thêm dòng mới ở đây khi cần alias mới
    }

    //public static class TableAliases
    //{
    //    public const string MOBILE_MENU = "MM";
    //    public const string MOBILE_MENU_GROUP = "MMG";
    //    /* HR */
    //    public const string HR_EMPLOYEE_INFO = "HR_INFO";

    //    /* PR */
    //    public const string PR_TIMEKEEPING_TYPE = "TK_TYPE";
    //    public const string PR_EMPLOYEE_SALARY_NEW = "SA_NEW";
    //    public const string PR_EMPLOYEE_SALARY_LOCK = "SA_LOCK";
    //}
}
