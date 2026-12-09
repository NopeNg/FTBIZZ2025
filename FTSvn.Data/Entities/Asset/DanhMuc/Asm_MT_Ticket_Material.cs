using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.Asset.DanhMuc
{
    [Table("ASM_MT_TICKET_MATERIAL")]
    public class Asm_MT_Ticket_Material
    {
        [Key] public Guid? PR_KEY { get; set; }
        public Guid? TICKET_KEY { get; set; }
        public string? ASSETS_ID { get; set; }
        public string? MATERIAL_ID { get; set; }
        public int? MATERIAL_QUANTITY { get; set; }
        public decimal? MATERIAL_UNIT_PRICE { get; set; }
        public decimal? MATERIAL_AMOUNT { get; set; }
        public string? DESCRIPTION { get; set; }
        public DateTime? CREATE_DATE { get; set; }
        public Guid? FR_KEY { get; set; }
    }
}
