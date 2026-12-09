using System;
using System.Collections.Generic;
using System.Text;

namespace Share.Fms
{
    public static class FmsOptions
    {
        public static string RootFolder { get; set; } = "App_Data";
        public static string DocumentFolder { get; set; } = "Document";
    }
    public static class FmsModules
    {
        public static string payslip { get; set; } = "payslip";
    }
}
