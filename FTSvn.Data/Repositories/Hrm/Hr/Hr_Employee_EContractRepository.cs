using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using Share.Constants;
using Share.Hrm.Hr;
using Share.Incosaf;
using System.Data;
using System.Data.Common;

namespace FTSvn.Data.Repositories.Hrm.Hr
{
    public class Hr_Employee_EContractRepository : Repository<Hr_Employee_Econtract>, IHr_Employee_EContractRepository
    {
        public Hr_Employee_EContractRepository(FTSMain ftsMain) : base(ftsMain) { }

        public async Task<List<Hr_Employee_EcontractModel>> GetEmployeeEContractAsync(string employeeId)
        {
            string sql = $@"
                    SELECT
                        ECONTRACT.PR_KEY,
                        ECONTRACT.FR_KEY,
                        ECONTRACT.PR_KEY_TRAN_NO,
                        ECONTRACT.EMPLOYEE_ID,
                        ECONTRACT.EMPLOYEE_SIGN_TYPE_ID,
                        ECONTRACT.EMPLOYEE_SIGN_STATUS_ID,
                        ECONTRACT.EMPLOYEE_SIGN_DATE,
                        ECONTRACT.EMPLOYEE_SIGN,
                        ECONTRACT.START_DATE_CONTRACT,
                        ECONTRACT.PR_ORGANIZATION_ID,
                        ECONTRACT.ECONTRACT_NO,
                        CON.CONTRACT_TYPE_ID,
                        CON.END_DATE AS END_DATE_CONTRACT, 
                        CON.CONTRACT_NO, 
                        POS_MAX.POSITION_ID,
                        DM_POS.POSITION_NAME,
                        INFO1.EMPLOYEE_NAME AS EMPLOYEE_SIGN_NAME, 
                        ECONTRACT.FILE_CONTRACT,
                        CON_TYPE.CONTRACT_TYPE_NAME
                    FROM HR_EMPLOYEE_ECONTRACT ECONTRACT
                        LEFT JOIN HR_EMPLOYEE_CONTRACT CON ON CON.PR_KEY = ECONTRACT.FR_KEY
                        LEFT JOIN HR_EMPLOYEE_INFO INFO1 ON INFO1.EMPLOYEE_ID = ECONTRACT.EMPLOYEE_ID
                        LEFT JOIN DM_PR_HR_ORGANIZATION PR_ORG ON ECONTRACT.PR_ORGANIZATION_ID = PR_ORG.PR_ORGANIZATION_ID
                        OUTER APPLY
                        (
                            SELECT TOP 1 * FROM dbo.HR_EMPLOYEE_POSITION POS
                            WHERE POS.START_DATE <= ECONTRACT.START_DATE_CONTRACT
                                  AND POS.EMPLOYEE_ID = ECONTRACT.EMPLOYEE_ID
                            ORDER BY POS.START_DATE DESC
                        )POS_MAX
                        LEFT JOIN dbo.DM_POSITION DM_POS
                            ON DM_POS.POSITION_ID = POS_MAX.POSITION_ID
                        LEFT JOIN DM_CONTRACT_TYPE CON_TYPE ON CON_TYPE.CONTRACT_TYPE_ID = CON.CONTRACT_TYPE_ID
                    WHERE ECONTRACT.EMPLOYEE_ID = @EMPLOYEE_ID ";

            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "EMPLOYEE_ID", DbType.String, employeeId);
            var result = await _ftsMain.DbMain.LoadEntitiesAsync<Hr_Employee_EcontractModel>(cmd);
            if (result.Count == 0)
            {
                throw new Exception(SysErrors.RowsNull);
            }
            
            return result.ToList();
        }
    }
}
