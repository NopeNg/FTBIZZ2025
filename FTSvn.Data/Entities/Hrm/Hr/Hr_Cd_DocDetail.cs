using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FTSvn.Data.Entities.Hrm.Hr
{
    [Table("HR_CANDIDATES_DOCUMENT_DETAIL")]

    public class Hr_Cd_DocDetail
    {
        [Key]
        [Column("PR_KEY")]
        public Guid? PR_KEY { get; set; }

        [Column("CANDIDATES_ID")]
        public string CANDIDATES_ID { get; set; } = string.Empty;

        [Column("EMPLOYEE_ID")]
        public string EMPLOYEE_ID { get; set; } = string.Empty;

        [Column("DOCUMENT_ID")]
        public string DOCUMENT_ID { get; set; } = string.Empty;

        [Column("PROFILE")]
        public string PROFILE { get; set; } = string.Empty;

        [Column("PROFILE_REQUIRE")]
        public int PROFILE_REQUIRE { get; set; }

        [Column("PROFILE_HAND_IN")]
        public int PROFILE_HAND_IN { get; set; }

        [Column("IS_COMPLETE")]
        public short IS_COMPLETE { get; set; }

        [Column("COMMENTS")]
        public string COMMENTS { get; set; } = string.Empty;

        [Column("STT")]
        public int STT { get; set; }

        [Column("ATTACH")]
        public string ATTACH { get; set; } = string.Empty;

        [Column("STATUS_ROWS")]
        public short STATUS_ROWS { get; set; }
    }
}