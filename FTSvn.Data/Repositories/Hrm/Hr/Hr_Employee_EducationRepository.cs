using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using Main.Dtos;
using Main.Extensions;
using Main.Utilities;
using System.Data;

namespace FTSvn.Data.Repositories.Hrm.Hr
{
    public class Hr_Employee_EducationRepository : Repository<Hr_Employee_Education>, IHr_Employee_EducationRepository
    {
        public Hr_Employee_EducationRepository(FTSMain ftsMain) : base(ftsMain) { }

        public  async Task<PageView<TView>> GetEduByUser<TView>(GridRequest request) where TView : class
        {
            if (string.IsNullOrEmpty(TableName))
                throw new Exception("TableName is not defined.");

            request.Table = TableName;
            if (string.IsNullOrWhiteSpace(request.SortDefault))
            {
                request.SetDefaultSort($"{request.Table}.EDU_MAX DESC, {request.Table}.YEAR_START DESC");
            }

            string employeeId = request.Param.GetValue<string>("employee_id", string.Empty);

            SqlDbCommand getCommand = await request.Where<TView>(_ftsMain, (sqlCommand) =>
            {
                string wheresql = $@"
                    LEFT JOIN dbo.HR_EMPLOYEE_INFO INFO
                        ON {request.Table}.EMPLOYEE_ID = INFO.EMPLOYEE_ID
                    LEFT JOIN dbo.DM_PR_HR_ORGANIZATION ORG
                        ON INFO.PR_ORGANIZATION_ID_NOW = ORG.PR_ORGANIZATION_ID
                    LEFT JOIN dbo.DM_EDUCATION DM_EDU
                        ON {request.Table}.EDUCATION_ID = DM_EDU.EDUCATION_ID
                    LEFT JOIN dbo.DM_SPECIALIZED DM_SPEC
                        ON {request.Table}.SPECIALIZATION_ID = DM_SPEC.SPECIALIZED_ID
                    LEFT JOIN dbo.DM_HR_EDUCATION_TYPE DM_ET
                        ON {request.Table}.EDUCATION_TYPE = DM_ET.EDUCATION_TYPE_ID
                    LEFT JOIN dbo.DM_HR_EDUCATION_STATUS DM_ES
                        ON {request.Table}.EDUCATION_STATUS = DM_ES.EDUCATION_STATUS_ID
                    LEFT JOIN dbo.DM_HR_EDUCATION_RESULTS DM_ER
                        ON {request.Table}.EDUCATION_RESULTS_ID = DM_ER.EDUCATION_RESULTS_ID
                    LEFT JOIN dbo.DM_HR_TRANING_FORM DM_TF
                        ON {request.Table}.HR_TRANING_FORM_ID = DM_TF.HR_TRANING_FORM_ID
                    LEFT JOIN dbo.DM_HR_UNIVERSITY DM_UNI
                        ON {request.Table}.HR_UNIVERSITY_ID = DM_UNI.HR_UNIVERSITY_ID
                    LEFT JOIN dbo.DM_NATIONALITY DM_NAT
                        ON {request.Table}.NATIONALITY_ID = DM_NAT.NATIONALITY_ID
                    WHERE 1=1 ";

                if (!string.IsNullOrWhiteSpace(employeeId))
                {
                    wheresql += $@" AND {request.Table}.EMPLOYEE_ID = @EMPLOYEE_ID ";
                    _ftsMain.DbMain.AddParameter(sqlCommand.cmd, "EMPLOYEE_ID", DbType.String, employeeId.Trim());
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
