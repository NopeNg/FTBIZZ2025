using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.Asset
{
    [Table("ASM_ASSETS")]
    public class Asm_Assets
    {
        [Key] public string? ASSETS_ID { get; set; }
        public string? ASSETS_CARD { get; set; }
        public string? ASSETS_NAME { get; set; }
        public string? ASSETS_SOURCES_ID { get; set; }
        public string? ASSETS_STATUS_ID { get; set; }
        public string? ASSETS_TYPE_ID { get; set; }
        public string? ASSETS_GROUP_ID { get; set; }
        public string? ASSETS_CLASS_ID { get; set; }
        public string? CONSTRUSTION_LEVEL { get; set; }
        public int? ASSETS_NUM { get; set; }
        public string? UNIT_ID { get; set; }
        public string? SERI_NUMBER { get; set; }
        public string? MODEL { get; set; }
        public string? ASSETS_BRAND_ID { get; set; }
        public string? PRODUCTION_COUNTRY_ID { get; set; }
        public int? PRODUCTION_YEAR { get; set; }
        public string? ASSETS_VENDOR_ID { get; set; }
        public string? SPECIFICATION { get; set; }
        public decimal? ASSETS_LENGTH { get; set; }
        public decimal? ASSETS_WIDTH { get; set; }
        public decimal? ASSETS_HEIGHT { get; set; }
        public decimal? ASSETS_WEIGHT { get; set; }
        public decimal? ASSETS_VOLUME { get; set; }
        public decimal? ASSETS_AREA { get; set; }
        public decimal? ASSETS_DIAMETER { get; set; }
        public string? ASSETS_IMG { get; set; }
        public string? PARENT_ASSETS_ID { get; set; }
        public DateTime? START_DATE_USED { get; set; }
        public DateTime? END_DATE_USED { get; set; }
        public int? WARRANTY_MONTH { get; set; }
        public DateTime? END_DATE_WARRANTY { get; set; }
        public string? INVOICE_NUMBER { get; set; }
        public string? PURCHASE_ID { get; set; }
        public decimal? ASSET_AMOUNT { get; set; }
        public decimal? TAX_RATE { get; set; }
        public decimal? FEE_AMOUNT { get; set; }
        public decimal? TAX_AMOUNT { get; set; }
        public decimal? VALUE_ORIGINAL { get; set; }
        public string? DEPRECIATION_METHOD_ID { get; set; }
        public int? DEPRECIATION_METHOD_NUM_DAY { get; set; }
        public decimal? DEPRECIATION_RATE { get; set; }
        public decimal? DEPRECIATION_VALUE_MONTH { get; set; }
        public decimal? DEPRECIATION_VALUE_PREVIOUS { get; set; }
        public decimal? REMAIN_VALUE_ORIG { get; set; }
        public DateTime? END_DATE_DEPRECIATION { get; set; }
        public int? IS_INVENTORY { get; set; }
        public int? IS_MAINTENANCE { get; set; }
        public int? IS_CHECK_DAILY { get; set; }
        public int? IS_SOFTWARE { get; set; }
        public string? ASSETS_USAGE { get; set; }
        public string? AS_TX_1 { get; set; }
        public string? AS_TX_2 { get; set; }
        public string? AS_TX_3 { get; set; }
        public string? AS_TX_4 { get; set; }
        public string? AS_TX_5 { get; set; }
        public decimal? AS_NUM_1 { get; set; }
        public decimal? AS_NUM_2 { get; set; }
        public decimal? AS_NUM_3 { get; set; }
        public decimal? AS_NUM_4 { get; set; }
        public decimal? AS_NUM_5 { get; set; }
        public DateTime? AS_DATE_1 { get; set; }
        public DateTime? AS_DATE_2 { get; set; }
        public DateTime? AS_DATE_3 { get; set; }
        public string? ASSETS_ACCOUNTING_ID { get; set; }
        public string? ORGANIZATION_ID { get; set; }
        public string? EMPLOYEE_ID { get; set; }
        public string? EMPLOYEE_ID_MANAGER { get; set; }
        public bool? ACTIVE { get; set; }
        public DateTime? DATE_CREATED { get; set; }
        public DateTime? DATE_LAST_UPDATED { get; set; }
        public string? USER_ID { get; set; }
        public string? PR_ORGANIZATION_ID { get; set; }
        public string? WORKING_STATUS { get; set; }
        public string? ASSETS_ATTRIBUTE_ID { get; set; }
        public string? ASSETS_MANUFACTURER_ID { get; set; }
        public bool? IS_MONITORING { get; set; }
        public string? MONITORING_DEVICE_METHOD { get; set; }
    }
}
