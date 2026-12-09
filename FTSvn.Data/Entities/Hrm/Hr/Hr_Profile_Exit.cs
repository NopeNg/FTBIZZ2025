using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.Hrm.Hr
{
    [Table("HR_PROFILE_EXIT")]
    [Index(nameof(EMPLOYEE_ID), Name = "IX_Employee_Id")]
    
    public class Hr_Profile_Exit
    {
        [Key]
        [Column("PR_KEY")]
        public Guid? PR_KEY { get; set; }

        [Column("EMPLOYEE_ID")]
        public string? EMPLOYEE_ID { get; set; }

        [Column("DATE_START")]
        public DateTime? DATE_START { get; set; }

        [Column("NO_MONTHS")]
        public int? NO_MONTHS { get; set; }

        [Column("DATE_END")]
        public DateTime? DATE_END { get; set; }

        [Column("CONTENTS")]
        public string? CONTENTS { get; set; }

        [Column("PROFILE_EXIT_PLACE_ID")]
        public string? PROFILE_EXIT_PLACE_ID { get; set; }

        [Column("PROFILE_EXIT_PLACE_TEXT")]
        public string? PROFILE_EXIT_PLACE_TEXT { get; set; }

        [Column("EXPENSE_REGISTRY")]
        public decimal? EXPENSE_REGISTRY { get; set; }

        [Column("EXPENSE_OUT")]
        public decimal? EXPENSE_OUT { get; set; }

        [Column("CONTENTS1")]
        public string? CONTENTS1 { get; set; }

        [Column("ACTIVE")]
        public short? ACTIVE { get; set; }

        [Column("USER_ID")]
        public string? USER_ID { get; set; }

        [Column("MISSION_ID")]
        public string? MISSION_ID { get; set; }

        [Column("MISSION_PURPOSE_ID")]
        public string? MISSION_PURPOSE_ID { get; set; }

        [Column("IS_FOREIGN")]
        public short? IS_FOREIGN { get; set; }

        [Column("MISSION_PURPOSE_TEXT")]
        public string? MISSION_PURPOSE_TEXT { get; set; }

        [Column("EXPENSE_OUT_1")]
        public decimal? EXPENSE_OUT_1 { get; set; }

        [Column("DATE_BORROW_PASSPORT")]
        public DateTime? DATE_BORROW_PASSPORT { get; set; }

        [Column("DATE_PAY_PASSPORT")]
        public DateTime? DATE_PAY_PASSPORT { get; set; }

        [Column("TYPE_PASSPORT")]
        public string? TYPE_PASSPORT { get; set; }

        [Column("DATE_SUBMIT_REPORT")]
        public DateTime? DATE_SUBMIT_REPORT { get; set; }

        [Column("IS_EXPENSE_REGISTRY")]
        public short? IS_EXPENSE_REGISTRY { get; set; }

        [Column("IS_EXPENSE_OUT")]
        public short? IS_EXPENSE_OUT { get; set; }

        [Column("IS_EXPENSE_OUT_1")]
        public short? IS_EXPENSE_OUT_1 { get; set; }
    }
}
