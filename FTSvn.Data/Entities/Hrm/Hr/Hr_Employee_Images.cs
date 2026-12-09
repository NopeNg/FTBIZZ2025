using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.Hrm.Hr
{
    [Table("HR_EMPLOYEE_IMAGES")]
    public class Hr_Employee_Images
    {
        [Key]
        [Column("EMPLOYEE_ID")]
        public string EMPLOYEE_ID { get; set; } = string.Empty;

        [Column("EMPLOYEE_PHOTO")]
        public byte[]? EMPLOYEE_PHOTO { get; set; }

        [Column("IDENTITY_BEFORE")]
        public byte[]? IDENTITY_BEFORE { get; set; }

        [Column("IDENTITY_AFTER")]
        public byte[]? IDENTITY_AFTER { get; set; }
    }
}
