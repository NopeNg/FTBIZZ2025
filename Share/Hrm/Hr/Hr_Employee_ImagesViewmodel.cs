using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Share.Hrm.Hr
{
    public class Hr_Employee_ImagesViewmodel
    {
        public string? EMPLOYEE_ID { get; set; }

        public string? EMPLOYEE_PHOTO { get; set; }

        public string? IDENTITY_BEFORE { get; set; }

        public string? IDENTITY_AFTER { get; set; }
    }
}
