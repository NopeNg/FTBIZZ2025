using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using Main.Dtos;
using Main.Extensions;
using Main.Utilities;
using Share.Hrm.Hr;
using System.Data;
using System.Data.Common;

namespace FTSvn.Data.Repositories.Hrm.Hr
{
    public class Hr_Training_EmployeeRepository : Repository<Hr_Training_Employee>, IHr_Training_EmployeeRepository
    {
        public Hr_Training_EmployeeRepository(FTSMain FtsMain) : base(FtsMain) { }

        public async Task<PageView<TView>> GetTrainingByUser<TView>(GridRequest request) where TView : class
        {
            if (string.IsNullOrEmpty(TableName))
                throw new Exception("TableName is not defined.");

            request.Table = TableName;

            string employeeId = request.Param.GetValue<string>("employee_id", string.Empty);

            string sql = $@"
                SELECT HR_TRAINING_EMPLOYEE.*, '' ATTACH, '' CERTIFICATION, HR_TRAINING_COURSE.TRAINING_COURSE_NAME  
                FROM HR_TRAINING_EMPLOYEE 
                LEFT JOIN HR_TRAINING_COURSE ON HR_TRAINING_EMPLOYEE.TRAN_NO_TRAINING_COURSE = HR_TRAINING_COURSE.TRAN_NO 
                WHERE 1 = 1";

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

            return new PageView<TView>
            {
                Total = items.Count,
                Items = items
            };
        }
    }
}
