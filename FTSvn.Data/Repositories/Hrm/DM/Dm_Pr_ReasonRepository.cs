using FTSvn.Data.Entities.Hrm.DM;
using Main;
using Main.Dtos;
using Main.Extensions;
using Main.Utilities;
using System.Data;

namespace FTSvn.Data.Repositories.Hrm.DM
{
    public class Dm_Pr_ReasonRepository : Repository<Dm_Pr_Reason>, IDm_Pr_ReasonRepository
    {
        public Dm_Pr_ReasonRepository(FTSMain ftsMain) : base(ftsMain) { }

        public async Task<PageView<TView>> GetReasonByUser<TView>(GridRequest request) where TView : class
        {
            request.Table = TableName;
            if (string.IsNullOrWhiteSpace(request.SortDefault))
            {
                request.SetDefaultSort($"{request.Table}.REASON_NAME ASC, {request.Table}.REASON_ID");
            }

            SqlDbCommand getCommand = await request.Where<TView>(_ftsMain, (sqlCommand) =>
            {
                string wheresql = " WHERE 1=1 ";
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