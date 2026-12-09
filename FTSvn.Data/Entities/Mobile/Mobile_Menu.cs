using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.Mobile
{
    [Table("MOBILE_MENU")]
    public class Mobile_Menu
    {
        [Key]public string? MENU_ID { get; set; }
        public string? MENU_CODE { get; set; }
        public string? MENU_TITLE { get; set; }
        public string? MENU_ICON { get; set; }
        public string? MENU_COLOR { get; set; }
        public string? DEEP_LINK { get; set; }
        public string? GROUP_ID { get; set; }
        public string? PROJECT_ID { get; set; }
        public string? MODULE_ID { get; set; }
        public string? MENU_TYPE { get; set; }
        public int MENU_ORDER { get; set; }
        public bool ACTIVE { get; set; }
    }
}
