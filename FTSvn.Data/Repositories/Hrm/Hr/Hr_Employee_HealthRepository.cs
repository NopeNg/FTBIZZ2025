using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using Main.Dtos;
using Main.Extensions;
using Main.Utilities;
using System.Data;
using System.Data.Common;

namespace FTSvn.Data.Repositories.Hrm.Hr
{
    public class Hr_Employee_HealthRepository : Repository<Hr_Employee_Health>, IHr_Employee_HealthRepository
    {
        public Hr_Employee_HealthRepository(FTSMain ftsMain) : base(ftsMain) { }
      
        public async Task<PageView<TView>> GetHealthByUser<TView>(GridRequest request) where TView : class
        {
            if (string.IsNullOrEmpty(TableName))
                throw new Exception("TableName is not defined.");

            request.Table = TableName;

            string employeeId = request.Param.GetValue<string>("employee_id", string.Empty);

            SqlDbCommand getCommand = await request.Where<TView>(_ftsMain, (sqlCommand) =>
            {
                string wheresql = $@"
                    LEFT JOIN dbo.HR_EMPLOYEE_INFO_VIEW INFO
                        ON {request.Table}.EMPLOYEE_ID = INFO.EMPLOYEE_ID
                    WHERE 1=1 ";

                if (!string.IsNullOrWhiteSpace(employeeId))
                {
                    wheresql += $@" AND {request.Table}.EMPLOYEE_ID = @EMPLOYEE_ID ";
                    _ftsMain.DbMain.AddParameter(sqlCommand.cmd, "EMPLOYEE_ID", DbType.String, employeeId.Trim());
                }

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