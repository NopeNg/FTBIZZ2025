using FTSvn.Data.Entities.Hrm.Hr;
using FTSvn.Data.Repositories.Hrm.Hr;
using Main;
using Main.Dtos;
using MapsterMapper;
using Microsoft.Data.SqlClient;
using Share.Hrm.Hr;
using Share.Utilities;
using System.Data;
using System.Data.Common;

namespace FTSvn.Bussiness.Service.Hrm.Hr
{
    public class Hr_Employee_ImagesService: Service<Hr_Employee_Images>, IHr_Employee_ImagesService
    {
        private readonly IHr_Employee_ImagesRepository _imagesRepo;

        public Hr_Employee_ImagesService(
            IMapper mapper,
            IHr_Employee_ImagesRepository repository) : base(repository, mapper)
        {
            _imagesRepo = repository;
        }


        public async Task<byte[]> GetPhotoByUser()
        {
            if (string.IsNullOrWhiteSpace(UserContext.employeeId))
                throw new Exception(this.TranslateSys("MSG_USER_CONTEXT_INVALID", "Tài khoản không xác định nhân viên: ") + nameof(UserContext.employeeId));

            return await _imagesRepo.GetPhotoByIdAsync(UserContext.employeeId);
        }


        //  ĐỌC ảnh: DataTable → Base64 viewmodel

        /// <summary>
        /// Trả về danh sách ảnh (Base64) theo EMPLOYEE_ID.
        /// </summary>
        public async Task<PageView<Hr_Employee_ImagesViewmodel>> GetByEmployeeImageIdAsync(string employeeId)
        {
            if (string.IsNullOrWhiteSpace(employeeId))
                throw new ArgumentException("EMPLOYEE_ID không được để trống.", nameof(employeeId));

            try
            {
                DataTable dt = await _imagesRepo.GetByEmployeeImageIdAsync(employeeId.Trim());

                // Capacity cố định → tránh resize List
                var items = new List<Hr_Employee_ImagesViewmodel>(dt.Rows.Count);

                foreach (DataRow row in dt.Rows)
                {
                    items.Add(new Hr_Employee_ImagesViewmodel
                    {
                        EMPLOYEE_ID = row["EMPLOYEE_ID"].ToString()!,
                        EMPLOYEE_PHOTO = ToBase64(row["EMPLOYEE_PHOTO"]),
                        IDENTITY_BEFORE = ToBase64(row["IDENTITY_BEFORE"]),
                        IDENTITY_AFTER = ToBase64(row["IDENTITY_AFTER"]),
                    });
                }

                return new PageView<Hr_Employee_ImagesViewmodel>
                {
                    Total = items.Count,
                    Items = items,
                    SelectedItems = [],
                };
            }
            catch (Exception ex)
            {
                throw new Exception(
                    $"[Hr_Employee_ImagesService] Lỗi tải ảnh EMPLOYEE_ID='{employeeId}'.", ex);
            }
        }

        //  GHI ảnh: Base64 → byte[] → Insert hoặc Update
        /// <summary>
        /// Lưu ảnh nhân viên. Parse song song → dựng SQL parts → tự phân luồng Insert/Update.
        /// </summary>
        public async Task<int> SaveEmployeeImageAsync(
            Hr_Employee_ImagesViewmodel model, DbTransaction? tran = null)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));
            if (string.IsNullOrWhiteSpace(model.EMPLOYEE_ID))
                throw new ArgumentException("EMPLOYEE_ID bắt buộc phải có giá trị.", nameof(model.EMPLOYEE_ID));

            try
            {
                // 1. Parse 3 ảnh song song — CPU-bound nên dùng Task.Run + WhenAll
                //    Thời gian tổng = max(T_photo, T_before, T_after) thay vì T1+T2+T3
                var (photo, before, after) = await ParseImagesParallelAsync(model);

                var entity = new Hr_Employee_Images
                {
                    EMPLOYEE_ID = model.EMPLOYEE_ID.Trim(),
                    EMPLOYEE_PHOTO = photo,
                    IDENTITY_BEFORE = before,
                    IDENTITY_AFTER = after,
                };

                // 2. Dựng SQL parts — chỉ gồm các trường có dữ liệu thực sự
                var (columns, values, setClause, parameters) = BuildSqlParts(entity);

                // setClause rỗng = không có cột ảnh nào hợp lệ → bỏ qua
                // setClause chỉ chứa cột ảnh, không bao giờ chứa EMPLOYEE_ID
                // nên đây là cách kiểm tra chính xác, không phụ thuộc số lượng cột
                if (string.IsNullOrEmpty(setClause)) return 0;

                // 3. Kiểm tra tồn tại + ghi DB — 2 bước giữ nguyên theo repo hiện có
                int rowCount = await _imagesRepo.GetCountByEmployeeIdAsync(entity.EMPLOYEE_ID);

                return rowCount == 0
                    ? await _imagesRepo.InsertImageAsync(entity, columns, values, parameters, tran)
                    : await _imagesRepo.UpdateImageAsync(entity.EMPLOYEE_ID, setClause, parameters, tran);
            }
            catch (Exception ex)
            {
                throw new Exception(
                    $"[Hr_Employee_ImagesService] Lỗi lưu ảnh EMPLOYEE_ID='{model.EMPLOYEE_ID}'.", ex);
            }
        }

        //  PRIVATE HELPERS
        /// <summary>
        /// Chuyển giá trị blob DB → chuỗi Base64; trả về null nếu là DBNull.
        /// </summary>
        private static string? ToBase64(object value)
            => value is DBNull or null ? null : Convert.ToBase64String((byte[])value);

        /// <summary>
        /// Parse 3 ảnh song song. Task.Run offload CPU-bound khỏi thread ASP.NET hiện tại.
        /// </summary>
        private static async Task<(byte[]? photo, byte[]? before, byte[]? after)>
            ParseImagesParallelAsync(Hr_Employee_ImagesViewmodel model)
        {
            var tPhoto = Task.Run(() => ParseBase64ToBytes(model.EMPLOYEE_PHOTO));
            var tBefore = Task.Run(() => ParseBase64ToBytes(model.IDENTITY_BEFORE));
            var tAfter = Task.Run(() => ParseBase64ToBytes(model.IDENTITY_AFTER));

            await Task.WhenAll(tPhoto, tBefore, tAfter);
            return (tPhoto.Result, tBefore.Result, tAfter.Result);
        }

        /// <summary>
        /// Dựng SQL parts (columns / values / setClause / parameters).
        /// - columns / values : luôn có [EMPLOYEE_ID] đứng đầu → dùng cho INSERT
        /// - setClause        : chỉ chứa các cột ảnh có dữ liệu   → dùng cho UPDATE
        /// </summary>
        private static (string columns, string values, string setClause, List<DbParameter> parameters)
            BuildSqlParts(Hr_Employee_Images entity)
        {
            // EMPLOYEE_ID luôn có mặt trong INSERT (columns + values + parameter)
            // nhưng KHÔNG có trong setClause của UPDATE (khoá chính không được cập nhật)
            var colParts = new List<string> { "[EMPLOYEE_ID]" };
            var valParts = new List<string> { "@EMPLOYEE_ID" };
            var setParts = new List<string>();
            var parameters = new List<DbParameter>
            {
                new SqlParameter("@EMPLOYEE_ID", SqlDbType.NVarChar, 20) { Value = entity.EMPLOYEE_ID }
            };

            // Các cột ảnh — chỉ thêm khi có dữ liệu thực sự
            (string Name, byte[]? Data)[] fields =
            [
                ("EMPLOYEE_PHOTO",  entity.EMPLOYEE_PHOTO),
                ("IDENTITY_BEFORE", entity.IDENTITY_BEFORE),
                ("IDENTITY_AFTER",  entity.IDENTITY_AFTER),
            ];

            foreach (var (name, data) in fields)
            {
                if (data is null) continue;

                colParts.Add($"[{name}]");
                valParts.Add($"@{name}");
                setParts.Add($"[{name}] = @{name}");
                parameters.Add(new SqlParameter($"@{name}", SqlDbType.VarBinary) { Value = data });
            }

            return (
                string.Join(", ", colParts),
                string.Join(", ", valParts),
                string.Join(", ", setParts),
                parameters
            );
        }

        /// <summary>
        /// Lọc Swagger placeholder "string" và parse chuỗi Base64 → byte[].
        /// Hỗ trợ cả dạng data URI: "data:image/png;base64,..."
        /// </summary>
        private static byte[]? ParseBase64ToBytes(string? base64)
        {
            if (string.IsNullOrWhiteSpace(base64)) return null;

            // ReadOnlySpan<char> tránh cấp phát string mới khi kiểm tra
            if (base64.AsSpan().Trim().Equals("string".AsSpan(), StringComparison.OrdinalIgnoreCase))
                return null;

            // Cắt bỏ header data URI nếu có: "data:image/png;base64,<payload>"
            int commaIdx = base64.IndexOf(',');
            string payload = commaIdx >= 0 ? base64[(commaIdx + 1)..].Trim() : base64.Trim();

            try
            {
                return Convert.FromBase64String(payload);
            }
            catch (FormatException)
            {
                throw new ArgumentException("Chuỗi ảnh không đúng định dạng Base64.");
            }
        }
    }
}