using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.Asset
{
    [Table("ASM_MT_TICKET_PLAN")]
    public class Asm_MT_Ticket_Plan
    {
        [Key] public Guid? PR_KEY { get; set; }
        public string? ASSETS_ID { get; set; }
        public string? TICKET_TYPE_ID { get; set; }
        public DateTime? TICKET_DATE { get; set; }
        public DateTime? DEADLINE_DATE { get; set; }
        public string? DESCRIPTION { get; set; }
        public string? PRIORITY { get; set; }
        public string? EMPLOYEE_ID { get; set; }
        public DateTime? CHECK_DATE { get; set; }
        public DateTime? APPROVE_DATE { get; set; }
        public DateTime? CREATE_DATE { get; set; }
        public DateTime? LAST_UPDATE_DATE { get; set; }
        public bool? ACTIVE { get; set; }
        public string? USER_ID { get; set; }
        public string? JOB_TRAN_ID { get; set; }
        public string? JOB_TRAN_STATUS_ID { get; set; }
        public string? EMPLOYEE_ID_CHECK { get; set; }
        public string? EMPLOYEE_ID_APPROVED { get; set; }
        public int? STEP_ID { get; set; }
        public string? STEP_EMPLOYEE_ID { get; set; }
        public Guid? FR_KEY_STEP { get; set; }
        public decimal? TOTAL_COST { get; set; }
        public string? LEVEL_ID { get; set; }
        public string? EMPLOYEE_CHECK { get; set; }
        public string? PR_ORGANIZATION_ID { get; set; }
    }
}