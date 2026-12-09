using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using Share.Incosaf;
using System.Data;
using System.Data.Common;
namespace FTSvn.Data.Repositories.Hrm.Hr
{
    public class Hr_CertificationRepository : Repository<Hr_Certification>, IHr_CertificationRepository
    {
        public Hr_CertificationRepository(FTSMain ftsMain) : base(ftsMain) { }

        public async Task<List<Employee_Certification_Model>> GetEmployeeCertificationAsync(string employeeId){
              const string sql = @"
                SELECT
                    CER.PR_KEY, CER.EMPLOYEE_ID,
                    CER.CERTIFICATION_ID, CER.OBTAIN_DATE,
                    CER.EXPIRE_DATE, CER.COMMENTS,
                    CER.SPECIALIZED_ID, CER.PLACE_OF_ISSUE,
                    CER.RESULT_CERTIFICATION,  CER.DATE_TRAINING_START,
                    CER.DATE_TRAINING_END,CER.RANK,
                    CER.HR_CENTER_ID, CER.FR_KEY,
                    CER.CERTIFICATION, CER.SPECIALIZED,
                    CER.NATIONALITY_ID, CER.COMMENT_EX1,
                    CER.COMMENT_EX2,CER.DATE_NOTE,
                    CER.EDUCATION_TYPE, INFO.EMPLOYEE_NAME,
                    DC.CERTIFICATION_NAME, DS.SPECIALIZED_NAME,
                    DHC.HR_CENTER_NAME, DN.NATIONALITY_NAME
                FROM HR_CERTIFICATION CER
                LEFT JOIN HR_EMPLOYEE_INFO INFO
                    ON INFO.EMPLOYEE_ID = CER.EMPLOYEE_ID
                LEFT JOIN DM_CERTIFICATION DC
                    ON DC.CERTIFICATION_ID = CER.CERTIFICATION_ID
                LEFT JOIN DM_SPECIALIZED DS
                    ON DS.SPECIALIZED_ID = CER.SPECIALIZED_ID
                LEFT JOIN DM_HR_CENTER DHC
                    ON DHC.HR_CENTER_ID = CER.HR_CENTER_ID
                LEFT JOIN DM_NATIONALITY DN
                    ON DN.NATIONALITY_ID = CER.NATIONALITY_ID
                WHERE CER.EMPLOYEE_ID = @EMPLOYEE_ID";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "EMPLOYEE_ID", DbType.String, employeeId);
            var result = await _ftsMain.DbMain.LoadEntitiesAsync<Employee_Certification_Model>(cmd);
            return result.ToList();
        }
    }
}
