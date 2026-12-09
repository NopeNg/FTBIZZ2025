using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTSvn.Data.Entities.Sys
{
    [Table("SYS_GRID_WEB")]
    public class Sys_GridInfo_Web
    {
        [Key] public Guid PR_KEY { get; set; }
        public string MENU_ID { get; set; } = string.Empty;
        public string GRID_NAME { get; set; } = string.Empty;
        public string DATA_TYPE { get; set; } = string.Empty;
        public string COLUMN_NAME { get; set; } = string.Empty;
        public string TITLE { get; set; } = string.Empty;
        public int WIDTH { get; set; }
        public bool VISIBLE { get; set; }
        public int VISIBLEINDEX { get; set; }
        public bool REQUIRE { get; set; }
        public bool FIXCOLUMN { get; set; }
        public bool IS_SUM { get; set; }
        public string AGGREGATE { get; set; } = string.Empty;
        public string SORT { get; set; } = string.Empty;
        public string FORMAT { get; set; } = string.Empty;
        public string EDITOR_TYPE { get; set; } = string.Empty;
        public string EDITOR { get; set; } = string.Empty;
        public bool IS_GROUP { get; set; }
        public bool IS_READONLY { get; set; }
        public int IS_SHOW_NAME { get; set; }
        public bool IS_PRIMARY_KEY { get; set; }
        public string EXPRESSION { get; set; } = string.Empty;
        public string DEFAULT_VALUE { get; set; } = string.Empty;
        public string MIN_L { get; set; } = string.Empty;
        public string MAX_L { get; set; } = string.Empty;
    }
}
