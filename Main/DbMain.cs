/*
 * Date Created: 27/11/2025
 * Created By: bao.nguyen
 * Email: bao.nguyen@ftsvn.com
 */
using Microsoft.Extensions.Configuration;
using System.Data.Common;
using System.Data;
using System.Reflection;
using Microsoft.Data.SqlClient;

namespace Main
{
    public class DbMain : DbMainBase
    {
        public string connectionString = string.Empty;
        public DbMain(IConfiguration configuration) : base(configuration, "DbMain")
        {
            connectionString = _connectionString;
        }
    }
}
