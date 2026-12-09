using FTSvn.Data.Entities.Hrm.Hr;
using Main;
using Main.Dtos;
using Share.Hrm.Hr;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace FTSvn.Bussiness.Service.Hrm.Hr
{
    public interface IHr_Employee_ImagesService : IService<Hr_Employee_Images>
    {
        Task<byte[]> GetPhotoByUser();
        // Nghiệp vụ lấy thông tin ảnh nhân viên (Đầu ra đã convert sang chuỗi Base64)
        Task<PageView<Hr_Employee_ImagesViewmodel>> GetByEmployeeImageIdAsync(string employeeId);

        // Nghiệp vụ Lưu mới hoặc Cập nhật ảnh động (Tự rẽ nhánh luồng nghiệp vụ)
        Task<int> SaveEmployeeImageAsync(Hr_Employee_ImagesViewmodel model, DbTransaction? tran = null);
    }
}
