using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.Asset
{
    [Table("ASM_MT_TICKET_EXPENSE")]
    public class Asm_MT_Ticket_Expense
    {
        [Key] public Guid? PR_KEY { get; set; }
        public Guid? TICKET_KEY { get; set; }
        public string? ASSETS_ID { get; set; }
        public string? EXPENSE_ID { get; set; }
        public int? EXPENSE_QUANTITY { get; set; }
        public decimal? EXPENSE_UNIT_PRICE { get; set; }
        public decimal? EXPENSE_AMOUNT { get; set; }
        public string? DESCRIPTION { get; set; }
        public DateTime? CREATE_DATE { get; set; }
        public Guid? FR_KEY { get; set; }
    }
}