using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using Main.Dtos;
using Main.Extensions;
using Main.Utilities;
using System.Data;

namespace FTSvn.Data.Repositories.Hrm.Hr
{
    public class Hr_Employee_FaultsRepository : Repository<Hr_Employee_Faults>, IHr_Employee_FaultsRepository
    {
        public Hr_Employee_FaultsRepository(FTSMain ftsMain) : base(ftsMain) { }
        public async Task<PageView<TView>> GetFaultsByUser<TView>(GridRequest request) where TView : class
        {
            if (string.IsNullOrEmpty(TableName))
                throw new Exception("TableName is not defined.");

            request.Table = TableName;

            string employeeId = request.Param.GetValue<string>("employee_id", string.Empty);

            SqlDbCommand getCommand = await request.Where<TView>(_ftsMain, (sqlCommand) =>
            {
                string wheresql = $@" WHERE TYPE_RF = @TYPE_RF";

                if (!string.IsNullOrWhiteSpace(employeeId))
                {
                    wheresql += $@" AND {request.Table}.EMPLOYEE_ID = @EMPLOYEE_ID ";
                    _ftsMain.DbMain.AddParameter(sqlCommand.cmd, "EMPLOYEE_ID", DbType.String, employeeId.Trim());
                }
                _ftsMain.DbMain.AddParameter(sqlCommand.cmd, "TYPE_RF", DbType.String, "Faults");

                sqlCommand.sqlClause = wheresql;
            });

            int totalRecord = await request.CountAsync<TView>(_ftsMain, getCommand);
            var items = await request.PagingAsync<TView>(_ftsMain, getCommand);

            return new PageView<TView>
            {
                Total = totalRecord,
                Items = items
            };
        }
    }
}