using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.Incosaf
{
    [Table("AS_ASSET_RQ_DETAIL")]
    public class As_Asset_Rq_Detail
    {
        [Key]
        public Guid PR_KEY { get; set; }
        public Guid FR_KEY { get; set; }
        public string? ASSET_ID { get; set; }
        public string? UNIT_ID { get; set; }
        public decimal QTY_NUM { get; set; }
        public decimal UNIT_PRICE { get; set; }
        public string? COMMENTS { get; set; }
        public DateTime START_DATE_RQ { get; set; }
        public DateTime END_DATE_RQ { get; set; }
        public DateTime START_DATE_REAL { get; set; }
        public DateTime END_DATE_REAL { get; set; }
        public string? JOB_ID { get; set; }
        public string? STATUS_ASSETS { get; set; }
    }
}
