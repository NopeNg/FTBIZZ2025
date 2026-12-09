using FTSvn.Data.Entities.JobTran;
using Main;
using Share.JobTran;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace FTSvn.Data.Repositories.JobTran
{
    public interface IJob_Tran_Role_AssigmentRepository : IRepository<Job_Tran_Role_Assigment> {
        Task<List<RoleAssigment>> GetAllActiveAsync();
    }
    public class Job_Tran_Role_AssigmentRepository : Repository<Job_Tran_Role_Assigment>, IJob_Tran_Role_AssigmentRepository
    {
        public Job_Tran_Role_AssigmentRepository(FTSMain FtsMain) : base(FtsMain) { }
        public async Task<List<RoleAssigment>> GetAllActiveAsync()
        {
            var entities = new List<RoleAssigment>();
            if (string.IsNullOrEmpty(TableName))
            {
                throw new Exception("TableName is not defined.");
            }
            // 1. Định nghĩa SQL
            string sql = @$" 
                SELECT RA.ROLE_ID, RA.LIST_CHILD_PR_ORGANIZATION_ID, DM.INDEX_VIEW, 
                       RA.POSITION_ID, RA.PR_ORGANIZATION_POSITION,
                       TRIM(S.value) AS EMPLOYEE_ID, hr.EMPLOYEE_NAME
                FROM Job_Tran_Role_Assigment RA
                INNER JOIN DM_PR_HR_ORGANIZATION DM ON DM.PR_ORGANIZATION_ID = RA.PR_ORGANIZATION_ID
                LEFT JOIN HR_EMPLOYEE_INFO_VIEW Info ON (Info.PR_ORGANIZATION_ID_NOW = RA.PR_ORGANIZATION_POSITION OR Info.PR_ORGANIZATION_ID_NOW = RA.PR_ORGANIZATION_ID)
                      AND Info.POSITION_ID = RA.POSITION_ID
                      AND (RA.EMPLOYEE_ID IS NULL OR RA.EMPLOYEE_ID = '')
                      AND Info.EMPLOYEE_STATUS_ID = 'DLV'
                CROSS APPLY STRING_SPLIT(COALESCE(NULLIF(RA.EMPLOYEE_ID, ''), Info.EMPLOYEE_ID), ',') S
                INNER JOIN HR_EMPLOYEE_INFO hr ON hr.EMPLOYEE_ID = TRIM(S.value)
                ORDER BY INDEX_VIEW ASC
            ";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            entities = await _ftsMain.DbMain.LoadEntitiesAsync<RoleAssigment>(cmd);
            return entities;
        }
    }

}
