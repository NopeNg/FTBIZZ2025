using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.Asset.DanhMuc
{
    [Table("ASM_DM_ASSETS_GROUP")]
    public class Asm_Dm_Assets_Group
    {
        [Key] public string? GROUP_ID { get; set; }
        public string? GROUP_NAME { get; set; }
        public string? ASSETS_TYPE_ID { get; set; }
        public bool? ACTIVE { get; set; }
        public string? USER_ID { get; set; }
        public int? NUM_DAY { get; set; }
        public string? DAY_TYPE { get; set; }
        public int? ORDER_NUMBER { get; set; }
        public string? GROUP_PARENT_ID { get; set; }
        public string? ASSETS_SUPPLIERS_ID { get; set; }
        public bool? IS_CHEMICAL { get; set; }
        public bool? IS_WH { get; set; }
        public bool? IS_FIX { get; set; }
        public decimal? EFFORT_MINUTE { get; set; }
        public string? ASSETS_ATTRIBUTE_ID { get; set; }

    }
}
