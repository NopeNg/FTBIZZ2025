using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace Share.Asset.MT_Ticket
{
    public class Asm_MT_TicketModel
    {
        [Key]
        [JsonPropertyName("PR_KEY")] public Guid? PR_KEY { get; set; }
        [JsonPropertyName("ASSETS_ID")] public string? ASSETS_ID { get; set; }
        [JsonPropertyName("ASSETS_NAME")] public string? ASSETS_NAME { get; set; }
        [JsonPropertyName("JOB_TRAN_STATUS_ID")] public string? JOB_TRAN_STATUS_ID { get; set; }
        [JsonPropertyName("EMPLOYEE_ID_CHECK")] public string? EMPLOYEE_ID_CHECK { get; set; }
        [JsonPropertyName("EMPLOYEE_NAME_CHECK")] public string? EMPLOYEE_NAME_CHECK { get; set; }
        [JsonPropertyName("EMPLOYEE_ID")] public string? EMPLOYEE_ID { get; set; }
        [JsonPropertyName("EMPLOYEE_NAME")] public string? EMPLOYEE_NAME { get; set; }
        [JsonPropertyName("EMPLOYEE_ID_APPROVED")] public string? EMPLOYEE_ID_APPROVED { get; set; }
        [JsonPropertyName("EMPLOYEE_NAME_APPROVED")] public string? EMPLOYEE_NAME_APPROVED { get; set; }
        [JsonPropertyName("EMPLOYEE_RESPONSIBLE_ID")] public string? EMPLOYEE_RESPONSIBLE_ID { get; set; }
        [JsonPropertyName("EMPLOYEE_RESPONSIBLE_NAME")] public string? EMPLOYEE_RESPONSIBLE_NAME { get; set; }
        [JsonPropertyName("CREATE_DATE")] public DateTime? CREATE_DATE { get; set; }
        [JsonPropertyName("START_PROCESS_DATE")] public DateTime? START_PROCESS_DATE { get; set; }
        [JsonPropertyName("COMPLETE_DATE")] public DateTime? COMPLETE_DATE { get; set; }
        [JsonPropertyName("PROCESS_NOTE")] public string? PROCESS_NOTE { get; set; }
        [JsonPropertyName("DESCRIPTION")] public string? DESCRIPTION { get; set; }
        [JsonPropertyName("TICKET_STATUS_ID")] public string? TICKET_STATUS_ID { get; set; }
        [JsonPropertyName("BEFORE_IMG")] public string? BEFORE_IMG { get; set; }
        [JsonPropertyName("AFTER_IMG")] public string? AFTER_IMG { get; set; }
        [JsonPropertyName("TICKET_TYPE_ID")] public string? TICKET_TYPE_ID { get; set; }
        [JsonPropertyName("EFFORT_HOUR")] public decimal? EFFORT_HOUR { get; set; }
        [JsonPropertyName("TICKET_DATE")] public DateTime? TICKET_DATE { get; set; }
    }
}
