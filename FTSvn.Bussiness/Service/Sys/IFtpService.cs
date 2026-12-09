using FirebaseAdmin.Messaging;
using FluentFTP;
using FTSvn.Bussiness.Cache;
using FTSvn.Bussiness.Service.Auth;
using FTSvn.Bussiness.Service.JobTran;
using FTSvn.Data.Entities.JobTran;
using FTSvn.Data.Entities.Log;
using Main;
using Main.Extensions;
using Main.Utilities;
using MapsterMapper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Org.BouncyCastle.Ocsp;
using Share.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using static System.Net.WebRequestMethods;

namespace FTSvn.Bussiness.Service.Sys
{
    public interface IFtpService
    {
        bool IsLive { get; }
        string FtpLocalFolder { get; }
        string GetContentType(string fileName);
        (bool success, string? message, string? error, string? inner_error, int? count, string[]? items, List<string> ftp_logs) TestFtpConnect();
        Task<List<(bool IsSuccess, string FilePath, string FileName)>> UploadAsync(string tranId, IFormFileCollection files);
        Task<(int result, List<Job_Tran_File_Attach> Attachs)> AttachAsync(string frkey, string tranId, IFormFileCollection files);
        Task<List<object>> GetAttachAsync(string frkey, string tranId, string viewUrl = "", string downloadUrl = "");
        Task<(Stream ftpStream, FtpClient client)> DownloadAsync(string relativePath);
        Task<(FtpClient client, Stream FileStream, string ContentType, string FileName)> DownloadAttachAsync(string id);
        Task<(FileInfo fileInfo, string FileName)> DownloadLocalAttachAsync(string id);
        Task DeleteAsync(string fileUri);
        Task<FileDeleteResult> DeleteAsync(FileDeleteRequest item);
        Task<List<FileDeleteResult>> DeleteAsync(List<FileDeleteRequest> items);
        Task<List<FileDeleteResult>> DeleteAttachAsync(List<FileDeleteRequest> items);
        Task<List<FileDeleteResult>> DeleteAttachByIds(string[] prkeys, DbTransaction tran);
        Task<List<FileDeleteResult>> DeleteAttachByFrKey(string listfrkey, string tranId, DbTransaction tran);
    }
    public class FtpService : IFtpService
    {
        private readonly SystemVar _systemVar;
        private readonly IWebHostEnvironment _env;
        private readonly IJT_File_AttachService _attachService;
        private readonly string _ftpRoot;
        private readonly string _ftpURI;
        private readonly string _ftpUserID;
        private readonly string _ftpPassword;
        private readonly string _ftpHostView;
        private readonly string _ftpLocalFolder;
        private readonly bool _ftpSSL;
        private readonly bool _ftpTLS;
        private DateTime DateToday => DateTime.Today;
        private string FolderDate => DateToday.ToString("yyyy_MM_dd");
        private string FolderYear => DateToday.ToString("yyyy");
        private string FolderMonth => DateToday.ToString("MM");
        private string FolderDay => DateToday.ToString("dd");
        public bool IsLive => IsConnect();
        public string FtpLocalFolder => _ftpLocalFolder;

        public FtpService(IWebHostEnvironment env, IJT_File_AttachService attachService)
        {
            _env = env;
            _attachService = attachService;
            _systemVar = attachService._systemVar;
            _ftpRoot = _systemVar.list.GetValue<string>("FTP_ROOT", "JOB_TRAN_FILE_ATTACH");
            _ftpURI = _systemVar.list.GetValue("FTP_URI", string.Empty);
            _ftpUserID = _systemVar.list.GetValue("FTP_USER_ID", string.Empty);
            _ftpPassword = Functions.Decrypt(_systemVar.list.GetValue<string>("FTP_PASSWORD"));
            _ftpHostView = _systemVar.list.GetValue<string>("FTP_HOST_VIEW");
            _ftpLocalFolder = _systemVar.list.GetValue<string>("FTP_LOCAL_FOLDER");
            _ftpSSL = _systemVar.list.GetValue<bool>("FTP_SSL_ENABLE");
            _ftpTLS = _systemVar.list.GetValue<bool>("FTP_TLS_ENABLE");
        }

        #region Hàm Helper Hỗ trợ
        /// <summary>
        /// Hàm qui tắc đặt thư mục lưu trữ
        /// </summary>
        /// <param name="tranId"></param>
        /// <param name="fileName"></param>
        /// <returns></returns>
        private string GetRelativePath(string tranId, string fileName)
        {
            string folder = $"/{_ftpRoot}/{tranId}/{FolderYear}/{FolderMonth}/{FolderDay}";
            if (!string.IsNullOrWhiteSpace(fileName))
            {
                return $"{folder}/{fileName}";
            }
            return folder;
        }
        /// <summary>
        /// Đổi tên file bằng cách ghép Guid với đuôi file gốc
        /// </summary>
        private static string ChangeFileName(Guid guid, string fileName)
        {
            int idxEx = fileName.LastIndexOf('.');
            if (idxEx < 0) return guid.ToString(); // Trường hợp file không có phần mở rộng
            return guid.ToString() + fileName.Substring(idxEx);
        }
        /// <summary>
        /// Hàm check nhanh đuôi ảnh
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        private bool IsImageFile(string fileName)
        {
            var ext = Path.GetExtension(fileName)?.ToLowerInvariant();
            return ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".webp" || ext == ".gif";
        }
        /// <summary>
        /// Hàm map đuôi file ra ContentType chuẩn
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public string GetContentType(string fileName)
        {
            var ext = Path.GetExtension(fileName)?.ToLowerInvariant();
            return ext switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".webp" => "image/webp",
                ".pdf" => "application/pdf",
                ".txt" => "text/plain",
                _ => "application/octet-stream"
            };
        }
        /// <summary>
        /// Hàm check đuôi file trả ra cho phép xem trước hay không (true/false)
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        private bool IsPreviewable(string fileName)
        {
            var ext = Path.GetExtension(fileName)?.ToLowerInvariant();
            return ext switch
            {
                ".jpg" or ".jpeg" or ".png" or ".webp" or ".gif" => true, // Ảnh: OK
                ".pdf" => true,                                           // PDF: OK
                ".txt" => true,                                           // Text: OK, trình duyệt đọc ngon lành!
                _ => false                                                // Word, Excel, Zip... thì vẫn cho bằng rỗng
            };
        }
        #endregion

        #region Hàm Hàm việc với Fluent FTP
        public (bool success, string? message, 
            string? error, string? inner_error, 
            int? count, string[]? items, 
            List<string> ftp_logs) 
            TestFtpConnect()
        {
            var logs = new List<string>();

            try
            {
                // Kiểm tra xem biến _ftpURI có bị null không
                if (string.IsNullOrEmpty(_ftpURI))
                {
                    logs.Add("[Error] Biến _ftpURI đang bị null hoặc rỗng!");
                    throw new ArgumentNullException(nameof(_ftpURI), "Cấu hình _ftpURI chưa được khởi tạo!");
                }

                var uri = new Uri(_ftpURI);
                logs.Add("uri.Host:" + uri.Host);
                logs.Add("uri.Port:" + uri.Port.ToString());
                logs.Add("_ftpUserID:" + _ftpUserID);

                // Khởi động FtpClient đúng chuẩn với host, user, pass, port
                using var client = new FtpClient(uri.Host, _ftpUserID, _ftpPassword, uri.Port);

                // Bắt log để hứng toàn bộ quá trình trao đổi với FileZilla Server
                client.LegacyLogger = (level, message) => {
                    logs.Add($"[{level}] {message}");
                };

                // BẮT BUỘC: Cấu hình mã hóa Explicit giống hệt lệnh curl có --ssl-reqd
                client.Config.EncryptionMode = FtpEncryptionMode.Explicit;
                // Bỏ qua kiểm tra chứng chỉ tự ký để không bị Schannel hay .NET chặn ngang
                client.Config.ValidateAnyCertificate = true;
                client.ValidateCertificate += (control, e) => {
                    e.Accept = true;
                };

                // Cấu hình tối ưu kết nối PASV và timeout
                client.Config.DataConnectionType = FtpDataConnectionType.PASV;
                client.Config.ConnectTimeout = 20000;
                client.Config.ReadTimeout = 20000;

                // Kết nối
                client.Connect();

                // Chỉ gọi liệt kê thư mục để test tốc độ và quyền
                var items = client.GetListing("/");

                // Lấy tên các file/thư mục cơ bản để trả về xem thử
                var fileNames = items.Select(x => x.FullName).ToArray();

                client.Disconnect();

                return (true, "Kết nối và liệt kê thư mục thành công!", string.Empty, string.Empty, fileNames.Length, fileNames, logs);
            }
            catch (Exception ex)
            {
                return (false, string.Empty, ex.Message, ex.InnerException?.Message, null, null, logs);
            }
        }
        /// <summary>
        /// Hàm Tạo FtpClient
        /// </summary>
        /// <returns></returns>
        private FtpClient CreateFtpClient()
        {
            // Phân tích URI để lấy host, port nếu _ftpURI có dạng ftp://192.168.1.206:212
            var uri = new Uri(_ftpURI);
            var client = new FtpClient(uri.Host, _ftpUserID, _ftpPassword, uri.Port);

            // Cấu hình Explicit SSL/TLS
            if (_ftpSSL)
            {
                // BẮT BUỘC: Cấu hình mã hóa Explicit giống hệt lệnh curl có --ssl-reqd
                client.Config.EncryptionMode = FtpEncryptionMode.Explicit;
                // Bỏ qua kiểm tra chứng chỉ tự ký để không bị Schannel hay .NET chặn ngang
                client.Config.ValidateAnyCertificate = true;
                client.ValidateCertificate += (control, e) => {
                    e.Accept = true;
                };
            }

            // Cấu hình tối ưu kết nối PASV và timeout
            client.Config.DataConnectionType = FtpDataConnectionType.PASV;
            client.Config.ConnectTimeout = 20000;
            client.Config.ReadTimeout = 20000;

            return client;
        }
        /// <summary>
        /// Hàm kiểm tra kết nối Ftp
        /// </summary>
        /// <returns></returns>
        private bool IsConnect()
        {
            if (string.IsNullOrWhiteSpace(_ftpURI)) return false;

            try
            {
                using var client = CreateFtpClient();

                client.Connect();

                return client.IsConnected;
            }
            catch (Exception ex)
            {
                _ = _attachService.ErrorLogging(new Error_Log
                {
                    ERROR_ID = "FTP",
                    ERROR_TRAN = "IsConnect",
                    ERROR_MESSAGE = ex.Message
                });
                return false;
            }
        }
        /// <summary>
        /// Hàm Kiểm tra sự tồn tại tệp
        /// </summary>
        /// <param name="ftpFile"></param>
        /// <returns></returns>
        private bool IsExistFile(string ftpFile)
        {
            try
            {
                // Phân tích URI để lấy đường dẫn file bên trong (ví dụ: /folder/filename.ext)
                var uri = new Uri(ftpFile);
                string filePath = uri.AbsolutePath;

                using var client = CreateFtpClient();
                client.Connect();
                return client.FileExists(filePath);
            }
            catch (Exception ex)
            {
                _ = _attachService.ErrorLogging(new Error_Log
                {
                    ERROR_ID = "FTP",
                    ERROR_TRAN = "IsExistFile",
                    ERROR_MESSAGE = ex.Message
                });
                return false;
            }
        }
        /// <summary>
        /// Hàm Kiểm tra sự tồn tại thư mục
        /// </summary>
        /// <param name="ftpFolder"></param>
        /// <returns></returns>
        private bool IsExistDir(string ftpFolder)
        {
            try
            {
                // Phân tích URI để lấy đường dẫn thư mục bên trong
                var uri = new Uri(ftpFolder);
                string dirPath = uri.AbsolutePath;

                using var client = CreateFtpClient();
                client.Connect();
                return client.DirectoryExists(dirPath);
            }
            catch (Exception ex)
            {
                _ = _attachService.ErrorLogging(new Error_Log
                {
                    ERROR_ID = "FTP",
                    ERROR_TRAN = "IsExistDir",
                    ERROR_MESSAGE = ex.Message
                });
                return false;
            }
        }
        /// <summary>
        /// Tạo đường dẫn tương đối để lưu Database (từ _ftpRoot trở xuống)
        /// </summary>
        private string CreateDirByTran(string tranId)
        {
            // Gọi GetRelativePath với fileName là rỗng để lấy đường dẫn thư mục cần tạo
            string relativePath = GetRelativePath(tranId, string.Empty);

            try
            {
                using var client = CreateFtpClient();
                client.Connect();
                // FluentFTP tự động lo việc tạo toàn bộ các cấp thư mục cha/con từ root tới ngày
                client.CreateDirectory(relativePath);
            }
            catch (Exception ex)
            {
                _ = _attachService.ErrorLogging(new Error_Log
                {
                    ERROR_ID = "FTP",
                    ERROR_TRAN = "CombinePath",
                    ERROR_MESSAGE = ex.Message
                });
            }
            // Trả về đường dẫn tương đối cho việc upload file
            return relativePath;
        }
        /// <summary>
        /// Sinh tự động Và kiểm tra tồn tại tên file dự kiến không bị trùng lặp trên FTP
        /// </summary>
        private (string filename, string relativeFilePath) NewGuidFile(string tranId, string pureFileName)
        {
            string filename = pureFileName;
            bool isExist = true;

            string ftpPath = CreateDirByTran(tranId);
            string relativeFilePath = string.Empty;
            while (isExist)
            {
                Guid randomGuid = Guid.CreateVersion7();
                filename = ChangeFileName(randomGuid, pureFileName);

                relativeFilePath = $"{ftpPath.TrimEnd('/')}/{filename}";
                isExist = IsExistFile(relativeFilePath);
            }
            return (filename, relativeFilePath);
        }

        /// <summary>
        /// Hàm upload đơn cho từng file
        /// </summary>
        /// <param name="tranId"></param>
        /// <param name="file"></param>
        /// <returns></returns>
        private async Task<(bool IsSuccess, string FilePath, string FileName)> UploadAsync(string tranId, IFormFile? file)
        {
            if (file == null || file.Length == 0) return (false, string.Empty, string.Empty);

            string pureFileName = Path.GetFileName(file.FileName);
            try
            {
                // 1. Sinh tên file độc nhất và tạo thư mục tự động
                var (uniqueFileName, relativePath) = NewGuidFile(tranId, pureFileName);

                // 2. Kết nối và upload bằng FluentFTP chuẩn đồng bộ
                using var client = CreateFtpClient();
                client.Connect();
                bool isSuccess = false;

                using var fileStream = file.OpenReadStream();
                var status = client.UploadStream(fileStream, relativePath, FtpRemoteExists.Overwrite, true);
                isSuccess = (status == FtpStatus.Success);

                return (isSuccess, isSuccess ? relativePath : string.Empty, pureFileName);

            }
            catch (Exception ex)
            {
                _ = _attachService.ErrorLogging(new Error_Log
                {
                    ERROR_ID = "FTP",
                    ERROR_TRAN = "Upload",
                    ERROR_MESSAGE = ex.Message
                });

                return (false, string.Empty, pureFileName);
            }
        }

        /// <summary>
        /// Hàm upload với danh sách nhiều file 
        /// </summary>
        /// <param name="tranId"></param>
        /// <param name="files"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<List<(bool IsSuccess, string FilePath, string FileName)>> UploadAsync(string tranId, IFormFileCollection files)
        {
            if (string.IsNullOrWhiteSpace(tranId))
                throw new Exception(_attachService.TranslateSys("MSG_TRAN_ID_INVALID", "Chưa truyền TRAN_ID"));
            if (files is null || files.Count == 0)
                throw new Exception(_attachService.TranslateSys("MSG_FILE_INVALID", "Chưa truyền File vào"));
            if (!IsLive)
                throw new Exception(_attachService.TranslateSys("MSG_FTP_DISCONNECT", "Không thể kết nối đến máy chủ FTP!"));

            var uploadResults = new List<(bool IsSuccess, string FilePath, string FileName)>();

            foreach (var file in files)
            {
                // Gọi hàm đơn đã viết sẵn, nó tự lo việc upload và sinh đường dẫn tương đối
                var result = await UploadAsync(tranId, file);
                uploadResults.Add(result);
            }

            return uploadResults;
        }

        /// <summary>
        /// Hàm chuyên dụng chỉ để kết nối FTP và kéo Stream về dựa vào đường dẫn tương đối
        /// </summary>
        public async Task<(Stream ftpStream, FtpClient client)> DownloadAsync(string relativePath)
        {
            // Tạo client kết nối,
            // Lưu ý quan trọng: Hàm không cho phép đóng client do phải stream qua mạng.
            // Hàm đóng client chỉ được phép đóng trong tầng Controller.
            // Cấm tiệt bất kỳ ai sửa chữa hàm này.
            var client = CreateFtpClient();
            try
            {
                client.Connect();
                // Mở stream đọc file từ FTP (FluentFTP hỗ trợ mở stream trực tiếp cực kỳ mượt)
                // Lưu ý: Stream trả về cần được dispose ở tầng gọi hàm (hoặc dùng using ở nơi sử dụng)
                var stream = client.OpenRead(relativePath.TrimStart('/'));
                return (stream, client);
            }
            catch (Exception ex)
            {
                // Nếu lỗi mở stream thì nhớ disconnect client luôn để tránh treo kết nối
                client.Disconnect();
                client.Dispose();

                _ = _attachService.ErrorLogging(new Error_Log
                {
                    ERROR_ID = "FTP",
                    ERROR_TRAN = "Download",
                    ERROR_MESSAGE = ex.Message
                });

                throw;
            }
        }
        /// <summary>
        /// Hàm xóa file trên FTP dựa vào đường dẫn tương đối
        /// </summary>
        public async Task DeleteAsync(string relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
                throw new ArgumentException("Đường dẫn file trống.", nameof(relativePath));

            using (var client = CreateFtpClient())
            {
                client.Connect();

                // Xóa file theo đường dẫn tương đối (chuẩn hóa bỏ dấu / ở đầu nếu cần)
                client.DeleteFile(relativePath.TrimStart('/'));

                client.Disconnect();
            }
            await Task.CompletedTask;
        }
        public async Task<FileDeleteResult> DeleteAsync(FileDeleteRequest item)
        {
            FileDeleteResult result = new()
            {
                Id = item.Id,
                FilePath = item.FilePath,
            };
            try
            {
                // Gọi hàm lõi truyền đường dẫn
                await DeleteAsync(item.FilePath);

                result.IsDeleted = true;
                result.Error = string.Empty;
            }
            catch (Exception ex)
            {
                result.IsDeleted = false;
                result.Error = ex.Message;
            }
            return result;
        }
        public async Task<List<FileDeleteResult>> DeleteAsync(List<FileDeleteRequest> items)
        {
            var allResults = new List<FileDeleteResult>();
            // Chia danh sách thành các nhóm nhỏ, mỗi nhóm tối đa 10 file chạy song song
            // Ông có thể điều chỉnh số 10 tùy theo sức chịu đựng của FTP Server (thường từ 10 đến 20 là đẹp)
            var batches = items.Chunk(10);
            foreach (var batch in batches)
            {
                // Tạo task cho nhóm hiện tại
                var batchTasks = batch.Select(item => DeleteAsync(item));
                // Chờ nhóm hiện tại hoàn tất rồi mới chạy tiếp nhóm tiếp theo
                var batchResults = await Task.WhenAll(batchTasks);
                // Gom kết quả lại
                allResults.AddRange(batchResults);
            }
            return allResults;
        }
        #endregion

        #region Bảng JOB_TRAN_FILE_ATTACH: Upload, Download, View 
        /// <summary>
        /// Hàm vùa upload vừa lưu ds vào database
        /// </summary>
        /// <param name="frkey"></param>
        /// <param name="tranId"></param>
        /// <param name="files"></param>
        /// <returns></returns>
        public async Task<(int result, List<Job_Tran_File_Attach> Attachs)> AttachAsync(string frkey, string tranId, IFormFileCollection files)
        {
            if (string.IsNullOrWhiteSpace(frkey))
                throw new ArgumentNullException(nameof(frkey), _attachService.TranslateSys("MSG_ARGUMENT_INVALID", "Chưa truyền tham số ") + nameof(frkey));
            if (string.IsNullOrWhiteSpace(tranId))
                throw new ArgumentNullException(nameof(tranId), _attachService.TranslateSys("MSG_ARGUMENT_INVALID", "Chưa truyền tham số ") + nameof(tranId));
            if (files == null || files.Count == 0)
                throw new ArgumentNullException(nameof(files), _attachService.TranslateSys("MSG_ARGUMENT_INVALID", "Chưa truyền tham số ") + nameof(files));

            List<Job_Tran_File_Attach> Attachs = new();
            var list = await this.UploadAsync(tranId, files);
            foreach (var rs in list)
            {
                if (rs.IsSuccess)
                {
                    // Cắt lấy tên file từ đường dẫn tương đối (ví dụ: lấy ra guid_tenfile.jpg hoặc file name tùy ý)
                    string fileName = Path.GetFileName(rs.FilePath);
                    var row = await _attachService.NewRow<Job_Tran_File_Attach>();
                    {
                        row.PR_KEY = Guid.CreateVersion7();
                        row.FR_KEY = Guid.Empty;
                        row.FR_KEY_REFERENCE = frkey;
                        row.JOB_TRAN_ID = tranId;
                        row.JOB_RQ_ATTACH_DATE = DateTime.Now;
                        row.EMPLOYEE_ID = UserContext.employeeId;
                        row.FILE_NAME = rs.FileName;
                        row.FILE_NAME_PATH = rs.FilePath;
                        row.USER_ID = UserContext.userId;
                        row.ORGANIZATION_ID = UserContext.orgId;
                        row.ACTIVE = 1;
                        row.DESCRIPTION = _attachService.Translate("JOB_TRAN_FILE_ATTACH", "DESCRIPTION", "Mô tả...");
                    }
                    Attachs.Add(row);
                }
            }
            int result = await _attachService.Create(Attachs);
            if (result <= 0)
            {
                throw new Exception(_attachService.TranslateSys("MSG_JT_FILE_ATTACH_FAIL", "Cập nhật bảng đính kèm thất bại") + nameof(files));
            }

            return (result, Attachs);
        }
        /// <summary>
        /// Hàm lấy danh sách trong database Job_Tran_File_Attach
        /// </summary>
        /// <param name="frkey"></param>
        /// <param name="tranId"></param>
        /// <param name="viewUrl"></param>
        /// <returns></returns>
        public async Task<List<object>> GetAttachAsync(string frkey, string tranId, string viewUrl = "", string downloadUrl = "")
        {
            if (string.IsNullOrWhiteSpace(frkey))
                throw new ArgumentNullException(nameof(frkey), _attachService.TranslateSys("MSG_ARGUMENT_INVALID", "Chưa truyền tham số ") + nameof(frkey));
            if (string.IsNullOrWhiteSpace(tranId))
                throw new ArgumentNullException(nameof(tranId), _attachService.TranslateSys("MSG_ARGUMENT_INVALID", "Chưa truyền tham số ") + nameof(tranId));

            var attachs = await _attachService.GetFileAttachAsync(frkey, tranId);

            return attachs.Select(x => new
            {
                id = x.PR_KEY,
                frkeyRef = x.FR_KEY_REFERENCE,
                tranId = x.JOB_TRAN_ID,
                attachDate = x.JOB_RQ_ATTACH_DATE,
                fileName = x.FILE_NAME,
                filePath = x.FILE_NAME_PATH,
                fileExtension = Path.GetExtension(x.FILE_NAME)?.ToLowerInvariant(),
                isImage = IsImageFile(x.FILE_NAME),
                hostViewUrl = string.IsNullOrWhiteSpace(_ftpHostView) ? string.Empty : $"/{_ftpHostView.Trim('/')}/{x.FILE_NAME_PATH}",
                // Tạo sẵn đường dẫn API Preview (ví dụ gọi đến API Download/View bên dưới)
                PreviewUrl = IsPreviewable(x.FILE_NAME) ? $"/{viewUrl.Trim('/')}/{x.PR_KEY}" : string.Empty,
                DownloadUrl = $"/{downloadUrl.Trim('/')}/{x.PR_KEY}"
            }).ToList<object>();
        }
        /// <summary>
        /// Hàm lấy tên file trong bảng Job_Tran_File_Attach và download xem file trong Ftp
        /// </summary>
        /// <param name="id"></param>
        /// <param name="viewUrl"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="FileNotFoundException"></exception>
        public async Task<(FtpClient client, Stream FileStream, string ContentType, string FileName)> DownloadAttachAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentNullException(nameof(id), _attachService.TranslateSys("MSG_ARGUMENT_INVALID", "Chưa truyền tham số ") + nameof(id));

            var attach = await _attachService.GetById<Job_Tran_File_Attach>(id);
            if (attach == null)
                throw new FileNotFoundException(_attachService.TranslateSys("MSG_FILE_NOT_FOUND", "Không tìm thấy tệp"));

            if (string.IsNullOrWhiteSpace(attach.FILE_NAME_PATH))
            {
                throw new FileNotFoundException(_attachService.TranslateSys("MSG_FILE_NAME_PATH_NOT_FOUND", "Không tìm thấy đường dẫn"));
            }
            // 3. Gọi hàm helper độc lập để kéo Stream từ FTP về
            var ftp = await DownloadAsync(attach.FILE_NAME_PATH);

            return (ftp.client, ftp.ftpStream, GetContentType(attach.FILE_NAME), attach.FILE_NAME);
        }
        /// <summary>
        /// Hàm lấy tên file trong bảng Job_Tran_File_Attach và FilePath để tải trực tiếp từ ổ cứng.
        /// Dùng Trong trường hợp FTP và API cùng chung 1 ổ thì tải trực tiếp mà ko phải qua FTP cho nhanh hơn.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="FileNotFoundException"></exception>
        public async Task<(FileInfo fileInfo, string FileName)> DownloadLocalAttachAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentNullException(nameof(id), _attachService.TranslateSys("MSG_ARGUMENT_INVALID", "Chưa truyền tham số ") + nameof(id));

            var attach = await _attachService.GetById<Job_Tran_File_Attach>(id);
            if (attach == null)
                throw new FileNotFoundException(_attachService.TranslateSys("MSG_FILE_NOT_FOUND", "Không tìm thấy tệp"));

            if (string.IsNullOrWhiteSpace(attach.FILE_NAME_PATH))
            {
                throw new FileNotFoundException(_attachService.TranslateSys("MSG_FILE_NAME_PATH_NOT_FOUND", "Không tìm thấy đường dẫn"));
            }
            // 1. Chuẩn hóa đường dẫn tương đối từ DB: 
            // Cắt bỏ hết dấu '/' hoặc '\' ở đầu để biến nó thành đường dẫn tương đối thuần túy
            var cleanRelativePath = attach.FILE_NAME_PATH.TrimStart('/', '\\')
                                                         .Replace('/', Path.DirectorySeparatorChar)
                                                         .Replace('\\', Path.DirectorySeparatorChar);
            string filePath = Path.Combine(_ftpLocalFolder, cleanRelativePath);
            FileInfo fileInfo = new FileInfo(filePath);
            if (!fileInfo.Exists)
            {
                throw new FileNotFoundException(_attachService.TranslateSys("MSG_FILE_NOT_FOUND", "Không tìm thấy tệp"));
            }
            return (fileInfo, attach.FILE_NAME);
        }

        /// <summary>
        /// Hàm xóa file Ftp và dòng trong bảng Attach
        /// </summary>
        /// <param name="items"></param>
        /// <returns></returns>
        public async Task<List<FileDeleteResult>> DeleteAttachAsync(List<FileDeleteRequest> items)
        {
            // 1. Lọc bỏ các item có Id rỗng (Bỏ qua loại 1)
            var validItems = items.Where(x => !string.IsNullOrWhiteSpace(x.Id)).ToList();
            if (!validItems.Any()) return new List<FileDeleteResult>();

            // 2. Xóa Database trước cho toàn bộ danh sách hợp lệ
            string[] ids = validItems.Select(x => x.Id!).ToArray();
            int count = await _attachService.Delete(ids);

            // 3. Khởi tạo sẵn danh sách kết quả cho toàn bộ item hợp lệ
            var allResults = validItems.Select(x => new FileDeleteResult
            {
                Id = x.Id,
                FilePath = x.FilePath,
                IsDeleted = true,
                Error = string.Empty
            }).ToList();

            // 4. Nếu xóa DB thành công và có file -> Cho FTP chạy ngầm luôn, KHÔNG CẦN AWAIT
            if (count > 0)
            {
                var itemsWithFile = validItems.Where(x => !string.IsNullOrWhiteSpace(x.FilePath)).ToList();

                if (itemsWithFile.Any())
                {
                    // Bỏ await đi, thêm _ = là Xóa ngầm
                    _ = DeleteAsync(itemsWithFile);
                }
            }
            return allResults;
        }
        public async Task<List<FileDeleteResult>> DeleteAttachByIds(string[] prkeys, DbTransaction tran)
        {
            if (prkeys == null || prkeys.Length == 0 || !prkeys.Any(x => !string.IsNullOrWhiteSpace(x)))
                throw new ArgumentNullException(nameof(prkeys), _attachService.TranslateSys("MSG_ARGUMENT_INVALID", "Chưa truyền tham số ") + nameof(prkeys));
            
            string listPrkey = string.Join(",", prkeys);

            string[] prkeysAray = prkeys.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToArray();


            var attachs = await _attachService.GetByIdlist<Job_Tran_File_Attach>(prkeysAray);
            var items = attachs.Select(x => new FileDeleteRequest()
            {
                Id = x.PR_KEY.ToString(),
                FilePath = x.FILE_NAME_PATH,
            }).Where(x => !string.IsNullOrWhiteSpace(x.Id)).ToList();

            string[] ids = items.Select(x => x.Id).ToArray();
            if (ids.Length > 0)
            {
                int count = await _attachService.Delete<Job_Tran_File_Attach>(ids, tran);
                if (count > 0)
                {
                    // Khởi tạo danh sách kết quả trả về ngay lập tức cho client
                    return items.Select(x => new FileDeleteResult
                    {
                        Id = x.Id,
                        FilePath = x.FilePath,
                        IsDeleted = true, // Coi như xong phần DB, FTP chạy ngầm phía sau
                        Error = string.Empty
                    }).ToList();
                }
            }

            return items.Select(x => new FileDeleteResult
            {
                Id = x.Id,
                FilePath = x.FilePath,
                IsDeleted = false,
                Error = string.Empty
            }).ToList();
        }
        /// <summary>
        /// DeleteAttachByFrKey: Hàm này chỉ xóa dòng trong data. File trong FTP sẽ xóa bên ngoài ngay dưới đoạn call hàm này để đảm bảo DbTransaction Commit hoàn tất.
        /// </summary>
        /// <param name="listfrkey"></param>
        /// <param name="tranId"></param>
        /// <param name="tran"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public async Task<List<FileDeleteResult>> DeleteAttachByFrKey(string listfrkey, string tranId, DbTransaction tran)
        {
            if (string.IsNullOrWhiteSpace(listfrkey))
                throw new ArgumentNullException(nameof(listfrkey), _attachService.TranslateSys("MSG_ARGUMENT_INVALID", "Chưa truyền tham số ") + nameof(listfrkey));
            if (string.IsNullOrWhiteSpace(tranId))
                throw new ArgumentNullException(nameof(tranId), _attachService.TranslateSys("MSG_ARGUMENT_INVALID", "Chưa truyền tham số ") + nameof(tranId));
            if (tran is null)
                throw new ArgumentNullException(nameof(tran), _attachService.TranslateSys("MSG_ARGUMENT_INVALID", "Chưa truyền tham số ") + nameof(tran));

            var attachs = await _attachService.GetFileAttachAsync(listfrkey, tranId);
            var items = attachs.Select(x => new FileDeleteRequest()
            {
                Id = x.PR_KEY.ToString(),
                FilePath = x.FILE_NAME_PATH,
            }).Where(x => !string.IsNullOrWhiteSpace(x.Id)).ToList();

            string[] ids = items.Select(x => x.Id).ToArray();
            if (ids.Length > 0)
            {
                int count = await _attachService.Delete<Job_Tran_File_Attach>(ids, tran);
                if (count > 0)
                {
                    // Khởi tạo danh sách kết quả trả về ngay lập tức cho client
                    return items.Select(x => new FileDeleteResult
                    {
                        Id = x.Id,
                        FilePath = x.FilePath,
                        IsDeleted = true, // Coi như xong phần DB, FTP chạy ngầm phía sau
                        Error = string.Empty
                    }).ToList();
                }
            }

            return items.Select(x => new FileDeleteResult
            {
                Id = x.Id,
                FilePath = x.FilePath,
                IsDeleted = false,
                Error = string.Empty
            }).ToList();
        }
        #endregion

    }
}
