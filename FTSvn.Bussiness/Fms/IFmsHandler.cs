using Main.Extensions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.WebUtilities;
using Org.BouncyCastle.Utilities.Zlib;
using Share.Fms;
using System.Security.Claims;
using static Share.Constants.ApiRoutes;
using static System.Net.WebRequestMethods;

namespace FTSvn.Bussiness.Fms
{
    public interface IFmsHandler
    {
        string ModuleName { get; } // Ví dụ: "payslip", "contract"
        Task<List<object>> SaveFileAsync(string module, HttpRequest request);
        Task<FileInfo> TransmitFileAsync(string module, HttpRequest request);
        Task<FileInfo> TransmitFileAsync(ClaimsPrincipal principal);

    }
    public abstract class BaseFmsHandler : IFmsHandler
    {
        /// <summary>
        /// RootFolder: Thư mục gốc chứa nhiều loại data
        /// </summary>
        protected string RootFolder => FmsOptions.RootFolder;
        /// <summary>
        /// DocumentFolder: Thư mục cha của lưu trữ tài liệu
        /// </summary>
        protected string DocumentFolder => FmsOptions.DocumentFolder;
        /// <summary>
        /// ModuleName: Mã nghiệp vụ
        /// </summary>
        public abstract string ModuleName { get; }
        
        /// <summary>
        /// SaveFileAsync: Hàm lưu file mặc định. Cho phép override tại tầng nghiệp vụ
        /// </summary>
        /// <param name="module">Loại nghiệp vụ upload</param>
        /// <param name="result">Đầu vào body đã được phân loại</param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public virtual async Task<List<object>> SaveFileAsync(string module, HttpRequest request)
        {
            var uploadDetails = new List<object>();
            /* 1. kiểm tra số lượng file */
            if (request.Form.Files.Count == 0)
                throw new Exception("MSG_NO_FILE_FOUND");

            // 2. Lấy data từ request
            int year = request.ToInt32("year");
            int month = request.ToInt32("month");
            if (year == 0 || month == 0)
                throw new Exception("MSG_YEAR_OR_MONTH_INVALID");

            /* 3. Kiểm tra thư mục */
            string folder = Path.Combine(RootFolder, DocumentFolder, ModuleName, year.ToString(), month.ToString("00"));
            Directory.CreateDirectory(folder);
            /* 4. Upload */
            var Files = request.Form.Files;
            foreach (var file in Files)
            {
                string filePath = string.Empty;
                try
                {
                    using (var fs = file.OpenReadStream())
                    {

                        filePath = Path.Combine(folder, Path.GetFileName(file.FileName));
                        using var os = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None, bufferSize: 4096, useAsync: true);
                        {
                            await fs.CopyToAsync(os);
                        }
                        uploadDetails.Add(new { file.FileName, Status = "Success", FilePath = filePath });
                    }
                }
                catch (Exception fex)
                {
                    // Nếu 1 file lỗi, thêm vào Details với trạng thái Error
                    uploadDetails.Add(new { file.FileName, Status = "Error", Error = fex.Message, FilePath = filePath });
                }
            }
            return uploadDetails;
        }

        /// <summary>
        /// TransmitFileAsync: Hàm đọc hoặc download file tùy chỉnh. Cho phép override tại tầng nghiệp vụ
        /// </summary>
        /// <param name="module"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public virtual async Task<FileInfo> TransmitFileAsync(string module, HttpRequest request)
        {
            /* 1. Lấy data từ request */
            int year = request.ToInt32("year");
            int month = request.ToInt32("month");
            string fileName = request.ToText("fileName");
            if (year == 0 || month == 0 || string.IsNullOrWhiteSpace(fileName))
                throw new ArgumentException("MSG_ARGUMENT_INVALID");

            /* 2. Kiểm tra thư mục */
            string folder = Path.Combine(RootFolder, DocumentFolder, ModuleName, year.ToString(), month.ToString("00"));
            Directory.CreateDirectory(folder);

            string filePath = Path.Combine(folder, fileName);
            FileInfo fileInfo = new FileInfo(filePath);
            if (!fileInfo.Exists)
            {
                throw new FileNotFoundException("MSG_FILE_NOT_FOUND");
            }
            return fileInfo;
        }

        public virtual async Task<FileInfo> TransmitFileAsync(ClaimsPrincipal principal)
        {
            /* 1. Lấy data từ request */
            string? module = principal.FindFirst("module")?.Value;
            int year = int.Parse(principal.FindFirst("year")?.Value ?? "0");
            int month = int.Parse(principal.FindFirst("month")?.Value ?? "0");
            string fileName = principal.FindFirst("fileName")?.Value ?? string.Empty;
            if (year == 0 || month == 0 || string.IsNullOrWhiteSpace(fileName))
                throw new ArgumentException("MSG_ARGUMENT_INVALID");

            /* 2. Kiểm tra thư mục */
            string folder = Path.Combine(RootFolder, DocumentFolder, ModuleName, year.ToString(), month.ToString("00"));
            Directory.CreateDirectory(folder);

            string filePath = Path.Combine(folder, fileName);
            FileInfo fileInfo = new FileInfo(filePath);
            if (!fileInfo.Exists)
            {
                throw new FileNotFoundException("MSG_FILE_NOT_FOUND");
            }

            return fileInfo;
        }
    }
}
