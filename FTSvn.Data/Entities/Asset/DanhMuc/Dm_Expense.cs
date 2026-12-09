using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.Asset.DanhMuc
{
    [Table("DM_EXPENSE")]
    public class Dm_Expense
    {
        [Key] public string? EXPENSE_ID { get; set; }
        public string? EXPENSE_NAME { get; set; }
        public string? EXPENSE_CLASS_ID { get; set; }
        public string? USER_ID { get; set; }
        public short? ACTIVE { get; set; }
        public short? IS_PARENT { get; set; }
        public string? ACCOUNT_ID_LIST { get; set; }
        public string? PARENT_EXPENSE_ID { get; set; }
        public string? EXPENSE_CLASS1_ID { get; set; }
    }
}