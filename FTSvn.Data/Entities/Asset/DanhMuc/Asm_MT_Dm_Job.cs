using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.Asset.DanhMuc
{
    [Table("ASM_MT_DM_JOB")]
    public class Asm_MT_Dm_Job
    {
        [Key] public string? JOB_ID { get; set; }
        public string? JOB_NAME { get; set; }
        public string? DESCRIPTION { get; set; }
        public string? JOB_GROUP_ID { get; set; }
        public string? JOB_TYPE_ID { get; set; }
        public string? JOB_VENDOR_ID { get; set; }
        public decimal? JOB_UNIT_PRICE { get; set; }
        public bool? ACTIVE { get; set; }
        public string? USER_ID { get; set; }
        public short? ORDER_NUMBER { get; set; }
        public decimal? HOURSE_FIX { get; set; }
    }
}
