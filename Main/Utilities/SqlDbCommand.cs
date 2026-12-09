using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace Main.Utilities
{
    public class SqlDbCommand
    {
        public string sqlClause { get; set; } = string.Empty;
        public DbCommand cmd { get; set; } = null!;
    }
}
