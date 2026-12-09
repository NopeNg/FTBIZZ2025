using System.ComponentModel;
using System.Security.Claims;

namespace Share.Constants
{
    public static class ApiPolicy 
    {
        public const string APIFMS = "APIFMS";
        public const string SmartOTP = "SmartOTP";
    }
    public static class ApiClaim
    {
        public static readonly Claim Default = new Claim("IsAuthenticated", "true");
        public static readonly Claim APIFMS = new Claim("apifms_passed", "true");
        public static readonly Claim SmartOTP = new Claim("Password_Passed", "true");
    }
    public static class ApiRoutesHelper
    {
        public static string BuildModuleUrl(this string routeTemplate, string module)
        {
            return routeTemplate.Replace("{module}", module);
        }
        public static string BuildUrl(this string routeTemplate, Dictionary<string, string> parameters)
        {
            string url = routeTemplate;
            foreach (var param in parameters)
            {
                // Thay thế tất cả các placeholder {key} bằng giá trị tương ứng
                url = url.Replace($"{{{param.Key}}}", param.Value);
            }
            return url;
        }
    }
    public static class ApiRoutes
    {
        [Description("Api Upload riêng")]
        public static class Fms
        {
            [Description("Upload File")] public const string Upload = "api/Fms/Upload/{module}";
            [Description("Transmit File")] public const string Transmit = "api/Fms/Transmit";
            [Description("Delete File")] public const string Delete = "api/Fms/Delete";
            [Description("Exists File")] public const string FileExists = "api/Fms/FileExists";
            [Description("Xin cấp token upload & download")] public const string GetFmsToken = "api/Fms/GetFmsToken";
        }

        [Description("Menu ứng dụng di động")]
        public static class MobileMenu
        {
            [Description("Khởi tạo dữ liệu menu")] public const string AddNew = "api/MobileMenu/NewRows";
            [Description("Lấy toàn bộ danh sách menu")] public const string Read = "api/MobileMenu/GetAll";
            [Description("Tạo mới 1 danh sách menu")] public const string Create = "api/MobileMenu/Create";
            [Description("Sửa chữa 1 danh sách menu")] public const string Update = "api/MobileMenu/Update";
            [Description("Cập nhật danh sách menu")] public const string Upsert = "api/MobileMenu/Upsert";
            [Description("Xóa danh sách menu")] public const string Delete = "api/MobileMenu/Delete";
            [Description("Lấy danh sách phân quyền menu cho App mobile")] public const string GetMenuByUserGroup = "api/MobileMenu/GetMenuByUserGroup";
            
        }
        [Description("Phân quyền menu ứng dụng")]
        public static class SecPermission
        {
            [Description("Khởi tạo dl phân quyền menu")] public const string AddNew = "api/Sec_Permission_New/NewRows";
            [Description("Lấy ds phân quyền menu")] public const string Read = "api/Sec_Permission_New/GetAll";
            [Description("Tạo mới 1 phân quyền menu")] public const string Create = "api/Sec_Permission_New/Create";
            [Description("Sửa chữa 1 phân quyền menu")] public const string Update = "api/Sec_Permission_New/Update";
            [Description("Cập nhật ds phân quyền menu")] public const string Upsert = "api/Sec_Permission_New/Upsert";
            [Description("Xóa ds phân quyền menu")] public const string Delete = "api/Sec_Permission_New/Delete";
        }
        
        [Description("Incosaf: khai báo công việc")]
        public static class Incosaf
        {
            [Description("Tải lên tệp đính kèm công việc")] public const string Upload = "api/Incosaf/Upload";
            [Description("Lấy ds tệp đính kèm công việc")] public const string GetAttach = "api/Incosaf/GetAttach";
            [Description("Xem tệp đính kèm công việc")] public const string ViewAttach = "api/Incosaf/ViewAttach";
            [Description("Tải tệp đính kèm công việc")] public const string DownloadAttach = "api/Incosaf/DownloadAttach";
        }
        
        [Description("Bảng: lịch sử đơn")]
        public static class Job_Transaction 
        {
            [Description("danh sách: Lịch sử ghi chú đơn")] public const string GetTransactionProcess = "api/Job_Transaction/GetTransactionProcess";
        }

        [Description("Bảng: danh sách bước duyệt")]
        public static class JT_FrKey_Step
        {
            [Description("danh sách: Hàm lấy bước duyệt theo ID ")] public const string GetListStepById = "api/JT_FrKey_Step/GetListStepById";
        }
        

        [Description("Chấm công GPS, Bổ sung công")]
        public static class Hr_CheckInOutMap
        {
            [Description("Khởi tạo chấm công GPS")] public const string AddNewGPS = "api/Hr_CheckInOutMap/AddNewGPS";
            [Description("Khởi tạo bổ sung giờ chấm")] public const string AddNewInOut = "api/Hr_CheckInOutMap/AddNewInOut";
            [Description("Hàm Reset quy trình & Tính toán")] public const string ResetStep = "api/Hr_CheckInOutMap/ResetStep";
            [Description("Hàm Lấy lý do bổ sung")] public const string GetReasonErr = "api/Hr_CheckInOutMap/GetReasonErr";
            [Description("Hàm lấy danh sách Chấm công/BS của cá nhân")] public const string ReadByUser = "api/Hr_CheckInOutMap/ReadByUser";
            [Description("Hàm lấy danh sách Chấm công/BS của người duyệt")] public const string ReadByApprover = "api/Hr_CheckInOutMap/ReadByApprover";
            [Description("Lưu mới đơn Chấm công/BS")] public const string Create = "api/Hr_CheckInOutMap/Create";
            [Description("Sửa chữa đơn Chấm công/BS")] public const string Update = "api/Hr_CheckInOutMap/Update";
            [Description("Xóa đơn Chấm công/BS")] public const string Delete = "api/Hr_CheckInOutMap/Delete";
            //[Description("Cập nhật danh sách menu")] public const string Upsert = "api/Hr_CheckInOutMap/Upsert";
            [Description("Gửi đơn: Bổ sung giờ chấm")] public const string Submit = "api/Hr_CheckInOutMap/Submit";
            [Description("Rút đơn: Bổ sung giờ chấm")] public const string Withdraw = "api/Hr_CheckInOutMap/Withdraw";
            [Description("Duyệt đơn: Chấm công/Bổ sung")] public const string Approval = "api/Hr_CheckInOutMap/Approval";
            [Description("Hủy đơn: Chấm công/Bổ sung")] public const string Cancel = "api/Hr_CheckInOutMap/Cancel";
        }

        [Description("Đăng ký chế độ theo ngày")]
        public static class Hr_Leave
        {
            [Description("Khởi tạo: Chế độ theo ngày")] public const string AddNew = "api/Hr_Leave/AddNew";
            [Description("Tính đơn: Tính toán quy trình duyệt")] public const string ResetStep = "api/Hr_Leave/ResetStep";
            [Description("Cá nhân: Chế độ theo ngày")] public const string ReadByUser = "api/Hr_Leave/ReadByUser";
            [Description("Duyệt: Chế độ theo ngày")] public const string ReadByApprover = "api/Hr_Leave/ReadByApprover";
            [Description("Tạo đơn: Chế độ theo ngày")] public const string Create = "api/Hr_Leave/Create";
            [Description("Sửa đơn: Chế độ theo ngày")] public const string Update = "api/Hr_Leave/Update";
            [Description("Xóa đơn: Chế độ theo ngày")] public const string Delete = "api/Hr_Leave/Delete";
            [Description("Gửi đơn: Chế độ theo ngày")] public const string Submit = "api/Hr_Leave/Submit";
            [Description("Rút đơn: Chế độ theo ngày")] public const string Withdraw = "api/Hr_Leave/Withdraw";
            [Description("Duyệt đơn: Chế độ theo ngày")] public const string Approval = "api/Hr_Leave/Approval";
            [Description("Hủy đơn: Chế độ theo ngày")] public const string Cancel = "api/Hr_Leave/Cancel";
            [Description("Danh sách: Loại chế độ theo ngày")] public const string GetLeaveResason = "api/Hr_Leave/GetLeaveResason";
            [Description("Danh mục: Từ Buổi")] public const string GetDm_From = "api/Hr_Leave/GetDm_From";
            [Description("Danh mục: Đến hết Buổi")] public const string GetDm_To = "api/Hr_Leave/GetDm_To";

        }
        [Description("Đăng ký chế độ theo ngày")]
        public static class Dm_Hrm_Workday
        {
            [Description("Cá nhân: Chế độ theo ngày")] public const string GetWorkDayForLeave = "api/Hr_Leave/GetWorkDayForLeave";
        }

        [Description("Chữ ký nhân viên")]
        public static class Hr_Employee_Sign
        {
            [Description("Lưu chữ ký nhân viên")] public const string SaveMySign = "api/Hr_Employee_Sign/SaveMySign";
        }

        [Description("Bảng công nhân viên HR_TIME_WORK_V4")]
        public static class Hr_Time_Work_V4
        {
            [Description("Lấy danh sách bảng công theo cá nhân")] public const string ReadByUser = "api/Hr_Time_Work_V4/ReadByUser";
        }
    }
    
}
