using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using Main.Dtos;
using Main.Extensions;
using Main.Utilities;
using System.Data;

namespace FTSvn.Data.Repositories.Hrm.Hr
{
    public class Hrm_Job_Desc_Position_LevelRepository : Repository<Hrm_Job_Desc_Position_Level>, IHrm_Job_Desc_Position_LevelRepository
    {
        public Hrm_Job_Desc_Position_LevelRepository(FTSMain ftsMain) : base(ftsMain) { }

        public async Task<PageView<TView>> GetJobDescByUser<TView>(GridRequest request) where TView : class
        {
            if (string.IsNullOrEmpty(TableName))
                throw new Exception("TableName is not defined.");

            request.Table = TableName;

            string positionId = request.Param.GetValue<string>("position_id", string.Empty);
            string employeeLevelId = request.Param.GetValue<string>("employee_level_id", string.Empty);

            SqlDbCommand getCommand = await request.Where<TView>(_ftsMain, (sqlCommand) =>
            {
                string wheresql = $@" WHERE 1 = 1";

                if (!string.IsNullOrWhiteSpace(positionId))
                {
                    wheresql += $@" AND {request.Table}.POSITION_ID = @POSITION_ID ";
                    _ftsMain.DbMain.AddParameter(sqlCommand.cmd, "POSITION_ID", DbType.String, positionId.Trim());
                }

                if (!string.IsNullOrWhiteSpace(employeeLevelId))
                {
                    wheresql += $@" AND {request.Table}.EMPLOYEE_LEVEL_ID = @EMPLOYEE_LEVEL_ID ";
                    _ftsMain.DbMain.AddParameter(sqlCommand.cmd, "EMPLOYEE_LEVEL_ID", DbType.String, employeeLevelId.Trim());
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
