using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FTSvn.Data.Entities.Hrm.Hr
{
    [Table("HR_EMPLOYEE_STATUS")]
    [Index(nameof(EMPLOYEE_ID), Name = "IX_Employee_Id")]
    public class Hr_Employee_Status
    {
        [Key]
        [Column("PR_KEY")]
        public Guid PR_KEY { get; set; }

        [Column("EMPLOYEE_ID")]
        public string EMPLOYEE_ID { get; set; } = string.Empty;

        [Column("EMPLOYEE_STATUS_ID")]
        public string? EMPLOYEE_STATUS_ID { get; set; }

        [Column("EMPLOYEE_STATUS_DATE")]
        public DateTime? EMPLOYEE_STATUS_DATE { get; set; }

        [Column("COMMENTS")]
        public string? COMMENTS { get; set; }

        [Column("IS_CURRENT")]
        public short IS_CURRENT { get; set; }

        [Column("STATUS_DECISION_NO")]
        public string? STATUS_DECISION_NO { get; set; }

        [Column("STATUS_DECISION_DATE")]
        public DateTime? STATUS_DECISION_DATE { get; set; }

        [Column("ORGANIZATION_ID")]
        public string? ORGANIZATION_ID { get; set; }

        [Column("FILING_DATE")]
        public DateTime? FILING_DATE { get; set; }

        [Column("STATUS_EXTRA_STRING_1")]
        public string? STATUS_EXTRA_STRING_1 { get; set; }

        [Column("STATUS_EXTRA_STRING_2")]
        public string? STATUS_EXTRA_STRING_2 { get; set; }

        [Column("MODIFIED_DATE")]
        public DateTime? MODIFIED_DATE { get; set; }

        [Column("LOCAL_NETWORK")]
        public string? LOCAL_NETWORK { get; set; }

        [Column("REASON_OFF_ID")]
        public string? REASON_OFF_ID { get; set; }

        [Column("STA_TXT_A1")]
        public string? STA_TXT_A1 { get; set; }

        [Column("STA_TXT_A2")]
        public string? STA_TXT_A2 { get; set; }

        [Column("STA_TXT_A3")]
        public string? STA_TXT_A3 { get; set; }

        [Column("STA_TXT_A4")]
        public string? STA_TXT_A4 { get; set; }

        [Column("STA_TXT_A5")]
        public string? STA_TXT_A5 { get; set; }

        [Column("STA_NUM_A1")]
        public decimal STA_NUM_A1 { get; set; }

        [Column("STA_NUM_A2")]
        public decimal STA_NUM_A2 { get; set; }

        [Column("STA_NUM_A3")]
        public decimal STA_NUM_A3 { get; set; }

        [Column("STA_NUM_A4")]
        public decimal STA_NUM_A4 { get; set; }

        [Column("STA_NUM_A5")]
        public decimal STA_NUM_A5 { get; set; }

        [Column("STA_DT_A1")]
        public DateTime? STA_DT_A1 { get; set; }

        [Column("STA_DT_A2")]
        public DateTime? STA_DT_A2 { get; set; }

        [Column("STA_DT_A3")]
        public DateTime? STA_DT_A3 { get; set; }

        [Column("STA_DT_A4")]
        public DateTime? STA_DT_A4 { get; set; }

        [Column("STA_DT_A5")]
        public DateTime? STA_DT_A5 { get; set; }
    }
}
