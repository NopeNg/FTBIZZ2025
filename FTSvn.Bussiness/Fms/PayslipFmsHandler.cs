using Main.Extensions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.WebUtilities;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace FTSvn.Bussiness.Fms
{
    public class PayslipFmsHandler : BaseFmsHandler
    {
        public override string ModuleName => "payslip";
        public override async Task<List<object>> SaveFileAsync(string module, HttpRequest request)
        {
            var uploadDetails = new List<object>();

            if (request.Form.Files.Count == 0)
                throw new Exception("MSG_NO_FILE_FOUND");

            // 3. Lấy metadata từ Dictionary đã quét được
            int year = request.ToInt32("year");
            int month = request.ToInt32("month");
            if (year == 0 || month == 0)
                throw new Exception("MSG_YEAR_OR_MONTH_INVALID");

            /* 4. Kiểm tra thư mục */
            string folder = Path.Combine(RootFolder, DocumentFolder, ModuleName, year.ToString(), month.ToString("00"));
            Directory.CreateDirectory(folder);
            /* 5. Upload */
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
        public override async Task<FileInfo> TransmitFileAsync(string module, HttpRequest request)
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
                throw new FileNotFoundException("MSG_ARGUMENT_INVALID");
            }

            return fileInfo;
        }
        /// <summary>
        /// TransmitFileAsync: Hàm đọc hoặc download file tùy chỉnh theo Claims. Cho phép override tại tầng nghiệp vụ
        /// </summary>
        /// <param name="principal"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="FileNotFoundException"></exception>
        public override async Task<FileInfo> TransmitFileAsync(ClaimsPrincipal principal)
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
                throw new FileNotFoundException("MSG_ARGUMENT_INVALID");
            }
            return fileInfo;
        }

    }
}
