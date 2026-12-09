using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using System.Text.Json.Serialization;

namespace Share.Hrm.Hr
{
    public class Hr_Employee_EcontractModel
    {
        [JsonPropertyName("PR_KEY")]
        public Guid PR_KEY { get; set; }

        [JsonPropertyName("FR_KEY")]
        public Guid? FR_KEY { get; set; }

        [JsonPropertyName("PR_KEY_TRAN_NO")]
        public string? PR_KEY_TRAN_NO { get; set; }

        [JsonPropertyName("EMPLOYEE_ID")]
        public string? EMPLOYEE_ID { get; set; }

        [JsonPropertyName("EMPLOYEE_SIGN_TYPE_ID")]
        public string? EMPLOYEE_SIGN_TYPE_ID { get; set; }

        [JsonPropertyName("EMPLOYEE_SIGN_STATUS_ID")]
        public string? EMPLOYEE_SIGN_STATUS_ID { get; set; }

        [JsonPropertyName("EMPLOYEE_SIGN_DATE")]
        public DateTime? EMPLOYEE_SIGN_DATE { get; set; }

        [JsonPropertyName("EMPLOYEE_SIGN")]
        public string? EMPLOYEE_SIGN { get; set; }

        [JsonPropertyName("MANAGER_ID")]
        public string? MANAGER_ID { get; set; }

        [JsonPropertyName("MANAGER_SIGN_TYPE_ID")]
        public string? MANAGER_SIGN_TYPE_ID { get; set; }

        [JsonPropertyName("MANAGER_SIGN_STATUS_ID")]
        public string? MANAGER_SIGN_STATUS_ID { get; set; }

        [JsonPropertyName("MANAGER_SIGN_DATE")]
        public DateTime? MANAGER_SIGN_DATE { get; set; }

        [JsonPropertyName("MANAGER_SIGN")]
        public string? MANAGER_SIGN { get; set; }

        [JsonPropertyName("COMMENTS")]
        public string? COMMENTS { get; set; }

        [JsonPropertyName("USER_ID")]
        public string? USER_ID { get; set; }

        [JsonPropertyName("CREATED_DATE")]
        public DateTime? CREATED_DATE { get; set; }

        [JsonPropertyName("CREATED_ID")]
        public string? CREATED_ID { get; set; }

        [JsonPropertyName("FILE_CONTRACT")]
        public byte[]? FILE_CONTRACT { get; set; }

        [JsonPropertyName("MANAGER_COMMENTS")]
        public string? MANAGER_COMMENTS { get; set; }

        [JsonPropertyName("EXPIRE_VIEW_CODE")]
        public string? EXPIRE_VIEW_CODE { get; set; }

        [JsonPropertyName("EXPIRE_VIEW_DATE")]
        public DateTime? EXPIRE_VIEW_DATE { get; set; }

        [JsonPropertyName("START_DATE_CONTRACT")]
        public DateTime? START_DATE_CONTRACT { get; set; }

        [JsonPropertyName("PR_ORGANIZATION_ID")]
        public string? PR_ORGANIZATION_ID { get; set; }

        [JsonPropertyName("ECONTRACT_NO")]
        public string? ECONTRACT_NO { get; set; }

        [JsonPropertyName("NUM_PRINT")]
        public short? NUM_PRINT { get; set; }

        [JsonPropertyName("PRINT_HISTORY")]
        public string? PRINT_HISTORY { get; set; }

        [JsonPropertyName("DATA_TYPE")]
        public string? DATA_TYPE { get; set; }

        [JsonPropertyName("IS_CHECK")]
        public short? IS_CHECK { get; set; }

        [JsonPropertyName("EMAIL_SENT_COUNT")]
        public int? EMAIL_SENT_COUNT { get; set; }

        [JsonPropertyName("EMPLOYEE_CHECK_ID")]
        public string? EMPLOYEE_CHECK_ID { get; set; }

        [JsonPropertyName("CHECK_STATUS_ID")]
        public string? CHECK_STATUS_ID { get; set; }

        [JsonPropertyName("CHECK_DATE")]
        public DateTime? CHECK_DATE { get; set; }

        [JsonPropertyName("CHECK_COMMENTS")]
        public string? CHECK_COMMENTS { get; set; }

        [JsonPropertyName("ECONTRACT_SOURCE_ID")]
        public string? ECONTRACT_SOURCE_ID { get; set; }

        [JsonPropertyName("IS_INPUT_VCONTRACT")]
        public short? IS_INPUT_VCONTRACT { get; set; }

        //Join thêm

        [JsonPropertyName("CONTRACT_TYPE_ID")]
        public string? CONTRACT_TYPE_ID { get; set; }

        [JsonPropertyName("END_DATE_CONTRACT")]
        public DateTime? END_DATE_CONTRACT { get; set; }

        [JsonPropertyName("CONTRACT_NO")]
        public string? CONTRACT_NO { get; set; }

        [JsonPropertyName("POSITION_ID")]
        public string? POSITION_ID { get; set; }

        [JsonPropertyName("POSITION_NAME")]
        public string? POSITION_NAME { get; set; }

        [JsonPropertyName("EMPLOYEE_SIGN_NAME")]
        public string? EMPLOYEE_SIGN_NAME { get; set; }

        [JsonPropertyName("CONTRACT_TYPE_NAME")]
        public string? CONTRACT_TYPE_NAME { get; set; }

    }
}
