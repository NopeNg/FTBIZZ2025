using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using Main.Dtos;
using Main.Utilities;
using Main.Extensions;
using Share.Hrm.Hr;
using System.Data;
using System.Data.Common;

namespace FTSvn.Data.Repositories.Hrm.Hr
{
    public class Hr_Position_OrganizationRepository : Repository<Hr_Position_Organization>, IHr_Position_OrganizationRepository
    {
        public Hr_Position_OrganizationRepository(FTSMain ftsMain) : base(ftsMain) { }

        public async Task<PageView<TView>> GetPositiontByUser<TView>(GridRequest request) where TView : class
        {
            string employeeId = request.Param.GetValue<string>("employee_id", string.Empty);
            if (string.IsNullOrWhiteSpace(employeeId))
                throw new Exception("MSG_EMPLOYEE_ID");

            string sql = @"SELECT 
                e.PR_KEY, e.EMPLOYEE_ID, e.PR_ORGANIZATION_ID, e.EMPLOYEE_LEVEL_ID, e.POSITION_ID, e.LINE_MANAGER_ID, e.START_DATE, e.END_DATE,
                e.COMMENTS, e.IS_CURRENT, e.POS_DECISION_NO, e.POS_DECISION_DATE, e.DESC_OF_WORK, e.CAREER_ID, e.ORGANIZATION_ID,
                e.POS_DECISION_CONCURRENT_NO, e.POS_DECISION_DATE_CONCURRENT, e.POS_DECISION_DISMISS_NO, e.POS_DECISION_DATE_DISMISS,
                e.EXTRA_STRING_1, e.EXTRA_STRING_2, e.EXTRA_STRING_3, e.EXTRA_STRING_4, e.EXTRA_STRING_5, e.REASON_ID, e.MODIFIED_DATE,
                e.LOCAL_NETWORK, e.COMMUNES_ID, e.DISTRICT_ID, e.PROVINCE_ID, e.JOB_DESCRIPTION, e.FACTORY_ID, e.WORKPOSITION_ID,
                e.COMPANY_ID, e.WORKPLACE_ID, e.DT_DESCRIPTION_01, e.DT_DESCRIPTION_02, e.DT_DESCRIPTION_03,
                e.TXT_DESCRIPTION_01, e.TXT_DESCRIPTION_02, e.TXT_DESCRIPTION_03,
                e.NM_DESCRIPTION_01, e.NM_DESCRIPTION_02, e.NM_DESCRIPTION_03, e.IS_DIAGRAM,
                e.EMPLOYEE_LEVEL_ID AS EMPLOYEE_LEVEL_ID_NAME,
                level.EMPLOYEE_LEVEL_NAME_EN,
                e.CAREER_ID AS CAREER_ID_NAME,
                info.EMPLOYEE_NAME,
                pos.POSITION_NAME as POSITION_NAME,
                pos.GROUP_POSITION_ID,
                pos.HR_ORGANIZATION_TYPE,
                org.PR_ORGANIZATION_NAME,
                info.INFO_EXTRA_STRING_1, info.INFO_EXTRA_STRING_2, info.INFO_EXTRA_STRING_3, info.INFO_EXTRA_STRING_4, info.INFO_EXTRA_STRING_5,
                info.INFO_EXTRA_STRING_6, info.INFO_EXTRA_STRING_7, info.INFO_EXTRA_STRING_8, info.INFO_EXTRA_STRING_9,
                org.HR_LIST_PARENT_ORGANIZATION_ID AS HR_PARENT_ORGANIZATION_ID,
                org.HR_LIST_CHILD_ORGANIZATION_ID,
                dmo.ORGANIZATION_NAME,
                '' AS ATTACH, '' AS VIEW_SALARY,
                info2.EMPLOYEE_NAME as LINE_MANAGER_NAME,
                prov.PROVINCE_NAME, dist.DISTRICT_NAME, comm.COMMUNES_NAME,
                jobdesc.JOB_DESCRIPTION JOB_DESCRIPTION_DM,
                org.PR_ORGANIZATION_NAME_OTHER, org.PR_ORGANIZATION_NAME_EN,
                pos.POSITION_NAME_OTHER, pos.POSITION_NAME_EN,
                info2.EMPLOYEE_CODE AS LINE_MANAGER_CODE,
                sal.EFFECTIVE_DATE,
                level.EMPLOYEE_LEVEL_NAME
            FROM HR_EMPLOYEE_POSITION e
            LEFT OUTER JOIN HR_EMPLOYEE_INFO info ON e.EMPLOYEE_ID = info.EMPLOYEE_ID
            LEFT OUTER JOIN HR_EMPLOYEE_INFO info2 ON e.LINE_MANAGER_ID = info2.EMPLOYEE_ID
            LEFT OUTER JOIN DM_POSITION pos ON e.POSITION_ID = pos.POSITION_ID
            LEFT OUTER JOIN DM_EMPLOYEE_LEVEL level ON e.EMPLOYEE_LEVEL_ID = level.EMPLOYEE_LEVEL_ID
            LEFT OUTER JOIN DM_PROVINCES prov ON e.PROVINCE_ID = prov.PROVINCE_ID
            LEFT OUTER JOIN DM_DISTRICTS dist ON e.DISTRICT_ID = dist.DISTRICT_ID
            LEFT OUTER JOIN DM_COMMUNES comm ON e.COMMUNES_ID = comm.COMMUNES_ID
            LEFT JOIN DM_PR_HR_ORGANIZATION org ON e.PR_ORGANIZATION_ID = org.PR_ORGANIZATION_ID
            LEFT JOIN DM_JOB_DESCRIPTION jobdesc ON jobdesc.PR_ORGANIZATION_ID = e.PR_ORGANIZATION_ID AND jobdesc.EMPLOYEE_LEVEL_ID = e.EMPLOYEE_LEVEL_ID
            LEFT JOIN DM_ORGANIZATION dmo ON e.ORGANIZATION_ID = dmo.ORGANIZATION_ID
            OUTER APPLY (
                SELECT TOP 1 EFFECTIVE_DATE
                FROM DM_EMPLOYEE_LEVEL_SALARY
                WHERE DM_EMPLOYEE_LEVEL_SALARY.EMPLOYEE_LEVEL_ID = e.EMPLOYEE_LEVEL_ID
                ORDER BY EFFECTIVE_DATE DESC
            ) sal
            WHERE e.EMPLOYEE_ID = @EMPLOYEE_ID
            ORDER BY e.START_DATE DESC";

            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "@EMPLOYEE_ID", DbType.String, employeeId);
            var data = await _ftsMain.DbMain.LoadEntitiesAsync<TView>(cmd);

            return new PageView<TView>
            {
                Total = data?.Count ?? 0,
                Items = data
            };
        }
    }
}
