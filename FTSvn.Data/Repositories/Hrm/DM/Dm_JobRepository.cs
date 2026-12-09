using FTSvn.Data.Entities.Hrm.DM;
using Main;
using Main.Dtos;
using Main.Utilities;
using Main.Extensions;
using Share.Hrm.DM;
using System.Data;

namespace FTSvn.Data.Repositories.Hrm.DM
{
        public class Dm_JobRepository : Repository<Dm_Job>, IDm_JobRepository
        {
            public Dm_JobRepository(FTSMain ftsMain) : base(ftsMain) { }
        public async Task<PageView<TView>> GetJobsPagingAsync<TView>(GridRequest request) where TView : class
        {
            request.Table = "DM_JOB";
            string filterlike = request.Param.GetValue<string>("FilterLike", string.Empty);
            SqlDbCommand getCommand = await request.Where<TView>(_ftsMain, (sqlCommand) =>
            {
                string wheresql = " WHERE ACTIVE = 1 ";
                if (!string.IsNullOrWhiteSpace(filterlike))
                {
                    wheresql += $" AND {request.Table}.JOB_NAME LIKE '%' + @JOB_NAME + '%' ";
                    _ftsMain.DbMain.AddParameter(sqlCommand.cmd, "LIKE_JOB_NAME", DbType.String, $"%{filterlike}%");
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

