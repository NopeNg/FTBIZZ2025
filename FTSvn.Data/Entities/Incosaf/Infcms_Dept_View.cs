using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.Incosaf
{
    [Table("INFCMS_DEPT_VIEW")]
    public class Infcms_Dept_View
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }
        [Column("MaDV")]
        public string? MaDV { get; set; }
        [Column("Name")]
        public string? Name { get; set; }
        [Column("Phone")]
        public string? Phone { get; set; }
        [Column("Email")]
        public string? Email { get; set; }
    }
}
