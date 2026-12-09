using Main;
using Main.Dtos;
using Main.Extensions;
using Main.Utilities;
using FTSvn.Data.Entities.Hrm.Hr;
using System.Data;
using System.Data.Common;

namespace FTSvn.Data.Repositories.Hrm.Hr
{
    public class Hr_Employee_InfoRepository : Repository<Hr_Employee_Info>, IHr_Employee_InfoRepository
    {
        public Hr_Employee_InfoRepository(FTSMain FtsMain) : base(FtsMain) { }

        public async Task<PageView<TView>> GetEmployeeSub<TView>(GridRequest request) where TView : class
        {
            string id = request.Param.GetValue<string>("id", string.Empty);
            string prOrg = request.Param.GetValue<string>("pr_org", string.Empty);
            string filter = request.Param.GetValue<string>("filter", string.Empty);
            DateTime nviecDate = request.Param.GetValue<DateTime>("nviec_date", DateTime.MinValue);
            string statusDefault = _ftsMain.systemVar.list.GetValue<string>("EMPLOYEE_STATUS_DEFAULT_VALUE", "DLV");

            DbCommand cmd = _ftsMain.DbMain.CreateCommand("");

            string where = "1 = 1";
            // Không truyền ngày => không lọc trạng thái (không add param vì năm 1 vượt giới hạn DATETIME của SQL)
            if (nviecDate.Year != 1)
            {
                where += @" AND (V.EMPLOYEE_STATUS_ID = @STATUS_DEFAULT
                    OR (V.EMPLOYEE_STATUS_ID = 'NVIEC' AND V.START_DATE_STATUS >= @START_DATE_STATUS))";
                _ftsMain.DbMain.AddParameter(cmd, "STATUS_DEFAULT", DbType.String, statusDefault);
                _ftsMain.DbMain.AddParameter(cmd, "START_DATE_STATUS", DbType.DateTime, nviecDate);
            }
            // Lấy toàn bộ phòng ban con của phòng ban cấp 4 chứa pr_org, không có cấp 4 thì lấy chính pr_org
            if (!string.IsNullOrEmpty(prOrg))
            {
                where += @" AND V.PR_ORGANIZATION_ID IN (
                    SELECT DataStr FROM dbo.FUNCStringToTable(REPLACE((
                        SELECT ISNULL(org1.PR_LIST_CHILD_ORGANIZATION_ID, @PR_ORG_STR)
                        FROM UView_PrHrOrganizationParent org2
                        LEFT JOIN UView_PrHrOrganizationParent org1 ON org1.PR_ORGANIZATION_ID = org2.PR_ORG_LV4_ID
                        WHERE org2.PR_ORGANIZATION_ID = @PR_ORG_STR
                    ), '''', '')))";
                _ftsMain.DbMain.AddParameter(cmd, "PR_ORG_STR", DbType.String, prOrg);
            }

            const string selectedWhere = "V.EMPLOYEE_ID IN (SELECT DataStr FROM dbo.FUNCStringToTable(@PR_KEY_STR))";
            if (!string.IsNullOrEmpty(id))
            {
                where = $"({where}) OR {selectedWhere}";
                _ftsMain.DbMain.AddParameter(cmd, "PR_KEY_STR", DbType.String, id);
            }
            if (!string.IsNullOrWhiteSpace(filter))
            {
                where = $"({where}) AND (V.EMPLOYEE_ID LIKE @FILTER OR V.EMPLOYEE_NAME LIKE @FILTER)";
                _ftsMain.DbMain.AddParameter(cmd, "FILTER", DbType.String, $"%{filter.Trim()}%");
            }

            const string select = @"
                SELECT DISTINCT V.EMPLOYEE_ID, V.EMPLOYEE_NAME, V.EMPLOYEE_STATUS_ID, V.EMPLOYEE_STATUS_NAME,
                    V.PR_ORGANIZATION_ID, V.PR_ORGANIZATION_ID_NOW, V.PR_ORGANIZATION_NAME,
                    V.POSITION_ID, V.POSITION_NAME
                FROM HR_EMPLOYEE_INFO_VIEW V";

            DbCommand countCmd = _ftsMain.DbMain.Clone(cmd);
            countCmd.CommandText = $"SELECT COUNT(*) FROM ({select} WHERE {where}) T";
            int total = Convert.ToInt32(await _ftsMain.DbMain.ExecuteScalarAsync(countCmd) ?? 0);

            DbCommand pageCmd = _ftsMain.DbMain.Clone(cmd);
            pageCmd.CommandText = $"{select} WHERE {where} ORDER BY V.EMPLOYEE_ID";
            // Take <= 0 => lấy tất cả
            if (request.Take > 0)
            {
                pageCmd.CommandText += " OFFSET @SKIP ROWS FETCH NEXT @TAKE ROWS ONLY";
                _ftsMain.DbMain.AddParameter(pageCmd, "SKIP", DbType.Int32, Math.Max(request.Skip, 0));
                _ftsMain.DbMain.AddParameter(pageCmd, "TAKE", DbType.Int32, request.Take);
            }
            List<TView> items = await _ftsMain.DbMain.LoadEntitiesAsync<TView>(pageCmd);

            // Trả riêng các nhân viên đã chọn vì có thể không nằm trong trang hiện tại
            List<TView> selectedItems = new List<TView>();
            if (!string.IsNullOrEmpty(id))
            {
                DbCommand selectedCmd = _ftsMain.DbMain.CreateCommand($"{select} WHERE {selectedWhere}");
                _ftsMain.DbMain.AddParameter(selectedCmd, "PR_KEY_STR", DbType.String, id);
                selectedItems = await _ftsMain.DbMain.LoadEntitiesAsync<TView>(selectedCmd);
            }

            return new PageView<TView>
            {
                Total = total,
                Items = items,
                SelectedItems = selectedItems
            };
        }

    }
}