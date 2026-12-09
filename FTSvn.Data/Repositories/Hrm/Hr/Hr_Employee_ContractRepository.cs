using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using Main.Dtos;
using Main.Extensions;
using Main.Utilities;
using Share.Incosaf;
using System.Data;
using System.Data.Common;

namespace FTSvn.Data.Repositories.Hrm.Hr
{
    public class Hr_Employee_ContractRepository : Repository<Hr_Employee_Contract>, IHr_Employee_ContractRepository
    {
        public Hr_Employee_ContractRepository(FTSMain ftsMain) : base(ftsMain) { }

        public async Task<List<Employee_Contract_Model>> GetEmployeeContractAsync(string employeeId)
        {
            string sql = @"
                    SELECT
                        CON.PR_KEY,
                        CON.EMPLOYEE_ID,CON.CONTRACT_TYPE_ID,
                        CON.START_DATE,CON.END_DATE,
                        CON.COMMENTS,CON.CONTRACT_NO,
                        CON.CONTRACT_DATE,CON.CONTRACT_PERIOD,
                        CON.DUTY_RATE,CON.ORGANIZATION_ID,
                        CON.EXTRA_STRING_1,CON.EXTRA_STRING_2,
                        CON.EXTRA_STRING_3,CON.REVIEW_RESULT,
                        CON.IS_SALARY_NET,CON.STATUS_APPROVE,
                        CON.POINT_EVALUATION,CON.MODIFIED_DATE,
                        CON.LOCAL_NETWORK,CON.CONTRACT_PROGRESS_ID,
                        INFO.EMPLOYEE_NAME,DM_CONTRACT_TYPE.CONTRACT_TYPE_NAME,
                        DM_ORGANIZATION.ORGANIZATION_NAME,DM_CONTRACT_PROGRESS.CONTRACT_PROGRESS_NAME
                    FROM HR_EMPLOYEE_CONTRACT CON
                    LEFT JOIN HR_EMPLOYEE_INFO INFO
                        ON INFO.EMPLOYEE_ID = CON.EMPLOYEE_ID
                    LEFT JOIN DM_CONTRACT_TYPE
                        ON DM_CONTRACT_TYPE.CONTRACT_TYPE_ID = CON.CONTRACT_TYPE_ID
                    LEFT JOIN DM_ORGANIZATION
                        ON DM_ORGANIZATION.ORGANIZATION_ID = CON.ORGANIZATION_ID
                    LEFT JOIN DM_CONTRACT_PROGRESS
                        ON DM_CONTRACT_PROGRESS.CONTRACT_PROGRESS_ID = CON.CONTRACT_PROGRESS_ID
                    WHERE CON.EMPLOYEE_ID = @EMPLOYEE_ID";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "EMPLOYEE_ID", DbType.String, employeeId);
            var result = await _ftsMain.DbMain.LoadEntitiesAsync<Employee_Contract_Model>(cmd);
            return result.ToList();
        }


        public async Task<PageView<TView>> GetContractByUser<TView>(GridRequest request) where TView : class
        {
            if (string.IsNullOrEmpty(TableName))
                throw new Exception("TableName is not defined.");

            request.Table = TableName;

            string employeeId = request.Param.GetValue<string>("employee_id", string.Empty);

            SqlDbCommand getCommand = await request.Where<TView>(_ftsMain, (sqlCommand) =>
            {
                string wheresql = $@"
                    LEFT JOIN dbo.HR_EMPLOYEE_INFO INFO
                        ON {request.Table}.EMPLOYEE_ID = INFO.EMPLOYEE_ID

                    LEFT JOIN dbo.DM_CONTRACT_TYPE CTT
                        ON {request.Table}.CONTRACT_TYPE_ID = CTT.CONTRACT_TYPE_ID

                    LEFT JOIN dbo.DM_ORGANIZATION DM_ORG
                        ON {request.Table}.ORGANIZATION_ID = DM_ORG.ORGANIZATION_ID

                    LEFT JOIN dbo.DM_CONTRACT_PROGRESS DM_CP
                        ON {request.Table}.CONTRACT_PROGRESS_ID = DM_CP.CONTRACT_PROGRESS_ID

                    OUTER APPLY
                    (
                        SELECT TOP 1
                            EC.ECONTRACT_NO,
                            EC.PR_KEY AS PR_KEY_ECONTRACT,
                            EC.EMPLOYEE_SIGN,
                            EC.EMPLOYEE_SIGN_DATE,
                            EC.EMPLOYEE_SIGN_STATUS_ID,
                            EC.MANAGER_ID,
                            EC.MANAGER_SIGN,
                            EC.MANAGER_SIGN_DATE,
                            EC.MANAGER_SIGN_STATUS_ID
                        FROM dbo.HR_EMPLOYEE_ECONTRACT EC
                        WHERE EC.FR_KEY = {request.Table}.PR_KEY
                        ORDER BY EC.START_DATE_CONTRACT DESC
                    ) ECONTRACT

                    WHERE 1 = 1
                ";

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
