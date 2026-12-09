using FTSvn.Data.Entities.Hrm.DM;
using Main;
using Main.Dtos;
using Main.Extensions;
using Main.Utilities;
using System.Data;

namespace FTSvn.Data.Repositories.Hrm.DM
{
    public class Dm_Contract_TypeRepository : Repository<Dm_Contract_Type>, IDm_Contract_TypeRepository
    {
        public Dm_Contract_TypeRepository(FTSMain ftsMain) : base(ftsMain) { }

        public async Task<PageView<TView>> GetContractTypeByUser<TView>(GridRequest request) where TView : class
        {
            request.Table = TableName;
            if (string.IsNullOrWhiteSpace(request.SortDefault))
            {
                request.SetDefaultSort($"{request.Table}.ORDER_NUMBER ASC, {request.Table}.CONTRACT_TYPE_ID");
            }


            SqlDbCommand getCommand = await request.Where<TView>(_ftsMain, (sqlCommand) =>
            {
                string wheresql = $" WHERE {request.Table}.ACTIVE = 1 ";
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