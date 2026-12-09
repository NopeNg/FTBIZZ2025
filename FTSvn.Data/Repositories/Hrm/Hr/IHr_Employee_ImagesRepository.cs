using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;

namespace FTSvn.Data.Repositories.Hrm.Hr
{
    public interface IHr_Employee_ImagesRepository : IRepository<Hr_Employee_Images>
    {
        /// <summary>
        /// Lấy ảnh chân dung
        /// </summary>
        /// <param name="employeeId"></param>
        /// <returns></returns>
        Task<byte[]> GetPhotoByIdAsync(string employeeId);
        // Nhận DataTable thô từ cơ sở dữ liệu
        Task<DataTable> GetByEmployeeImageIdAsync(string employeeId);

        // Đếm số lượng hồ sơ
        Task<int> GetCountByEmployeeIdAsync(string employeeId);

        // Insert dữ liệu
        Task<int> InsertImageAsync(Hr_Employee_Images entity, string columns, string values, List<DbParameter> parameters, DbTransaction? tran = null);

        // Update dữ liệu
        Task<int> UpdateImageAsync(string employeeId, string setClause, List<DbParameter> parameters, DbTransaction? tran = null);
    }
}