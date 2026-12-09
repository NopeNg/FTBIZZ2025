using System.Collections.Generic;
//using FTS.Base.Classes;
//using FTS.Base.Systems;
using System.Data;
using System;

namespace Share.Constants
{
    public class Job_Tran_Status_Const
    {
        public const string DRAFT = "DRAFT";
        public const string WAITEDIT = "WAITEDIT";
        public const string WAITCANCEL = "WAITCANCEL";
        public const string SUBMIT = "SUBMIT";
        public const string WITHDRAW = "WITHDRAW";
        public const string CHECK = "CHECK";
        public const string CHECKED = "CHECKED";
        public const string CANCEL = "CANCEL";
        public const string REJECT = "REJECT";
        public const string ACCEPT = "ACCEPT";
        public const string APPROVED = "APPROVED";
        public const string FINISH = "FINISH";
        public const string MSG = "MSG";
        public const string CHECK_PALN = "CHECK_PALN";
        public const string CHECKED_PLAN = "CHECKED_PLAN";
        public const string APPROVED_PLAN = "APPROVED_PLAN";
        public const string VIEW = "VIEW";

        public const string STATUS_INVENTORY_PLAN = "PLAN";
        public const string STATUS_INVENTORY_PERFORM = "PERFORM";
        public const string PERIODIC = "PERIODIC";//KIỂM KÊ ĐỊNH KỲ
        public const string WEIRDO = "WEIRDO";//KIỂM KÊ BẤT THƯỜNG

        public const string WAIT = "WAIT";//Chờ đợi
        public const string PENDING = "PENDING";//Chờ tiếp nhận
        public const string RECEIVED = "RECEIVED";//Đã tiếp nhận
        public const string REJECTED = "REJECTED";//Đã từ chối - không tiếp nhận

        public const string ACC_ACCEPT = "ACC_ACCEPT";//Kế toán đã xác nhận
    }
}
