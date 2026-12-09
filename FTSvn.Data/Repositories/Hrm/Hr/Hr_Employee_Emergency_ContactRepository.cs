using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using Main.Dtos;
using Main.Extensions;
using Main.Utilities;
using System.Data;
using System.Data.Common;

namespace FTSvn.Data.Repositories.Hrm.Hr
{
    public class Hr_Employee_Emergency_ContactRepository : Repository<Hr_Employee_Emergency_Contact>, IHr_Employee_Emergency_ContactRepository
    {

        public Hr_Employee_Emergency_ContactRepository(FTSMain ftsMain) : base(ftsMain) { }

        public override async Task<TView> GetById<TView>(string id)
        {
            try
            {
                string searchId = string.IsNullOrEmpty(id) ? "" : id.Trim();
                string sql = $@"
                    SELECT
                        c.EMPLOYEE_ID,
                        c.CONTACT_NAME,
                        c.MOBILE_PHONE,
                        c.ADDRESS,
                        c.RELATIONSHIP_ID,
                        c.CONTACT_SEX,
                        c.IS_DIE,
                        c.YEAR_BIRTH
                    FROM dbo.HR_EMPLOYEE_EMERGENCY_CONTACT c WITH(NOLOCK)
                    WHERE c.EMPLOYEE_ID = @EMPLOYEE_ID
                    ORDER BY c.YEAR_BIRTH DESC";
                DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
                _ftsMain.DbMain.AddParameter(cmd, "@EMPLOYEE_ID", DbType.String, id.Trim());

                List<TView> entities = await _ftsMain.DbMain.LoadEntitiesAsync<TView>(cmd);
                return entities.FirstOrDefault()!;

            }
            catch (Exception ex)
            {
                throw new Exception($"[SQL_ERROR]: {ex.Message} ──► repository {ex.InnerException?.Message}", ex);
            }
        }

        public async Task<PageView<TView>> GetContactByUser<TView>(GridRequest request) where TView : class
        {
            if (string.IsNullOrEmpty(TableName))
                throw new Exception("TableName is not defined.");

            request.Table = TableName;
            string employeeId = request.Param.GetValue<string>("employee_id", string.Empty);

            if (string.IsNullOrWhiteSpace(employeeId))
                throw new Exception("MSG_EMPLOYEE_ID");

            string sql = $@"
            SELECT
                {request.Table}.*,
                CAST(DATEDIFF(DAY, CONTACT_DOB, GETDATE()) / 365.2425 AS DECIMAL(10, 2)) AS CONTACT_AGE,
                DM_HRM_RELATIONSHIP.INDEX_VIEW,
                DM_HRM_RELATIONSHIP.IS_NOT_IN_LAW,
                HR_EMPLOYEE_INFO.EMPLOYEE_NAME,
                HR_EMPLOYEE_INFO.EMPLOYEE_NAME_OTHER,
                HR_EMPLOYEE_INFO.EMPLOYEE_STATUS_ID,
                HR_EMPLOYEE_INFO.ORGANIZATION_ID,
                HR_EMPLOYEE_INFO.PR_ORGANIZATION_ID_NOW                                  AS PR_ORGANIZATION_ID,
                DM_PR_HR_ORGANIZATION.PR_ORGANIZATION_NAME,
                DM_PR_HR_ORGANIZATION.HR_LIST_PARENT_ORGANIZATION_ID                     AS HR_PARENT_ORGANIZATION_ID
            FROM {request.Table}
            LEFT JOIN DM_HRM_RELATIONSHIP   ON {request.Table}.RELATIONSHIP_ID = DM_HRM_RELATIONSHIP.RELATIONSHIP_ID
            LEFT JOIN HR_EMPLOYEE_INFO      ON {request.Table}.EMPLOYEE_ID     = HR_EMPLOYEE_INFO.EMPLOYEE_ID
            LEFT JOIN DM_PR_HR_ORGANIZATION ON HR_EMPLOYEE_INFO.PR_ORGANIZATION_ID_NOW       = DM_PR_HR_ORGANIZATION.PR_ORGANIZATION_ID
            WHERE 1 = 1 ";

            if (!string.IsNullOrWhiteSpace(employeeId))
            {
                sql += $@" AND {request.Table}.EMPLOYEE_ID = @EMPLOYEE_ID ";
            }

            sql += $@" ORDER BY DM_HRM_RELATIONSHIP.INDEX_VIEW DESC ";

            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            if (!string.IsNullOrWhiteSpace(employeeId))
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