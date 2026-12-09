using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.Incosaf
{
    [Table("INFCMS_USER_VIEW")]
    public class Infcms_User_View
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }
        [Column("Email")]
        public string? Email { get; set; }
        [Column("LockoutEnabled")]
        public bool LockoutEnabled { get; set; }
        [Column("PhoneNumber")]
        public string? PhoneNumber { get; set; }
        [Column("PhoneNumberConfirmed")]
        public bool PhoneNumberConfirmed { get; set; }
        [Column("UserName")]
        public string? UserName { get; set; }
        [Column("MaNV")]
        public string? MaNV { get; set; }
        [Column("DisplayName")]
        public string? DisplayName { get; set; }
        [Column("PositionId")]
        public int? PositionId { get; set; }
        [Column("Address")]
        public string? Address { get; set; }
        [Column("DepartmentId")]
        public int? DepartmentId { get; set; }
        [Column("Tags")]
        public string? Tags { get; set; }
    }
}