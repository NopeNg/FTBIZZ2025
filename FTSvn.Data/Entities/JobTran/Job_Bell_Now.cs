using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTSvn.Data.Entities.JobTran
{
    [Table("JOB_TRAN_FILE_ATTACH")]
    public class Job_Bell_Now
    {
        /// <summary>
        /// Mã chính của bảng: ID = FR_KEY_REFERENCE + JOB_TRAN_ID
        /// </summary>
        [Key] public string ID { get; set; } = string.Empty;
        /// <summary>
        /// Mã khóa ngoại liên kết đến bảng đơn từ công việc
        /// </summary>
        public string FR_KEY_REFERENCE { get; set; } = string.Empty;
        /// <summary>
        /// Mã nghiệp vụ công việc
        /// </summary>
        public string JOB_TRAN_ID { get; set; } = string.Empty;
        /// <summary>
        /// Mã người nhân viên được nói tới trong đơn
        /// </summary>
        public string EMPLOYEE_ID { get; set; } = string.Empty;
        /// <summary>
        /// Ngày tạo đơn lần đầu tiên
        /// </summary>
        public DateTime JOB_TRAN_DATE { get; set; } = DateTime.MinValue;
        /// <summary>
        /// Ghi chú tiêu đề khi tạo đơn lần đầu tiên
        /// </summary>
        public string JOB_COMMENT { get; set; } = string.Empty;
        /// <summary>
        /// (LIST_VIEW) Danh sách người nhận được phép xem thông báo này
        /// </summary>
        public string LIST_VIEW { get; set; } = string.Empty;
        /// <summary>
        /// (LIST_EXCLUDE) Danh sách người nhận bị loại trừ khỏi view, không được xem
        /// </summary>
        public string LIST_EXCLUDE { get; set; } = string.Empty;
        /// <summary>
        /// (LIST_ATTENDED) Đối tượng liên quan, người tham gia, trỏ vào màn hình đăng ký (không phải người ktra, người duyệt).
        /// </summary>
        public string LIST_ATTENDED { get; set; } = string.Empty;
        /// <summary>
        /// Mã nhân viên chuyển giao (EMPLOYEE_ID_TRANSF) để xác định người gửi đơn
        /// </summary>
        public string EMPLOYEE_ID_TRANSF { get; set; } = string.Empty;
        /// <summary>
        /// Mã bước công việc (STEP_ID) để xác định bước kế tiếp trong quy trình công việc.
        /// </summary>
        public int STEP_ID { get; set; } = 0;
        /// <summary>
        /// Mã nhân viên được giao (EMPLOYEE_ID_ASSIGN) để chỉ định người nhận tin nhắn
        /// </summary>
        public string EMPLOYEE_ID_ASSIGN { get; set; } = string.Empty;
        /// <summary>
        /// Mã nhân viên bước công việc (STEP_EMPLOYEE_ID) để xác định nhân viên chịu trách nhiệm cho bước công việc cụ thể.
        /// </summary>
        public string STEP_EMPLOYEE_ID { get; set; } = string.Empty;
        /// <summary>
        /// Ngày công việc (JOB_DATE) để ghi lại thời điểm công việc được tạo hoặc thực hiện.
        /// </summary>
        public DateTime JOB_DATE { get; set; } = DateTime.Now;
        /// <summary>
        /// Thông điệp công việc (JOB_MSG) để lưu trữ thông tin liên quan đến công việc.
        /// </summary>
        public string JOB_MSG { get; set; } = string.Empty;
        /// <summary>
        /// Trạng thái giao dịch công việc (JOB_TRAN_STATUS_ID) để xác định trạng thái hiện tại của giao dịch công việc.
        /// </summary>
        public string JOB_TRAN_STATUS_ID { get; set; } = string.Empty;
        /// <summary>
        /// Loại kế hoạch (TYPE_PLAN) dùng để phân biệt các loại khác nhau trong hệ thống.
        /// </summary>
        public string TYPE_PLAN { get; set; } = string.Empty;
    }
}
