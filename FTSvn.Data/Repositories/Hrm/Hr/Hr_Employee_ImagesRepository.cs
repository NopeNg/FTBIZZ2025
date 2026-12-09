using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using System.Data;
using System.Data.Common;

namespace FTSvn.Data.Repositories.Hrm.Hr
{
    public class Hr_Employee_ImagesRepository : Repository<Hr_Employee_Images>, IHr_Employee_ImagesRepository
    {
        public Hr_Employee_ImagesRepository(FTSMain ftsMain) : base(ftsMain) { }

        /// <summary>
        /// Lấy ảnh chân dung
        /// </summary>
        /// <param name="employeeId"></param>
        /// <returns></returns>
        public async Task<byte[]> GetPhotoByIdAsync(string employeeId)
        {
            try
            {
                string sql = $"SELECT EMPLOYEE_PHOTO FROM {this.TableName} WHERE EMPLOYEE_ID = @EMPLOYEE_ID;";
                DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
                _ftsMain.DbMain.AddParameter(cmd, "@EMPLOYEE_ID", DbType.String, employeeId.Trim());

                object? value = await _ftsMain.DbMain.ExecuteScalarAsync(cmd);
                if (value is byte[] bytes)
                {
                    return bytes;
                }
                return new byte[0];
            }
            catch (Exception) { throw; }
        }

        // Phương thức lấy thông tin ảnh nhân viên
        public async Task<DataTable> GetByEmployeeImageIdAsync(string employeeId)
        {
            try
            {
                string sql = "SELECT [EMPLOYEE_ID], [EMPLOYEE_PHOTO], [IDENTITY_BEFORE], [IDENTITY_AFTER] FROM dbo.HR_EMPLOYEE_IMAGES WITH (NOLOCK) WHERE [EMPLOYEE_ID] = @EMPLOYEE_ID;";
                DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
                _ftsMain.DbMain.AddParameter(cmd, "@EMPLOYEE_ID", DbType.String, employeeId.Trim());

                // Gọi hàm lõi truyền đủ 2 tham số: command và tên bảng
                DataTable dt = _ftsMain.DbMain.LoadDataTable(cmd, "HR_EMPLOYEE_IMAGES");

                // Trả về kết quả bọc qua Task để đáp ứng đúng luồng async/await
                return await Task.FromResult(dt);
            }
            catch (Exception) { throw; }
        }

        // Phương thức đếm số lượng dòng theo mã nhân viên
        public async Task<int> GetCountByEmployeeIdAsync(string employeeId)
        {
            try
            {
                string sql = "SELECT COUNT(1) FROM dbo.HR_EMPLOYEE_IMAGES WITH (NOLOCK) WHERE [EMPLOYEE_ID] = @EMPLOYEE_ID;";
                DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
                _ftsMain.DbMain.AddParameter(cmd, "@EMPLOYEE_ID", DbType.String, employeeId.Trim());

                object? result = await _ftsMain.DbMain.ExecuteScalarAsync(cmd);
                return (result != null && int.TryParse(result.ToString(), out int count)) ? count : 0;
            }
            catch (Exception) { throw; }
        }

        // Phương thức Insert dữ liệu ảnh động
        public async Task<int> InsertImageAsync(Hr_Employee_Images entity, string columns, string values, List<DbParameter> parameters, DbTransaction? tran = null)
        {
            try
            {
                string sql = $@"SET NOCOUNT ON;
                                INSERT INTO dbo.HR_EMPLOYEE_IMAGES ({columns}) VALUES ({values});
                                SELECT @@ROWCOUNT;";

                DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
                foreach (var param in parameters) cmd.Parameters.Add(param);

                object? res = await _ftsMain.DbMain.ExecuteScalarAsync(cmd, tran);
                return (res != null && int.TryParse(res.ToString(), out int count)) ? count : 0;
            }
            catch (Exception) { throw; }
        }

        // Phương thức Update dữ liệu ảnh động
        public async Task<int> UpdateImageAsync(string employeeId, string setClause, List<DbParameter> parameters, DbTransaction? tran = null)
        {
            try
            {
                string sql = $@"SET NOCOUNT ON;
                                UPDATE dbo.HR_EMPLOYEE_IMAGES SET {setClause} WHERE [EMPLOYEE_ID] = @EMPLOYEE_ID;
                                SELECT @@ROWCOUNT;";

                DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
                foreach (var param in parameters) cmd.Parameters.Add(param);
                _ftsMain.DbMain.AddParameter(cmd, "@EMPLOYEE_ID", DbType.String, employeeId.Trim());

                object? res = await _ftsMain.DbMain.ExecuteScalarAsync(cmd, tran);
                return (res != null && int.TryParse(res.ToString(), out int count)) ? count : 0;
            }
            catch (Exception) { throw; }
        }
    }
}