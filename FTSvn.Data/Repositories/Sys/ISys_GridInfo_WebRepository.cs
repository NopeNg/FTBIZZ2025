using FTSvn.Data.Entities.Hrm.Hr;
using FTSvn.Data.Entities.Sys;
using Main;
using Share.Sys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTSvn.Data.Repositories.Sys
{
    public interface ISys_GridInfo_WebRepository : IRepository<Sys_GridInfo_Web>
    {
        Task<Dictionary<string, SchemaTypeModel>> GetSchemaToTable(string tablename);
    }
}
