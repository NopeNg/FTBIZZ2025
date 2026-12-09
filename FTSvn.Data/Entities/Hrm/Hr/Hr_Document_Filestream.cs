using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.Hrm.Hr
{
    [Table("HR_DOCUMENT_FILESTREAM")]
    public class Hr_Document_Filestream
    {
        [Key] public Guid PR_KEY { get; set; } = Guid.CreateVersion7();
        public Guid FR_KEY { get; set; } = Guid.Empty;
        public string DOCUMENT_TYPE_ID { get; set; } = string.Empty;
        public string DOCUMENT_ID { get; set; } = string.Empty;
        public DateTime DATE_CREATE { get; set; } = DateTime.Now;
        public DateTime DATE_MODIFI { get; set; } = DateTime.Now;
        public string EMPLOYEE_ID { get; set; } = string.Empty;
        public string DOCUMENT_NAME { get; set; } = string.Empty;
        public int SYSTEM_NUMBER { get; set; }
        public object? SYSTEM_FILE { get; set; }
        public string FILE_TYPE { get; set; } = string.Empty;
        public string USER_ID { get; set; } = string.Empty;
        public short ACTIVE { get; set; } = 1;
        public string NAME_FILE { get; set; } = string.Empty;
        public string TBL_NAME { get; set; } = string.Empty;
        public string PR_ORGANIZATION_ID { get; set; } = string.Empty;
        public string DATE_DOCUMENT { get; set; } = string.Empty;
        public string DATE_NOTE { get; set; } = string.Empty;
        public string COMMENT { get; set; } = string.Empty;
        public string COMMENT_EX1 { get; set; } = string.Empty;
        public string COMMENT_EX2 { get; set; } = string.Empty;
        public string COMMENT_EX3 { get; set; } = string.Empty;
        public string NAME_FILE_FTP { get; set; } = string.Empty;

    }
}
