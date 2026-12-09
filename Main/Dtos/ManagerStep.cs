using System;
using System.Collections.Generic;
using System.Text;

namespace Main.Dtos
{
    public class ManagerStep
    {
        public Guid FrKeyStep { get; set; }
        public string employeeIdCheck { get; set; } = string.Empty;
        public string employeeNameCheck { get; set; } = string.Empty;
        public string employeeIdApproved { get; set; } = string.Empty;
        public string employeeNameApproved { get; set; } = string.Empty;
        public string nextEmployeeId { get; set; } = string.Empty;
        public string nextEmployeeName { get; set; } = string.Empty;
        public string listView { get; set; } = string.Empty;
        public string listStep { get; set; } = string.Empty;
    }
}
