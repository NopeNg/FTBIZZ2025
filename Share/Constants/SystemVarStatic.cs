using System;
using System.Collections.Generic;
using System.Text;

namespace Share.Constants
{
    public class SystemVarStatic
    {
        public static readonly HashSet<string> smartTOTP = new HashSet<string>
        {
            "ON_SMART_TOTP",
            "ON_SMART_TOTP_TIME",
        };
        public static readonly HashSet<string> sysMobileVars = new HashSet<string>
        {
            "ON_SMART_TOTP",
            "ON_SMART_TOTP_TIME",
        };
    }
    public enum PlatformApi
    {
        /// <summary>
        /// Không xác định được bên truy cập
        /// </summary>
        None = 0,
        /// <summary>
        /// Web nội bộ truy cập api
        /// </summary>
        Web = 1,
        /// <summary>
        /// App mobile nội bộ truy cập api
        /// </summary>
        Mobile = 2,
        /// <summary>
        /// Api nội bộ truy cập api này
        /// </summary>
        Api = 3,
        /// <summary>
        /// App Win nội bộ truy cập api
        /// </summary>
        Win = 4,
        /// <summary>
        /// Hệ thống, thiết bị bên ngoài muốn truy cập api, không phải của công ty FTSVN
        /// </summary>
        External = 5,
    }
    public enum MFAType
    {
        None = 0,
        /// <summary>
        /// Xác thực 1 lần gửi qua Email
        /// </summary>
        EmailOtp = 1,
        /// <summary>
        /// Xác thực 1 lần gửi qua SMS
        /// </summary>
        SmsOtp = 2,
        /// <summary>
        /// SmartOtp: Chuẩn OTP riêng tự phát triển cho App mobile
        /// </summary>
        SmartOtp = 3,
        /// <summary>
        /// Totp: Google/Microsoft/Authentication
        /// </summary>
        Totp = 4,
        /// <summary>
        /// PushNotification: Hình thức xác thực mà hệ thống gửi một thông báo (push) đến app trên điện thoại, người dùng chỉ cần Approve / Deny để xác thực đăng nhập
        /// </summary>
        PushNotification = 5,
        /// <summary>
        /// Xác thực Vân tay
        /// </summary>
        Fingerprint = 6,
        /// <summary>
        /// Xác thực Khuôn mặt
        /// </summary>
        FaceRecognition = 7,
        /// <summary>
        /// SecurityKey: sử dụng thiết bị vật lý bên ngoài để xác thực: USB/NFC/Bluetooth key
        /// </summary>
        SecurityKey = 8,
        /// <summary>
        /// Passkey: thay thế mật khẩu, dựa trên cryptography + thiết bị của người dùng (điện thoại, laptop, biometric).
        /// </summary>
        Passkey = 9
    }
    public class SmartOTP
    {
        public int On { get; set; } = 0;
        public int Time {  get; set; } = 0;
        public string Secret {  get; set; } = string.Empty;
        public bool lastMethod { get; set; } = false; /* Là phương thức đăng nhập cuối cùng */

    }
    public class XDevice
    {
        public string DEVICE_ID { get; set; } = string.Empty;
        public string DEVICE_NAME { get; set; } = string.Empty;
        public string PLATFORM { get; set; } = string.Empty;
        public string OS_VERSION { get; set; } = string.Empty;
        public string APP_VERSION { get; set; } = string.Empty;
        public string REFRESH_TOKEN { get; set; } = string.Empty;
        public DateTime? REFRESH_TOKEN_EXPIRY_DATE { get; set; }
        public string FCM_TOKEN { get; set; } = string.Empty;
        public string IP_ADDRESS { get; set; } = string.Empty;
        public string USER_ID { get; set; } = string.Empty;
        
    }
    public class XRefreshToken
    {
        public string DEVICE_ID { get; set; } = string.Empty;
        public string REFRESH_TOKEN { get; set; } = string.Empty;
    }
}
