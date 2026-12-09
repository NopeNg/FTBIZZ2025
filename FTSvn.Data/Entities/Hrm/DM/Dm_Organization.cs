using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FTSvn.Data.Entities.Hrm.DM
{
    [Table("DM_ORGANIZATION")]
    public class Dm_Organization
    {
        [Key]
        public string? ORGANIZATION_ID { get; set; }
        public string? ORGANIZATION_NAME { get; set; }
        public string? ORGANIZATION_NAME_DISPLAY { get; set; }
        public string? PARENT_ORGANIZATION_ID { get; set; }
        public string? ORGANIZATION_TYPE { get; set; }
        public string? ADDRESS { get; set; }
        public string? CITY { get; set; }
        public string? DISTRICT { get; set; }
        public string? PHONE { get; set; }
        public string? FAX { get; set; }
        public string? EMAIL { get; set; }
        public string? TAX_FILE_NUMBER { get; set; }
        public short ACTIVE { get; set; }
        public short IS_POS { get; set; }
        public short IS_SUB_PR { get; set; }
        public string? ORGANIZATION_NAME_SHORT { get; set; }
        public string? LOGO_FILE { get; set; }
    }
}
