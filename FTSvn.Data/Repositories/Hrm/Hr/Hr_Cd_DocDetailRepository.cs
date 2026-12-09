using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using Main.Dtos;
using Main.Extensions;
using Main.Utilities;
using System.Data;
using System.Data.Common;

namespace FTSvn.Data.Repositories.Hrm.Hr
{
    public class Hr_Cd_DocDetailRepository : Repository<Hr_Cd_DocDetail>, IHr_Cd_DocDetailRepository
    {
        public Hr_Cd_DocDetailRepository(FTSMain ftsMain) : base(ftsMain) { }

        public async Task<PageView<TView>> GetDocDetailByUser<TView>(GridRequest request) where TView : class
        {
            if (string.IsNullOrEmpty(TableName))
                throw new Exception("TableName is not defined.");

            request.Table = TableName;
            string employeeId = request.Param.GetValue<string>("employee_id", string.Empty);

            if (string.IsNullOrWhiteSpace(employeeId))
                throw new Exception("MSG_EMPLOYEE_ID");

            string sql = $@"
                SELECT
                    ROW_NUMBER() OVER (ORDER BY DOCUMENT_ID) AS STT,
                    *,
                    '' ATTACH,
                    CAST(0 as smallint) STATUS_ROWS
                FROM {request.Table}
                WHERE 1 = 1 ";

            bool hasEmployeeId = !string.IsNullOrWhiteSpace(employeeId);
            if (hasEmployeeId)
            {
                sql += $@" AND {request.Table}.EMPLOYEE_ID = @EMPLOYEE_ID ";
            }

            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            if (hasEmployeeId)
            {
                _ftsMain.DbMain.AddParameter(cmd, "EMPLOYEE_ID", DbType.String, employeeId.Trim());
            }

            var items = await _ftsMain.DbMain.LoadEntitiesAsync<TView>(cmd);

            int total = items.Count;
            if (request.Skip >= 0 && request.Take > 0)
                items = items.Skip(request.Skip).Take(request.Take).ToList();
            else if (request.PageSize > 0)
                items = items.Skip((request.Page - 1) * request.PageSize).Take(request.PageSize).ToList();

            return new PageView<TView>
            {
                Total = total,
                Items = items
            };
        }
    }
}