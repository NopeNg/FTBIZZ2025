using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.Incosaf
{
    [Table("INFCMS_CUSTOMER_VIEW")]
    public class Infcms_Customer_View
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }
        [Column("Branch")]
        [StringLength(3)]
        public string Branch { get; set; } = string.Empty;
        [Column("MaKH")]
        public string? MaKH { get; set; }
        [Column("Name")]
        public string? Name { get; set; }
        [Column("Address")]
        public string? Address { get; set; }
        [Column("Phone")]
        public string? Phone { get; set; }
        [Column("TaxID")]
        public string? TaxID { get; set; }
        [Column("department_Id")]
        public int? department_Id { get; set; }
    }
}
