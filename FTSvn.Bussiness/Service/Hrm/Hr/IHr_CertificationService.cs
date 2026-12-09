using FluentFTP;
using FTSvn.Bussiness.Service.Sys;
using FTSvn.Data.Entities.Hrm.Hr;
using FTSvn.Data.Entities.JobTran;
using FTSvn.Data.Repositories.Hrm.Hr;
using Main;
using Main.Extensions;
using MapsterMapper;
using Share.Hrm.Hr;
using Share.Incosaf;

namespace FTSvn.Bussiness.Service.Hrm.Hr
{
    public interface IHr_CertificationService : IService<Hr_Certification>
    {
        Task<List<Employee_Certification_Model>>GetEmployeeCertificationAsync(string employeeId);
        /// <summary>
        /// Hàm lấy tên file trong bảng Hr_Document_Filestream và download xem file trong Ftp
        /// </summary>
        /// <param name="id"></param>
        /// <param name="docType"></param>
        /// <returns></returns>
        Task<(FtpClient client, Stream FileStream, string ContentType, string FileName)> DownloadAttachAsync(string id, string docType = "HR_CERTIFICATION");
    }
    public class Hr_CertificationService : Service<Hr_Certification>, IHr_CertificationService
    {
        private readonly IHr_CertificationRepository _repo;
        private readonly IHr_Document_FilestreamRepository _docfsRepo;
        private readonly IFtpService _ftp;
        public Hr_CertificationService(IHr_CertificationRepository repository, IMapper mapper, 
            IFtpService ftp,
            IHr_Document_FilestreamRepository docfsRepo) : base(repository, mapper)
        {
            _repo = repository;
            _ftp = ftp;
            _docfsRepo = docfsRepo;
        }
        public async Task<List<Employee_Certification_Model>> GetEmployeeCertificationAsync(string employeeId)
        {
            if (string.IsNullOrWhiteSpace(employeeId)) throw new ArgumentException(TranslateSys("MSG_ARGUMENT_INVALID", "Chưa truyền tham số ") + nameof(employeeId));
            return await _repo.GetEmployeeCertificationAsync(employeeId);
        }
        
        public async Task<(FtpClient client, Stream FileStream, string ContentType, string FileName)> DownloadAttachAsync(string id, string docType = "HR_CERTIFICATION")
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentNullException(nameof(id), TranslateSys("MSG_ARGUMENT_INVALID", "Chưa truyền tham số ") + nameof(id));

            var attach = await _docfsRepo.GetByFrkeyAndDocType(docType, new Guid(id));
            if (attach == null)
                throw new FileNotFoundException(TranslateSys("MSG_FILE_NOT_FOUND", "Không tìm thấy tệp"));

            if (string.IsNullOrWhiteSpace(attach.FILE_TYPE))
            {
                throw new FileNotFoundException(TranslateSys("MSG_FILE_NAME_PATH_NOT_FOUND", "Không tìm thấy đường dẫn"));
            }
            string filennName = attach.NAME_FILE + attach.FILE_TYPE;
            string relativePath = attach.NAME_FILE_FTP;
            // Xử lý loại bỏ tiền tố ftp:// hoặc ftps:// và host nếu lỡ nhập nhầm
            if (!string.IsNullOrWhiteSpace(relativePath))
            {
                // Thử parse xem nó có phải là một URL tuyệt đối (có chứa scheme như ftp://, http://, v.v.) hay không
                if (Uri.TryCreate(relativePath, UriKind.Absolute, out var parsedUri))
                {
                    // Nếu có, tự động lấy phần đường dẫn tuyệt đối bỏ qua host/scheme
                    relativePath = parsedUri.AbsolutePath;
                }
            }

            int storage = _systemVar.list.GetValue<int>("STORAGE_CONFIG_WEB", 0);
            if(storage == 2)
            {
                /* storage == 2 là sử dùng lưu trữ bằng Ftp server */
                var download = await _ftp.DownloadAsync(relativePath);
                return (download.client, download.ftpStream, _ftp.GetContentType(filennName), filennName);
            }

            return (null!, Stream.Null, _ftp.GetContentType(filennName), filennName);
        }

    }
}