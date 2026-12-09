using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using Main.Dtos;
using Main.Extensions;
using Main.Utilities;
using System.Data;
using System.Data.Common;
namespace FTSvn.Data.Repositories.Hrm.Hr
{
    public class Hr_Employee_CertificationRepository : Repository<Hr_Employee_Certification>, IHr_Employee_CertificationRepository
    {
        public Hr_Employee_CertificationRepository(FTSMain ftsMain) : base(ftsMain) { }

        public async Task<PageView<TView>> GetCertificationByUser<TView>(GridRequest request) where TView : class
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
                    ATT.FILE_NAME_PATH                                      AS ATTACH,
                    ''                                                      AS ATTACH_NAME,
                    HR_EMPLOYEE_INFO.EMPLOYEE_NAME,
                    HR_EMPLOYEE_INFO.EMPLOYEE_NAME_OTHER,
                    HR_EMPLOYEE_INFO.EMPLOYEE_STATUS_ID,
                    HR_EMPLOYEE_INFO.ORGANIZATION_ID,
                    HR_EMPLOYEE_INFO.PR_ORGANIZATION_ID_NOW                 AS PR_ORGANIZATION_ID,
                    DM_PR_HR_ORGANIZATION.PR_ORGANIZATION_NAME,
                    DM_PR_HR_ORGANIZATION.HR_LIST_PARENT_ORGANIZATION_ID    AS HR_PARENT_ORGANIZATION_ID,
                    DM_CERTIFICATION.CERTIFICATION_NAME,
                    CASE
                        WHEN EXPIRE_DATE IS NULL THEN 'KHONG_XAC_DINH'
                        WHEN EXPIRE_DATE < GETDATE() THEN 'HET_HAN'
                        WHEN DATEDIFF(DAY, GETDATE(), EXPIRE_DATE) <= 90 THEN 'SAP_HET_HAN'
                        ELSE 'CON_HIEU_LUC'
                    END                                                     AS STATUS_CODE,
                    CASE
                        WHEN EXPIRE_DATE IS NULL THEN N'Không xác định'
                        WHEN EXPIRE_DATE < GETDATE() THEN N'Đã hết hạn'
                        WHEN DATEDIFF(DAY, GETDATE(), EXPIRE_DATE) <= 90 THEN N'Sắp hết hạn'
                        ELSE N'Còn hiệu lực'
                    END                                                     AS STATUS_NAME,
                    CASE
                        WHEN EXPIRE_DATE IS NULL THEN N'Không xác định'
                        WHEN EXPIRE_DATE < GETDATE() THEN N'Đã hết hạn'
                        WHEN DATEDIFF(MONTH, GETDATE(), EXPIRE_DATE) >= 12
                            THEN N'Còn '
                                 + CAST(DATEDIFF(MONTH, GETDATE(), EXPIRE_DATE) / 12 AS NVARCHAR(10))
                                 + N' năm '
                                 + CAST(DATEDIFF(MONTH, GETDATE(), EXPIRE_DATE) % 12 AS NVARCHAR(10))
                                 + N' tháng'
                        WHEN DATEDIFF(MONTH, GETDATE(), EXPIRE_DATE) >= 1
                            THEN N'Còn '
                                 + CAST(DATEDIFF(MONTH, GETDATE(), EXPIRE_DATE) AS NVARCHAR(10))
                                 + N' tháng'
                        ELSE N'Còn '
                             + CAST(DATEDIFF(DAY, GETDATE(), EXPIRE_DATE) AS NVARCHAR(10))
                             + N' ngày'
                    END                                                     AS REMAINING_TIME
                FROM {request.Table}
                LEFT JOIN HR_EMPLOYEE_INFO          ON {request.Table}.EMPLOYEE_ID              = HR_EMPLOYEE_INFO.EMPLOYEE_ID
                LEFT JOIN DM_PR_HR_ORGANIZATION     ON HR_EMPLOYEE_INFO.PR_ORGANIZATION_ID_NOW  = DM_PR_HR_ORGANIZATION.PR_ORGANIZATION_ID
                LEFT JOIN DM_CERTIFICATION          ON {request.Table}.CERTIFICATION_ID         = DM_CERTIFICATION.CERTIFICATION_ID
                LEFT JOIN JOB_TRAN_FILE_ATTACH ATT  ON ATT.FR_KEY                               = {request.Table}.PR_KEY
                WHERE 1 = 1 ";

            if (!string.IsNullOrWhiteSpace(employeeId))
            {
                sql += $@" AND {request.Table}.EMPLOYEE_ID = @EMPLOYEE_ID ";
            }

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
