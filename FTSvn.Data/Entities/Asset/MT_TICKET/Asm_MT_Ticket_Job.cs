using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.Asset
{
    [Table("ASM_MT_TICKET_JOB")]
    public class Asm_MT_Ticket_Job
    {
        [Key] public Guid? PR_KEY { get; set; }
        public Guid? TICKET_KEY { get; set; }
        public string? ASSETS_ID { get; set; }
        public string? SUPPLIER_ID { get; set; }
        public string? EMPLOYEE_REPAIR_ID { get; set; }
        public string? JOB_ID { get; set; }
        public int? JOB_QUANTITY { get; set; }
        public decimal? JOB_UNIT_PRICE { get; set; }
        public decimal? JOB_AMOUNT { get; set; }
        public string? DESCRIPTION { get; set; }
        public DateTime? CREATE_DATE { get; set; }
        public bool? IS_DONE { get; set; }
        public Guid? FR_KEY { get; set; }
        public string? DESCRIPTION_DONE { get; set; }
    }
}