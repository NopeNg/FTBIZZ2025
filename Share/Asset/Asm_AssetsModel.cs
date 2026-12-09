using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace Share.Asset
{
    public class Asm_AssetsModel
    {
        [Key]
        [JsonPropertyName("ASSETS_ID")] public string? ASSETS_ID { get; set; }
        [JsonPropertyName("ASSETS_CARD")] public string? ASSETS_CARD { get; set; }
        [JsonPropertyName("ASSETS_NAME")] public string? ASSETS_NAME { get; set; }
        [JsonPropertyName("ASSETS_SOURCES_ID")] public string? ASSETS_SOURCES_ID { get; set; }
        [JsonPropertyName("ASSETS_STATUS_ID")] public string? ASSETS_STATUS_ID { get; set; }
        [JsonPropertyName("ASSETS_TYPE_ID")] public string? ASSETS_TYPE_ID { get; set; }
        [JsonPropertyName("ASSETS_GROUP_ID")] public string? ASSETS_GROUP_ID { get; set; }
        [JsonPropertyName("ASSETS_CLASS_ID")] public string? ASSETS_CLASS_ID { get; set; }
        [JsonPropertyName("CONSTRUSTION_LEVEL")] public string? CONSTRUSTION_LEVEL { get; set; }
        [JsonPropertyName("ASSETS_NUM")] public int? ASSETS_NUM { get; set; }
        [JsonPropertyName("UNIT_ID")] public string? UNIT_ID { get; set; }
        [JsonPropertyName("SERI_NUMBER")] public string? SERI_NUMBER { get; set; }
        [JsonPropertyName("MODEL")] public string? MODEL { get; set; }
        [JsonPropertyName("ASSETS_BRAND_ID")] public string? ASSETS_BRAND_ID { get; set; }
        [JsonPropertyName("PRODUCTION_COUNTRY_ID")] public string? PRODUCTION_COUNTRY_ID { get; set; }
        [JsonPropertyName("PRODUCTION_YEAR")] public int? PRODUCTION_YEAR { get; set; }
        [JsonPropertyName("ASSETS_VENDOR_ID")] public string? ASSETS_VENDOR_ID { get; set; }
        [JsonPropertyName("SPECIFICATION")] public string? SPECIFICATION { get; set; }
        [JsonPropertyName("ASSETS_LENGTH")] public decimal? ASSETS_LENGTH { get; set; }
        [JsonPropertyName("ASSETS_WIDTH")] public decimal? ASSETS_WIDTH { get; set; }
        [JsonPropertyName("ASSETS_HEIGHT")] public decimal? ASSETS_HEIGHT { get; set; }
        [JsonPropertyName("ASSETS_WEIGHT")] public decimal? ASSETS_WEIGHT { get; set; }
        [JsonPropertyName("ASSETS_VOLUME")] public decimal? ASSETS_VOLUME { get; set; }
        [JsonPropertyName("ASSETS_AREA")] public decimal? ASSETS_AREA { get; set; }
        [JsonPropertyName("ASSETS_DIAMETER")] public decimal? ASSETS_DIAMETER { get; set; }
        [JsonPropertyName("ASSETS_IMG")] public string? ASSETS_IMG { get; set; }
        [JsonPropertyName("PARENT_ASSETS_ID")] public string? PARENT_ASSETS_ID { get; set; }
        [JsonPropertyName("START_DATE_USED")] public DateTime? START_DATE_USED { get; set; }
        [JsonPropertyName("END_DATE_USED")] public DateTime? END_DATE_USED { get; set; }
        [JsonPropertyName("WARRANTY_MONTH")] public int? WARRANTY_MONTH { get; set; }
        [JsonPropertyName("END_DATE_WARRANTY")] public DateTime? END_DATE_WARRANTY { get; set; }
        [JsonPropertyName("INVOICE_NUMBER")] public string? INVOICE_NUMBER { get; set; }
        [JsonPropertyName("PURCHASE_ID")] public string? PURCHASE_ID { get; set; }
        [JsonPropertyName("ASSET_AMOUNT")] public decimal? ASSET_AMOUNT { get; set; }
        [JsonPropertyName("TAX_RATE")] public decimal? TAX_RATE { get; set; }
        [JsonPropertyName("FEE_AMOUNT")] public decimal? FEE_AMOUNT { get; set; }
        [JsonPropertyName("TAX_AMOUNT")] public decimal? TAX_AMOUNT { get; set; }
        [JsonPropertyName("VALUE_ORIGINAL")] public decimal? VALUE_ORIGINAL { get; set; }
        [JsonPropertyName("DEPRECIATION_METHOD_ID")] public string? DEPRECIATION_METHOD_ID { get; set; }
        [JsonPropertyName("DEPRECIATION_METHOD_NUM_DAY")] public int? DEPRECIATION_METHOD_NUM_DAY { get; set; }
        [JsonPropertyName("DEPRECIATION_RATE")] public decimal? DEPRECIATION_RATE { get; set; }
        [JsonPropertyName("DEPRECIATION_VALUE_MONTH")] public decimal? DEPRECIATION_VALUE_MONTH { get; set; }
        [JsonPropertyName("DEPRECIATION_VALUE_PREVIOUS")] public decimal? DEPRECIATION_VALUE_PREVIOUS { get; set; }
        [JsonPropertyName("REMAIN_VALUE_ORIG")] public decimal? REMAIN_VALUE_ORIG { get; set; }
        [JsonPropertyName("END_DATE_DEPRECIATION")] public DateTime? END_DATE_DEPRECIATION { get; set; }
        [JsonPropertyName("IS_INVENTORY")] public int? IS_INVENTORY { get; set; }
        [JsonPropertyName("IS_MAINTENANCE")] public int? IS_MAINTENANCE { get; set; }
        [JsonPropertyName("IS_CHECK_DAILY")] public int? IS_CHECK_DAILY { get; set; }
        [JsonPropertyName("IS_SOFTWARE")] public int? IS_SOFTWARE { get; set; }
        [JsonPropertyName("ASSETS_USAGE")] public string? ASSETS_USAGE { get; set; }
        [JsonPropertyName("AS_TX_1")] public string? AS_TX_1 { get; set; }
        [JsonPropertyName("AS_TX_2")] public string? AS_TX_2 { get; set; }
        [JsonPropertyName("AS_TX_3")] public string? AS_TX_3 { get; set; }
        [JsonPropertyName("AS_TX_4")] public string? AS_TX_4 { get; set; }
        [JsonPropertyName("AS_TX_5")] public string? AS_TX_5 { get; set; }
        [JsonPropertyName("AS_NUM_1")] public decimal? AS_NUM_1 { get; set; }
        [JsonPropertyName("AS_NUM_2")] public decimal? AS_NUM_2 { get; set; }
        [JsonPropertyName("AS_NUM_3")] public decimal? AS_NUM_3 { get; set; }
        [JsonPropertyName("AS_NUM_4")] public decimal? AS_NUM_4 { get; set; }
        [JsonPropertyName("AS_NUM_5")] public decimal? AS_NUM_5 { get; set; }
        [JsonPropertyName("AS_DATE_1")] public DateTime? AS_DATE_1 { get; set; }
        [JsonPropertyName("AS_DATE_2")] public DateTime? AS_DATE_2 { get; set; }
        [JsonPropertyName("AS_DATE_3")] public DateTime? AS_DATE_3 { get; set; }
        [JsonPropertyName("ASSETS_ACCOUNTING_ID")] public string? ASSETS_ACCOUNTING_ID { get; set; }
        [JsonPropertyName("ORGANIZATION_ID")] public string? ORGANIZATION_ID { get; set; }
        [JsonPropertyName("EMPLOYEE_ID")] public string? EMPLOYEE_ID { get; set; }
        [JsonPropertyName("EMPLOYEE_ID_MANAGER")] public string? EMPLOYEE_ID_MANAGER { get; set; }
        [JsonPropertyName("ACTIVE")] public int? ACTIVE { get; set; }
        [JsonPropertyName("DATE_CREATED")] public DateTime? DATE_CREATED { get; set; }
        [JsonPropertyName("DATE_LAST_UPDATED")] public DateTime? DATE_LAST_UPDATED { get; set; }
        [JsonPropertyName("USER_ID")] public string? USER_ID { get; set; }
        [JsonPropertyName("PR_ORGANIZATION_ID")] public string? PR_ORGANIZATION_ID { get; set; }
        [JsonPropertyName("WORKING_STATUS")] public string? WORKING_STATUS { get; set; }
        [JsonPropertyName("ASSETS_ATTRIBUTE_ID")] public string? ASSETS_ATTRIBUTE_ID { get; set; }
        [JsonPropertyName("ASSETS_MANUFACTURER_ID")] public string? ASSETS_MANUFACTURER_ID { get; set; }
        [JsonPropertyName("IS_MONITORING")] public bool? IS_MONITORING { get; set; }
        [JsonPropertyName("MONITORING_DEVICE_METHOD")] public string? MONITORING_DEVICE_METHOD { get; set; }
        [JsonPropertyName("PR_ORGANIZATION_NAME")] public string? PR_ORGANIZATION_NAME { get; set; }
        [JsonPropertyName("BLOCK_NAME")] public string? BLOCK_NAME { get; set; }
        [JsonPropertyName("ASSETS_STATUS_NAME")] public string? ASSETS_STATUS_NAME { get; set; }
        [JsonPropertyName("GROUP_NAME")] public string? GROUP_NAME { get; set; }
        [JsonPropertyName("EMPLOYEE_NAME_MANAGER")] public string? EMPLOYEE_NAME_MANAGER { get; set; }
    }
}
