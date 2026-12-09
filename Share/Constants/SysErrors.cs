using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace Share.Constants
{
    public sealed class Ref
    {
        public string Code { get; }
        public string DefaultMessage { get; }

        public Ref(string code, string defaultMessage)
        {
            Code = code;
            DefaultMessage = defaultMessage;
            SysErrors.RegisterDefault(code, defaultMessage);
        }

        // Cho phép dùng trực tiếp như string (nội suy, gán biến, truyền vào exception...)
        public override string ToString() => Code;
        public static implicit operator string(Ref errorRef) => errorRef.Code;
    }
    public static class SysErrors
    {
        private static readonly ConcurrentDictionary<string, string> _registry = new(StringComparer.OrdinalIgnoreCase);
        internal static void RegisterDefault(string code, string defaultMessage)
        {
            if (!string.IsNullOrEmpty(code))
            {
                _registry[code] = defaultMessage;
            }
        }
        /// <summary>
        /// Lấy trực tiếp DefaultMessage, nếu không thấy thì trả về chính code truyền vào.
        /// </summary>
        public static string GetDefaultMessage(string code)
        {
            if (!string.IsNullOrEmpty(code) && _registry.TryGetValue(code, out var defaultMsg))
            {
                return defaultMsg;
            }
            return code; // Không có trong registry thì trả về chính mã lỗi
        }

        public static readonly Ref MsgSuccess = new("MSG_SUCCESS", "Thao tác hoàn tất");
        public static readonly Ref TableNameOrIdFieldDefined = new("MSG_TABLE_NAME_OR_IDFIELD_DEFINED", "TableName or IdField is not defined in the concrete repository.");
        public static readonly Ref ArgumentInvaid = new("MSG_ARGUMENT_INVALID", "Tham số truyền vào không hợp lệ");
        public static readonly Ref DbTransactionInvaid = new("MSG_DB_TRANSACTION_INVALID", "DbTransaction không hợp lệ");
        public static readonly Ref ColumnInvaid = new("MSG_COLUMN_INVALID", "Không tìm thất cột");
        public static readonly Ref IdsInvaid = new("MSG_IDS_INVALID", "Danh sách key bị trống");
        public static readonly Ref RowsNull = new("MSG_ROWS_NULL", "Không tìm bất kỳ dòng dữ liệu nào");
        public static readonly Ref EntityInvalid = new("MSG_ENTITY_INVALID", "entity invalid");
        public static readonly Ref PrimaryKeyInvalid = new("MSG_PRIMARY_KEY_INVALID", "Chưa cấu hình khóa chính của bảng");
        public static readonly Ref GpsUpdateNotAllowed = new("MSG_GPS_UPDATE_NOT_ALLOWED", "Đơn chấm công định vị không được sửa chữa");
        public static readonly Ref InvalidStatusForUpdate = new("MSG_INVALID_STATUS_FOR_UPDATE", "Không thể thay đổi đơn đang ở trạng thái:");
        public static readonly Ref HasNotDraft = new("MSG_HAS_NOT_DRAFT", "Tìm thấy dòng có trạng thái không phải nháp");
        public static readonly Ref HasNoPerSubmit = new("MSG_HAS_NO_PER_SUBMIT", "Tìm thấy đơn: Bạn không có quyền gửi!");
        public static readonly Ref HasNoPerWithdraw = new("MSG_HAS_NO_PER_WITHDRAW", "Tìm thấy đơn: Bạn không có quyền rút lại!");
        public static readonly Ref HasNoPerApproval = new("MSG_HAS_NO_PER_APPROVAL", "Tìm thấy đơn: Bạn không có quyền duyệt!");
        public static readonly Ref HasNoPerCancel = new("MSG_HAS_NO_PER_CANCEL", "Tìm thấy đơn: Bạn không có quyền hủy duyệt!");
        public static readonly Ref UserEmployeeInvalid = new("MSG_USER_EMPLOYEE_INVALID", "Mã Nhân viên truy cập không xác định");
        public static readonly Ref JWSecurityKeyInvalid = new("MSG_JW_SECURITY_KEY_INVALD", "Khóa bảo mật bị thiếu. Yêu cầu tối thiểu phải từ 32 ký tự trở lên");
        public static readonly Ref FileNotFound = new("MSG_FILE_NOT_FOUND", "Không tìm thấy tệp");
        public static readonly Ref EmployeeIdInvaid = new("MSG_EMPLOYEE_ID_INVALID", "Thiếu mã nhân viên");

    }
    
}
