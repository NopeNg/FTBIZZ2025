using FTSvn.Bussiness.Service.Auth;
using FTSvn.Bussiness.Service.Sys;
using FTSvn.Data.Entities.Auth;
using Microsoft.Extensions.DependencyInjection;
using Share.Constants;
using Share.Permission;
using Share.Sys;
using Share.Utilities;
using System.Collections.Concurrent;

namespace FTSvn.Bussiness.Cache
{
    public static class PermissionCache
    {
        private static volatile bool _isLoaded = false;
        private static IServiceScopeFactory _scopeFactory = null!;
        private static readonly SemaphoreSlim _semaphore = new(1, 1);
        private static ConcurrentDictionary<string, HashSet<string>> _userGroupMapping = new(StringComparer.OrdinalIgnoreCase);
        private static ConcurrentDictionary<string, UserEmployeeMapping> _userEmployeeMapping = new(StringComparer.OrdinalIgnoreCase);
        //private static ConcurrentDictionary<PlatformApi, Dictionary<string, HashSet<string>>> _allGroupPermissions = new();
        private static ConcurrentDictionary<string, HashSet<string>> _groupPermWeb = new(StringComparer.OrdinalIgnoreCase);
        private static ConcurrentDictionary<string, HashSet<string>> _groupPermWin = new(StringComparer.OrdinalIgnoreCase);
        private static ConcurrentDictionary<string, HashSet<string>> _groupPermMobile = new(StringComparer.OrdinalIgnoreCase);

        private static void EnsureReady()
        {
            if (_scopeFactory == null)
                throw new InvalidOperationException("PermissionCache chưa được khởi tạo qua pipeline khởi động.");
        }
        // Được gọi tự động khi task khởi chạy, không sợ lặp
        internal static void Initialize(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
            EnsureReady();
        }

        public static async Task LoadCache()
        {
            if (_isLoaded)
            {
                return;
            }
            await ReloadAsync();
        }

        public static async Task ReloadAsync()
        {
            await _semaphore.WaitAsync();
            try
            {
                List<UserGroupMapping> users;
                List<UserEmployeeMapping> employees;
                List<GroupPermMapping> permsWeb;
                List<GroupPermMapping> permsWin;
                List<GroupPermMapping> permsMobile;
                

                using (var scope = _scopeFactory.CreateScope())
                {
                    // Lấy các service scoped từ scope này
                    var userService = scope.ServiceProvider.GetRequiredService<ISec_UserService>();
                    var perService = scope.ServiceProvider.GetRequiredService<ISec_Permission_ApiService>();

                    // Gọi logic của bạn
                    users = await userService.GetUserGroupMapping();
                    employees = await userService.GetUserEmployeeMapping();
                    permsWeb = await perService.GetGroupPermMapping("WEB");
                    permsWin = await perService.GetGroupPermMapping("WIN");
                    permsMobile = await perService.GetGroupPermMapping("MOBILE");
                }

                if(users != null)
                {
                    var userGroupMapping = new ConcurrentDictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
                    // 2. Đổ vào _userGroupMapping (User -> List<GroupId>)
                    // Vì một User có nhiều nhóm, ta gom nhóm theo UserId
                    userGroupMapping = new ConcurrentDictionary<string, HashSet<string>>(
                        users.GroupBy(x => x.USER_ID ?? string.Empty)
                                .ToDictionary(
                                    g => g.Key,
                                    g => g.Select(x => x.USER_GROUP_ID).ToHashSet(),
                                    StringComparer.OrdinalIgnoreCase
                                ),
                        StringComparer.OrdinalIgnoreCase
                    );
                    Interlocked.Exchange(ref _userGroupMapping, userGroupMapping);
                }

                if (employees != null)
                {
                    var userEmployeeMapping = new ConcurrentDictionary<string, UserEmployeeMapping>(StringComparer.OrdinalIgnoreCase);
                    // 2. Đổ vào _userEmployeeMapping (User -> Employee)
                    userEmployeeMapping = new ConcurrentDictionary<string, UserEmployeeMapping>(
                        employees.ToDictionary(g => g.USER_ID, g => g, StringComparer.OrdinalIgnoreCase),
                        StringComparer.OrdinalIgnoreCase
                    );
                    Interlocked.Exchange(ref _userEmployeeMapping, userEmployeeMapping);
                }

                // 3. Gom nhóm và đổ vào Dictionary
                // Chúng ta dùng GroupBy để gom tất cả FUNCTION_ID của cùng một USER_GROUP_ID
                if (permsWeb != null)
                {
                    var dictPermWeb = permsWeb.GroupBy(p => p.USER_GROUP_ID).ToDictionary(
                        g => g.Key,
                        g => g.Select(p => p.FUNCTION_ID).ToHashSet(StringComparer.OrdinalIgnoreCase),
                        StringComparer.OrdinalIgnoreCase
                    );
                    var groupPermWeb = new ConcurrentDictionary<string, HashSet<string>>(dictPermWeb, StringComparer.OrdinalIgnoreCase);
                    Interlocked.Exchange(ref _groupPermWeb, groupPermWeb);
                }
                if (permsWin != null)
                {
                    var dictPermWin = permsWin.GroupBy(p => p.USER_GROUP_ID).ToDictionary(
                        g => g.Key, // Key là USER_GROUP_ID
                        g => g.Select(p => p.FUNCTION_ID).ToHashSet(StringComparer.OrdinalIgnoreCase),
                        StringComparer.OrdinalIgnoreCase
                    );
                    var groupPermWin = new ConcurrentDictionary<string, HashSet<string>>(dictPermWin, StringComparer.OrdinalIgnoreCase);
                    Interlocked.Exchange(ref _groupPermWin, groupPermWin);
                }
                if (permsMobile != null)
                {
                    var dictPermMobile = permsMobile.GroupBy(p => p.USER_GROUP_ID).ToDictionary(
                        g => g.Key, // Key là USER_GROUP_ID
                        g => g.Select(p => p.FUNCTION_ID).ToHashSet(StringComparer.OrdinalIgnoreCase),
                        StringComparer.OrdinalIgnoreCase
                    );
                    var groupPermMobile = new ConcurrentDictionary<string, HashSet<string>>(dictPermMobile, StringComparer.OrdinalIgnoreCase);
                    Interlocked.Exchange(ref _groupPermMobile, groupPermMobile);
                }

                _isLoaded = true;
            }
            finally { _semaphore.Release(); }
            // Tạo một scope tạm thời để dùng các Scoped Service
        }
        public static ConcurrentDictionary<string, HashSet<string>>? GetPlatformPerms(PlatformApi? platform)
        {
            return platform switch
            {
                PlatformApi.Web => _groupPermWeb,
                PlatformApi.Win => _groupPermWin,
                PlatformApi.Mobile => _groupPermMobile,
                _ => null
            };
        }
        public static async Task<bool> HasPermission(string userId, string permission, PlatformApi? platformApi)
        {
            if (platformApi == null) return false;

            await LoadCache();

            // 1. Lấy danh sách nhóm của user
            if (!_userGroupMapping.TryGetValue(userId, out var groupIds)) return false;

            // 2. Lấy bộ quyền theo platform (O(1)).
            // platformPerms mà null thì => trả: false
            if (GetPlatformPerms(platformApi.Value) is not { } platformPerms) return false;

            // 3. Kiểm tra xem user có nằm trong nhóm nào có quyền đó không
            foreach (var groupId in groupIds)
            {
                if (platformPerms.TryGetValue(groupId, out var perms) && perms.Contains(permission))
                    return true;
            }
            return false;
        }
        public static async Task<string> GetEmployeeId(string userId)
        {
            await LoadCache();
            return _userEmployeeMapping.TryGetValue(userId, out var mapping) ? (mapping?.EMPLOYEE_ID ?? string.Empty) : string.Empty;
        }
        public static async Task<UserEmployeeMapping?> GetUserEmployee(string userId)
        {
            await LoadCache();
            return _userEmployeeMapping.TryGetValue(userId, out var mapping) ? mapping : null;
        }
        public static async Task<HashSet<string>> GetHashSetGroup(string userId)
        {
            await LoadCache();

            if (_userGroupMapping.TryGetValue(userId, out var mapping) && mapping != null)
            {
                return mapping;
                // Lưu ý: Nếu muốn an toàn tuyệt đối, tránh bên ngoài vô tình làm thay đổi data trong cache, 
                // ông có thể tạo bản sao: return new HashSet<string>(mapping, StringComparer.OrdinalIgnoreCase);
            }

            // Trả về HashSet rỗng thay vì null -> Cực kỳ an toàn, không lo NullReferenceException
            return new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        }
        public static async Task<string[]> GetArrayGroup(string userId)
            => (await GetHashSetGroup(userId)).ToArray();
        public static async Task<UserContext.UserState> GetUserState(UserContext.UserState state)
        {
            // Danh sách đơn vị cha theo tài khoản chính
            state.ParentOrgID = await OrgCache.GetParentOrganizationID(state.OrgId);
            // Danh sách đơn vị con theo tài khoản chính
            state.ListChildOrgID = await OrgCache.GetListChildOrganizationID(state.OrgId);

            // Nếu chạy từ servcie thì gán list danh sách nhóm
            if (state.ListUserGroup == string.Empty)
            {
                state.ListUserGroup = "," + state.UserGroupId + ",";
            }
            // Nếu User group chưa có trong list thì add thêm vào
            // Đổi , thành : vì trong chuỗi so sánh cắt theo dầu ,
            if (!state.ListUserGroup.Split(',').Contains(state.UserGroupId.ToString()))
            {
                state.ListUserGroup += state.UserGroupId + ":";
            }

            string[] userGroups = await GetArrayGroup(state.UserId);
            // Nếu tài khoản chỉ có riêng nhóm Cổng thông tin thì check riêng.
            // Phải tách kiểm tra riêng vì nếu có nhiều hơn 1 nhóm thì mặc định check quyền theo các nhóm khác.
            // Hoặc đang chạy phân quyền cũ.
            if (userGroups.Length == 1 && userGroups[0] == "PERSONAL")
            {
                var userEmpMap = state.MappingEmployee;
                state.ListOrgID = userEmpMap?.ORGANIZATION_LIST ?? string.Empty;
                state.ListPrOrgID = userEmpMap?.PR_ORGANIZATION_LIST ?? string.Empty;
                state.ModuleList = userEmpMap?.MODULE_LIST ?? string.Empty;
                // 12/07/2022 Nếu ListPrOrganizationID = trắng => Sẽ lấy list phòng ban theo phòng ban hiện tại
                if (string.IsNullOrWhiteSpace(state.ListPrOrgID))
                {
                    state.ListPrOrgID = (await PrOrgCache.GetListChildPrOrg(state.PrOrgId)).Replace("'", "");
                }
            }
            else if (userGroups.Length > 0)
            {
                //Duyệt vòng lặp theo nhóm tài khoản để lấy phân quyền 1 User có thể thuộc nhiều nhóm
                // tạo các hasttable để loại bỏ những dữ liệu trùng
                var htListModule = new HashSet<string>();
                var htListORG = new HashSet<string>();
                HashSet<string>? htPrORG = state.ListPrOrgID == string.Empty ? new HashSet<string>() : null;

                // check 1 nhóm đã được gán all thì toàn bộ các nhóm khác cũng gán all
                bool isAllOrgId = false;
                bool isAllPrOrgId = false;

                foreach (string groupId in userGroups)
                {
                    var group = await UserGroupCache.Get(groupId);
                    if (group == null || group.USER_GROUP_ID == "PERSONAL") continue; // Loại bỏ nhóm cổng thông tin

                    // Xử lý ListUserGroup
                    string prefix = string.IsNullOrEmpty(state.ListUserGroup) ? "," : ",";
                    state.ListUserGroup += prefix + group.USER_GROUP_ID + ",";
                    state.ListUserGroup = string.Join(',', state.ListUserGroup.Split(',').Distinct().Where(x => !string.IsNullOrEmpty(x)));

                    // Module
                    foreach (var m in (group.MODULE_LIST ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries))
                    {
                        htListModule.Add(m);
                    }

                    // Đơn vị
                    // Load danh sách nhóm tài khoản được phép thao tác
                    // Chỉ áp dụng cho phân quyền mới
                    if (string.IsNullOrWhiteSpace(group.ORGANIZATION_LIST))
                    {
                        isAllOrgId = true;
                    }
                    else if (!isAllOrgId) 
                    {
                        // Nếu đơn vị đã được gán All ở 1 nhóm thì không cần check thêm các nhóm khác
                        foreach (var o in group.ORGANIZATION_LIST.Split(',', StringSplitOptions.RemoveEmptyEntries))
                        {
                            htListORG.Add(o);
                        }
                    }

                    // Phòng ban
                    if (htPrORG != null)
                    {
                        if (string.IsNullOrWhiteSpace(group.PR_ORGANIZATION_LIST))
                        {
                            isAllPrOrgId = true;
                        }
                        else if (!isAllPrOrgId)
                        {
                            // Nếu ở nhóm khác đã cho gán all phòng ban thì không cần check nữa.
                            foreach (var po in group.PR_ORGANIZATION_LIST.Split(',', StringSplitOptions.RemoveEmptyEntries))
                            {
                                htPrORG.Add(po);
                            }
                        }
                    }
                }

                // Gán lại giá trị tổng hợp
                state.ModuleList = string.Join(",", htListModule);
                // Đơn vị - Với phân quyền mới thì đơn vị lọc tạm thời chỉ khai ở nhóm, còn đơn vị ở user chỉ để in và lọc trên mẫu phiếu, báo cáo.
                // isAllOrgId == true => Load danh sách toàn bộ đơn vị
                state.ListOrgID = isAllOrgId
                    ? await OrgCache.GetListChildOrganizationID("00")
                    : string.Join(",", htListORG);

                if (htPrORG != null)
                {
                    // isAllPrOrgId == true => Gán bằng trắng là all phòng ban.
                    state.ListPrOrgID = isAllPrOrgId ? string.Empty : string.Join(",", htPrORG);
                }
            }

            // Gán list phòng ban = list danh sách phòng ban con nếu không gán
            if (state.ListOrgID == string.Empty && state.ListChildOrgID != string.Empty)
            {
                state.ListOrgID = state.ListChildOrgID;
            }
            if (!string.IsNullOrEmpty(state.PrOrgId))
            {
                state.ListChildPrOrgID = await PrOrgCache.GetListChildPrOrg(state.PrOrgId);
            }
            return state;
        }

    }

    public class PermissionReloadTask : IStartupTask
    {
        public async Task ExecuteAsync(IServiceProvider sp)
        {
            var scopeFactory = sp.GetRequiredService<IServiceScopeFactory>();
            PermissionCache.Initialize(scopeFactory);
            await PermissionCache.ReloadAsync();
        }
    }

    public class PermissionCacheService : IPermissionCacheService
    {
        public async Task<bool> HasPermission(string userId, string permission, PlatformApi? platformApi)
            => await PermissionCache.HasPermission(userId, permission, platformApi);
        public async Task<string> GetEmployeeId(string userId)
            => await PermissionCache.GetEmployeeId(userId);
        public async Task<UserEmployeeMapping?> GetUserEmployee(string userId)
            => await PermissionCache.GetUserEmployee(userId);
        public async Task<HashSet<string>> GetHashSetGroup(string userId)
            => await PermissionCache.GetHashSetGroup(userId);
        public async Task<string[]> GetArrayGroup(string userId)
           => await PermissionCache.GetArrayGroup(userId);
    }

}
