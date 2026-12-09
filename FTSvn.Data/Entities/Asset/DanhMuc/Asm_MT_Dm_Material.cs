using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.Asset.DanhMuc
{

    [Table("ASM_MT_DM_MATERIAL")]
    public class Asm_MT_Dm_Material
    {
        [Key] public string? MATERIAL_ID { get; set; }
        public string? MATERIAL_NAME { get; set; }
        public string? DESCRIPTION { get; set; }
        public string? MATERIAL_GROUP_ID { get; set; }
        public string? MATERIAL_TYPE_ID { get; set; }
        public string? SPECIFICATION { get; set; }
        public decimal? MATERIAL_LENGTH { get; set; }
        public decimal? MATERIAL_WIDTH { get; set; }
        public decimal? MATERIAL_HEIGHT { get; set; }
        public decimal? MATERIAL_WEIGHT { get; set; }
        public decimal? MATERIAL_VOLUME { get; set; }
        public decimal? MATERIAL_AREA { get; set; }
        public string? MATERIAL_IMG { get; set; }
        public string? MATERIAL_BRAND_ID { get; set; }
        public string? PRODUCTION_COUNTRY_ID { get; set; }
        public short? PRODUCTION_YEAR { get; set; }
        public string? MATERIAL_VENDOR_ID { get; set; }
        public decimal? MATERIAL_UNIT_PRICE { get; set; }
        public string? MAT_TX_1 { get; set; }
        public string? MAT_TX_2 { get; set; }
        public string? MAT_TX_3 { get; set; }
        public string? MAT_TX_4 { get; set; }
        public string? MAT_TX_5 { get; set; }
        public decimal? MAT_NUM_1 { get; set; }
        public decimal? MAT_NUM_2 { get; set; }
        public decimal? MAT_NUM_3 { get; set; }
        public decimal? MAT_NUM_4 { get; set; }
        public decimal? MAT_NUM_5 { get; set; }
        public DateTime? MAT_DATE_1 { get; set; }
        public DateTime? MAT_DATE_2 { get; set; }
        public DateTime? MAT_DATE_3 { get; set; }
        public bool? ACTIVE { get; set; }
        public string? USER_ID { get; set; }
        public short? ORDER_NUMBER { get; set; }
        public string? REQUEST_PURCHASE { get; set; }
        public string? RESPONSE_PURCHASE { get; set; }
        public bool? IS_SP { get; set; }
        public bool? IS_EXIST { get; set; }
    }
}
