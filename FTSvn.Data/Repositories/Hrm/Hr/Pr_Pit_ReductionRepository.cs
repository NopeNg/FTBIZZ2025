using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using Main.Dtos;
using Main.Extensions;
using Main.Utilities;
using System.Data;

namespace FTSvn.Data.Repositories.Hrm.Hr
{
    public class Pr_Pit_ReductionRepository : Repository<Pr_Pit_Reduction>, IPr_Pit_ReductionRepository
    {
        public Pr_Pit_ReductionRepository(FTSMain ftsMain) : base(ftsMain) { }

        public async Task<PageView<TView>> GetPitByUser<TView>(GridRequest request) where TView : class
        {
            if (string.IsNullOrEmpty(TableName))
                throw new Exception("TableName is not defined.");

            request.Table = TableName;
            if (string.IsNullOrWhiteSpace(request.SortDefault))
            {
                request.SetDefaultSort($"{request.Table}.DAY_START DESC, {request.Table}.PR_KEY");
            }

            string employeeId = request.Param.GetValue<string>("employee_id", string.Empty);

            // Dữ liệu cá nhân: luôn phải lọc theo nhân viên
            if (string.IsNullOrWhiteSpace(employeeId))
                throw new Exception("MSG_EMPLOYEE_ID_INVALID");

            SqlDbCommand getCommand = await request.Where<TView>(_ftsMain, (sqlCommand) =>
            {
                // POS, ST: vị trí và trạng thái mới nhất tính đến hiện tại
                sqlCommand.sqlClause = $@"
                    LEFT JOIN dbo.HR_EMPLOYEE_INFO INFO
                        ON {request.Table}.EMPLOYEE_ID = INFO.EMPLOYEE_ID
                    OUTER APPLY
                    (
                        SELECT TOP 1 P.PR_ORGANIZATION_ID
                        FROM dbo.HR_EMPLOYEE_POSITION P
                        WHERE P.EMPLOYEE_ID = {request.Table}.EMPLOYEE_ID
                            AND P.START_DATE <= CAST(GETDATE() AS DATE)
                        ORDER BY P.START_DATE DESC
                    ) POS
                    OUTER APPLY
                    (
                        SELECT TOP 1 S.EMPLOYEE_STATUS_ID
                        FROM dbo.HR_EMPLOYEE_STATUS S
                        WHERE S.EMPLOYEE_ID = {request.Table}.EMPLOYEE_ID
                            AND S.EMPLOYEE_STATUS_DATE <= CAST(GETDATE() AS DATE)
                        ORDER BY S.EMPLOYEE_STATUS_DATE DESC
                    ) ST
                    LEFT JOIN dbo.DM_PR_HR_ORGANIZATION ORG
                        ON POS.PR_ORGANIZATION_ID = ORG.PR_ORGANIZATION_ID
                    LEFT JOIN dbo.DM_HRM_RELATIONSHIP DM_REL
                        ON {request.Table}.RELATIONSHIP_ID = DM_REL.RELATIONSHIP_ID
                    LEFT JOIN dbo.DM_PIT_PERSONAL_DOC_TYPE DM_DOC
                        ON {request.Table}.PERSONAL_DOC_TYPE_ID = DM_DOC.PERSONAL_DOC_TYPE_ID
                    LEFT JOIN dbo.DM_NATIONALITY DM_NAT
                        ON {request.Table}.PIT_NATIONALITY_ID = DM_NAT.NATIONALITY_ID
                    WHERE {request.Table}.EMPLOYEE_ID = @EMPLOYEE_ID ";

                _ftsMain.DbMain.AddParameter(sqlCommand.cmd, "EMPLOYEE_ID", DbType.String, employeeId.Trim());
            });

            int totalRecord = await request.CountAsync<TView>(_ftsMain, getCommand);

            // Chỉ định rõ cột: SELECT * sẽ bị cột trùng tên của bảng JOIN ghi đè (EMPLOYEE_ID, COMMENTS...)
            var items = await request.PagingAsync<TView>(_ftsMain, getCommand, (pageCommand) =>
            {
                pageCommand.cmd.CommandText = $@"
                    SELECT {request.Table}.*,
                        INFO.EMPLOYEE_NAME,
                        INFO.PERSONAL_TAXCODE,
                        INFO.IDENTITY_NO,
                        POS.PR_ORGANIZATION_ID,
                        ORG.PR_ORGANIZATION_NAME,
                        ORG.PR_LIST_PARENT_ORGANIZATION_ID AS HR_PARENT_ORGANIZATION_ID,
                        ST.EMPLOYEE_STATUS_ID,
                        DM_REL.RELATIONSHIP_NAME,
                        DM_DOC.PERSONAL_DOC_TYPE_NAME,
                        DM_NAT.NATIONALITY_NAME
                    FROM {_ftsMain.DbMain.QuoteName(request.Table)}
                    {pageCommand.sqlClause}
                    {request.BuildOrderAndPage<TView>()} ";
            });

            return new PageView<TView>
            {
                Total = totalRecord,
                Items = items
            };
        }
    }
}
