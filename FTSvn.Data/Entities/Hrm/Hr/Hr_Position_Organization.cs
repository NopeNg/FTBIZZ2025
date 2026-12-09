
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FTSvn.Data.Entities.Hrm.Hr
{
    [Table("HR_EMPLOYEE_POSITION")]
    public class Hr_Position_Organization
    {
        [Key] public string? PR_KEY { get; set; } 
        public string? EMPLOYEE_ID { get; set; }
        public string? PR_ORGANIZATION_ID { get; set; }
        public string? EMPLOYEE_LEVEL_ID { get; set; }
        public string? POSITION_ID { get; set; }
        public string? LINE_MANAGER_ID { get; set; }
        public DateTime? START_DATE { get; set; }
        public DateTime? END_DATE { get; set; }
        public string? COMMENTS { get; set; }
        public short? IS_CURRENT { get; set; }
        public string? POS_DECISION_NO { get; set; }
        public DateTime? POS_DECISION_DATE { get; set; }
        public string? DESC_OF_WORK { get; set; }
        public string? CAREER_ID { get; set; }
        public string? ORGANIZATION_ID { get; set; }
        public string? POS_DECISION_CONCURRENT_NO { get; set; }
        public DateTime? POS_DECISION_DATE_CONCURRENT { get; set; }
        public string? POS_DECISION_DISMISS_NO { get; set; }
        public DateTime? POS_DECISION_DATE_DISMISS { get; set; }
        public string? EXTRA_STRING_1 { get; set; }
        public string? EXTRA_STRING_2 { get; set; }
        public string? EXTRA_STRING_3 { get; set; }
        public string? EXTRA_STRING_4 { get; set; }
        public string? EXTRA_STRING_5 { get; set; }
        public string? REASON_ID { get; set; }
        public DateTime? MODIFIED_DATE { get; set; }
        public string? LOCAL_NETWORK { get; set; }
        public string? COMMUNES_ID { get; set; }
        public string? DISTRICT_ID { get; set; }
        public string? PROVINCE_ID { get; set; }
        public string? JOB_DESCRIPTION { get; set; }
        public string? FACTORY_ID { get; set; }
        public string? WORKPOSITION_ID { get; set; }
        public string? COMPANY_ID { get; set; }
        public string? WORKPLACE_ID { get; set; }
        public DateTime? DT_DESCRIPTION_01 { get; set; }
        public DateTime? DT_DESCRIPTION_02 { get; set; }
        public DateTime? DT_DESCRIPTION_03 { get; set; }
        public string? TXT_DESCRIPTION_01 { get; set; }
        public string? TXT_DESCRIPTION_02 { get; set; }
        public string? TXT_DESCRIPTION_03 { get; set; }
        public decimal? NM_DESCRIPTION_01 { get; set; }
        public decimal? NM_DESCRIPTION_02 { get; set; }
        public decimal? NM_DESCRIPTION_03 { get; set; }
        public short? IS_DIAGRAM { get; set; }

    }
}
