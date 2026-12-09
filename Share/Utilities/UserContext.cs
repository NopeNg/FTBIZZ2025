using FTSvn.Data.Entities.Auth;
using Main.Utilities;
using Share.Constants;

namespace Share.Utilities
{
    public static class UserContext
    {
        /// <summary>
        /// AsyncLocal<UserState?> là thông tin của user call api - hoạt động cho từng requet riêng biệt, ko sợ xung đột 
        /// </summary>
        private static readonly AsyncLocal<UserState?> _currentState = new();

        // Các property để truy xuất nhanh ở mọi nơi trong Service/Business
        public static string languageId => _currentState.Value?.LanguageId ?? "VN";
        public static string userId => _currentState.Value?.UserId ?? string.Empty;
        public static string employeeId => _currentState.Value?.EmployeeId ?? string.Empty;
        public static string employeeName => _currentState.Value?.EmployeeName ?? string.Empty;
        public static string orgId => _currentState.Value?.OrgId ?? string.Empty;
        public static string listOrgID => _currentState.Value?.ListOrgID ?? string.Empty;
        public static string prOrgId => _currentState.Value?.PrOrgId ?? string.Empty;
        public static string listPrOrgID => _currentState.Value?.ListPrOrgID ?? string.Empty;
        public static string userGroupId => _currentState.Value?.UserGroupId ?? string.Empty;
        public static PlatformApi platformApi => _currentState.Value?.Platform ?? PlatformApi.None;
        public static UserAction action
        {
            get => _currentState.Value?.Action ?? UserAction.None;
            set
            {
                if (_currentState.Value != null)
                {
                    _currentState.Value.Action = value;
                }
            }
        }
        public static string clientIp => _currentState.Value?.ClientIp ?? string.Empty;

        // Khởi tạo toàn bộ thông tin một lần tại Filter
        public static void Initialize(UserState state)
        {
            _currentState.Value = state;
        }

        // Dọn dẹp sạch sẽ khi kết thúc request để tránh rò rỉ luồng ThreadPool
        public static void Clear()
        {
            _currentState.Value = null;
        }

        public class UserState
        {
            public string LanguageId { get; set; } = "VN";
            public PlatformApi Platform { get; set; } = PlatformApi.None;
            public string UserId { get; set; } = string.Empty;
            public string EmployeeId { get; set; } = string.Empty;
            public string EmployeeName { get; set; } = string.Empty;
            public string OrgId { get; set; } = string.Empty;
            public string ParentOrgID { get; set; } = string.Empty;
            public string ListOrgID { get; set; } = string.Empty;
            public string ListChildOrgID { get; set; } = string.Empty;
            public string PrOrgId { get; set; } = string.Empty;
            public string ListPrOrgID { get; set; } = string.Empty;
            public string ListChildPrOrgID { get; set; } = string.Empty;
            public string UserGroupId { get; set; } = string.Empty;
            public string ListUserGroup { get; set; } = string.Empty;
            public string ModuleList { get; set; } = string.Empty;
            public UserEmployeeMapping? MappingEmployee { get; set; }
            public UserAction Action { get; set; } = UserAction.None;
            public string ClientIp { get; set; } = string.Empty;
            

            //public string GetListUserState()
            //{
            //    return UserId;
            //}
        }

    }
}
