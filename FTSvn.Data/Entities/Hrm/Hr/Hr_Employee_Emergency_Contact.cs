using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.Hrm.Hr
{
    [Table("HR_EMPLOYEE_EMERGENCY_CONTACT")]
    [Index(nameof(EMPLOYEE_ID), Name = "IX_Employee_Id")]
    public class Hr_Employee_Emergency_Contact
    {
        [Key]
        [Column("PR_KEY")]
        public Guid? PR_KEY { get; set; }

        [Column("EMPLOYEE_ID")]
        public string? EMPLOYEE_ID { get; set; }

        [Column("CONTACT_NAME")]
        public string? CONTACT_NAME { get; set; }

        [Column("RELATIONSHIP")]
        public string? RELATIONSHIP { get; set; }

        [Column("HOME_PHONE")]
        public string? HOME_PHONE { get; set; }

        [Column("WORK_PHONE")]
        public string? WORK_PHONE { get; set; }

        [Column("MOBILE_PHONE")]
        public string? MOBILE_PHONE { get; set; }

        [Column("EMAIL")]
        public string? EMAIL { get; set; }

        [Column("ADDRESS")]
        public string? ADDRESS { get; set; }

        [Column("CONTACT_DOB")]
        public DateTime? CONTACT_DOB { get; set; }

        [Column("IS_PIT_REDUCTION")]
        public short? IS_PIT_REDUCTION { get; set; }

        [Column("PROFESSION_POSITON")]
        public string? PROFESSION_POSITON { get; set; }

        [Column("WORK_PLACE")]
        public string? WORK_PLACE { get; set; }

        [Column("PARTY_MEMBER")]
        public string? PARTY_MEMBER { get; set; }

        [Column("RESIDENCE")]
        public string? RESIDENCE { get; set; }

        [Column("IS_EMERGENCY_CONTACT")]
        public short? IS_EMERGENCY_CONTACT { get; set; }

        [Column("IS_FAMILY_MEMBER")]
        public short? IS_FAMILY_MEMBER { get; set; }

        [Column("RELATIONSHIP_ID")]
        public string? RELATIONSHIP_ID { get; set; }

        [Column("CONTACT_SEX")]
        public string? CONTACT_SEX { get; set; }

        [Column("IS_DIE")]
        public short? IS_DIE { get; set; }

        [Column("YEAR_DIE")]
        public DateTime? YEAR_DIE { get; set; }

        [Column("COMMENT")]
        public string? COMMENT { get; set; }

        [Column("BC_NO")]
        public string? BC_NO { get; set; }

        [Column("BC_BOOK_NO")]
        public string? BC_BOOK_NO { get; set; }

        [Column("BC_BOOK_NATIONAL")]
        public string? BC_BOOK_NATIONAL { get; set; }

        [Column("BC_BOOK_PROVINCES")]
        public string? BC_BOOK_PROVINCES { get; set; }

        [Column("BC_BOOK_DISTRICT")]
        public string? BC_BOOK_DISTRICT { get; set; }

        [Column("BC_BOOK_COMMUNES")]
        public string? BC_BOOK_COMMUNES { get; set; }

        [Column("PERSONAL_TAXCODE_CONTACT")]
        public string? PERSONAL_TAXCODE_CONTACT { get; set; }

        [Column("IDENTITY_NO")]
        public string? IDENTITY_NO { get; set; }

        [Column("YEAR_BIRTH")]
        public int? YEAR_BIRTH { get; set; }

        [Column("IS_OVERSEA")]
        public short? IS_OVERSEA { get; set; }

        [Column("EX_NUM_A1")]
        public decimal? EX_NUM_A1 { get; set; }

        [Column("EX_NUM_A2")]
        public decimal? EX_NUM_A2 { get; set; }

        [Column("EX_NUM_A3")]
        public decimal? EX_NUM_A3 { get; set; }

        [Column("EX_TX_A1")]
        public string? EX_TX_A1 { get; set; }

        [Column("EX_TX_A2")]
        public string? EX_TX_A2 { get; set; }

        [Column("EX_TX_A3")]
        public string? EX_TX_A3 { get; set; }

        [Column("EX_DT_A1")]
        public DateTime? EX_DT_A1 { get; set; }

        [Column("EX_DT_A2")]
        public DateTime? EX_DT_A2 { get; set; }

        [Column("EX_DT_A3")]
        public DateTime? EX_DT_A3 { get; set; }
    }
}
