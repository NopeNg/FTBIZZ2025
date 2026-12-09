using FTSvn.Bussiness.Cache;
using FTSvn.Bussiness.Jwt;
using FTSvn.Bussiness.Service.Auth;
using FTSvnWeb.Api.Attributes;
using FTSvnWeb.Api.Models.Account;
using Main;
using Main.Extensions;
using Main.Singleton;
using Main.Systems;
using Main.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Share.Auth;
using Share.Constants;
using Share.Permission;
using Share.Utilities;
using System.Collections;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.Common;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace FTSvnWeb.Api.Controllers.Auth
{
    //[Route("api/[controller]")]
    [ApiController]
    [ApiGroup("SEC")]
    [ApiGroup("EAMS")]
    public class LoginController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly FTSMain _ftsMain;
        private readonly ISec_App_DeviceService _deviceService;
        private readonly ISec_UserDeviceSessionService _sesionService;
        private readonly ISec_UserService _userService;
        private readonly Language _language;
        private readonly IJwtHandler _jwt;
        public LoginController(IConfiguration config, FTSMain ftsMain,
            ISec_App_DeviceService deviceService,
            ISec_UserDeviceSessionService sesionService,
            ISec_UserService userService,
            Language language,
            IJwtHandler jwt)
        {
            _config = config;
            _ftsMain = ftsMain;
            _deviceService = deviceService;
            _sesionService = sesionService;
            _userService = userService;
            _language = language;
            _jwt = jwt;
        }

        [HttpPost]
        [Route("api/GetTokens")]
        /// <summary>
        /// Hàm GetTokens lấy token xác thực api chỉ tối đa 1 phút, Hàm chỉ dùng 1 lần để load dữ liệu cấu hình TH không cần đăng nhập
        /// </summary>
        /// <param name="secretkey"></param>
        /// <param name="client"></param>
        /// <param name="codeVerifier"></param>
        /// <returns></returns>
        public async Task<IActionResult> GetTokens([FromForm] string secretkey, [FromHeader(Name = "client")][Required] string client, [FromHeader(Name = "codeVerifier")][Required] string codeVerifier, [FromHeader(Name = "expiryMinute")][Required] string expiryMinute)
        {
            try
            {
                DateTime secretTime = Convert.ToDateTime(Functions.DecryptRfc2898(secretkey));
            }
            catch (FormatException)
            {
                return BadRequest(new LoginResponse { Id = 1, Msg = _userService.TranslateSys("MSG_SECRET_KEY_INVALD", "Khóa bảo mật không tồn tại") });
            }

            bool result = await _jwt.IsVerify(client, codeVerifier);
            if (!result) return BadRequest(new LoginResponse { Id = 1, Msg = _userService.TranslateSys("MSG_SECURITY_VERIFY_INVALD", "Mã xác thực không tồn tại") });

            string? JwtSecKey = _config["FtsvnTenant:JwtSecurityKey"] ?? string.Empty;
            if (string.IsNullOrWhiteSpace(JwtSecKey))
                return BadRequest(new LoginResponse { Id = 1, Msg = _userService.TranslateSys("MSG_SECURITY_KEY_INVALD", "Mã bảo mật không tồn tại") });

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtSecKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            int minute = 30;
            expiryMinute = string.IsNullOrEmpty(expiryMinute) ? _config["JwtExpiryInMinute"]?.ToString()! : expiryMinute;
            if (int.TryParse(expiryMinute, out int valueMinute))
            {
                minute = valueMinute;
            }
            var expiry = DateTime.Now.AddMinutes(minute);
            var Token = new JwtSecurityToken(
                _config["JwtIssuer"],
                _config["JwtAudience"],
                new[] {
                    new Claim(ClaimTypes.Actor, client),
                    new Claim(ClaimTypes.Name, secretkey)
                },
                expires: expiry,
                signingCredentials: creds);

            return Ok(new LoginResponse { Id = 0, Token = new JwtSecurityTokenHandler().WriteToken(Token) });
        }
        private (bool result, SmartOTP? SMART_TOTP) IsUssing2FA(Sec_User_Device_SessionModel deviceSession)
        {
            if (Request == null || Request.Headers == null)
                throw new Exception("MSG_REQUIRE_HEADERS_INVALID");
            string webCheckInternal = Request.Headers["X-Web-AppCheck"].ToString();
            string mobileCheckInternal = Request.Headers["X-Device-Id"].ToString();
            string winCheckInternal = Request.Headers["X-Win-AppCheck"].ToString();
            if (!string.IsNullOrWhiteSpace(webCheckInternal.ToString()))
            {
                return (false, null);
            }
            else if (!string.IsNullOrWhiteSpace(mobileCheckInternal.ToString()))
            {
                SmartOTP SMART_TOTP = new()
                {
                    On = _ftsMain.systemVar.list.GetValue<int>("ON_SMART_TOTP", 0),
                    Time = _ftsMain.systemVar.list.GetValue<int>("ON_SMART_TOTP_TIME", 0),
                    Secret = deviceSession.TOTP_SECRET ?? string.Empty,
                };
                if (SMART_TOTP.On == 1)
                {
                    return (true, SMART_TOTP);
                }
            }
            else if (!string.IsNullOrWhiteSpace(winCheckInternal.ToString()))
            {
                return (false, null);
            }
            return (false, null);
        }

        [HttpPost]
        [Route("api/login")]
        public async Task<IActionResult> Login([FromForm] TokenRequest login,
            [FromHeader(Name = "client")][Required] string client,
            [FromHeader(Name = "codeVerifier")][Required] string codeVerifier,
            [FromHeader(Name = "X-Device-ID")] string? deviceId = "",
            [FromHeader(Name = "X-Device-Name")] string? deviceName = "",
            [FromHeader(Name = "X-Platform")] string? platform = "",
            [FromHeader(Name = "X-OS-Version")] string? osVersion = "",
            [FromHeader(Name = "X-App-Version")] string? appVersion = "",
            [FromHeader(Name = "X-FCM-Token")] string? fcmToken = "",
            [FromHeader(Name = "X-IP-Address")] string? ipAddress = "")
        {
            string err_msg = _userService.TranslateSys("MSG_LOGIN_FAILED", "Đăng nhập không thành công");
            string UserId = login?.UserId ?? string.Empty;
            string Password = login?.Password ?? string.Empty;
            if (UserId.Trim().Length == 0 || Password.Trim().Length == 0)
            {
                return BadRequest(new LoginResponse { Id = 1, Msg = "MSG_USER_PASS_NOT_EMPTY!" });
            }
            
            try
            {
                var user = await _userService.CheckUserLoginAsync(UserId, Password);
                if (!user.isExist)
                {
                    return BadRequest(new LoginResponse { Id = 1, Msg = err_msg });
                }

                Sec_User_Device_SessionModel? deviceSession = await this.CreateDevice(new XDevice()
                {
                    DEVICE_ID = deviceId ?? string.Empty,
                    DEVICE_NAME = deviceName ?? string.Empty,
                    PLATFORM = platform ?? string.Empty,
                    OS_VERSION = osVersion ?? string.Empty,
                    APP_VERSION = appVersion ?? string.Empty,
                    FCM_TOKEN = fcmToken ?? string.Empty,
                    IP_ADDRESS = ipAddress ?? string.Empty,
                    USER_ID = UserId ?? string.Empty,
                });
                if (deviceSession == null) {
                    throw new Exception(_userService.TranslateSys("MSG_DEVICE_NOT_FOUND", "Không tìm thấy thiết bị"));
                }
                var ussing2FA = IsUssing2FA(deviceSession);
                /* Nếu có xuất hiện đăng nhập 2 lớp thì ngắt luôn tại dòng này và trả ra Token: Password_Passed */
                if (ussing2FA.result)
                {
                    var eVerify = _jwt.GetToken(client, codeVerifier,
                        new[] {
                            new Claim("client", client),
                            new Claim("user_id", UserId!),
                            new Claim("device_id", deviceId!),
                            ApiClaim.SmartOTP,
                        }, 2
                    );
                    return Ok(new { Id = 0, Msg = "MSG_LOGIN_SUCCESS", IS_PORTAL = "IS_PORTAL", Totp = ussing2FA.SMART_TOTP, eVerify.Result.Token, eVerify.Result.Expiry });
                }

                int minute = 0;
                PlatformApi? platformApi = (PlatformApi?)HttpContext.Items["PlatformApi"];
                if (platformApi != null && !string.IsNullOrWhiteSpace(platformApi.ToString()))
                {
                    string? expiryInMinute = _config["MFA:" + platformApi.ToString() + ":expiryInMinute"];
                    if (int.TryParse(expiryInMinute, out int expMin))
                    {
                        minute = expMin;
                    }
                }
                
                var entry = _jwt.GetToken(client, codeVerifier,
                    new[] {
                        new Claim("client", client),
                        new Claim("user_id", UserId!),
                        new Claim("device_id", deviceId!),
                        ApiClaim.Default
                    },
                    minute
                );
                if (entry.Status == TaskStatus.Faulted)
                {
                    //is_login = false;
                    return BadRequest(new LoginResponse { Id = 1, Msg = _userService.TranslateSys("MSG_TOKEN_FAILED", "Tạo Token không thành công") });
                }

                object resultOk = new {};
                string refreshToken = Functions.GenerateRefreshToken();
                if (platformApi == PlatformApi.Web)
                {
                    var userInfo = await PermissionCache.GetUserEmployee(UserId!); // await _userService.GetUserInfoAsync(UserId!);
                    if (userInfo == null || string.IsNullOrEmpty(userInfo.USER_ID))
                    {
                        throw new Exception(_userService.TranslateSys("MSG_USERINFO_INVALID", "Không tìm thấy thông tin User"));
                    }
                    UserInfoResponse UserInfoRes = await UserInfoResponse.SetUserInfoResponse(this._ftsMain, userInfo); // new UserInfoResponse(this._ftsMain, userInfo);
                    //await this.SetOrganization(UserInfoRes);
                    resultOk = new { Id = 0, Msg = "MSG_LOGIN_SUCCESS", IS_PORTAL = "IS_PORTAL", entry.Result.Token, entry.Result.Expiry, UserInfo = JsonConvert.SerializeObject(UserInfoRes) };
                    
                }
                else
                {
                    resultOk = new { Id = 0, Msg = "MSG_LOGIN_SUCCESS", entry.Result.Token, entry.Result.Expiry, refreshToken = refreshToken,  };
                }

                int rtday = int.TryParse(_config[$"MFA:{platformApi}:refreshTokenInDay"], out int rtD) ? rtD : 0;
                await this.SyncDevice(new XDevice()
                {
                    USER_ID = UserId!,
                    DEVICE_ID = deviceId ?? string.Empty,
                    DEVICE_NAME = deviceName ?? string.Empty,
                    PLATFORM = platform ?? string.Empty,
                    OS_VERSION = osVersion ?? string.Empty,
                    APP_VERSION = appVersion ?? string.Empty,
                    FCM_TOKEN = fcmToken ?? string.Empty,
                    IP_ADDRESS = ipAddress ?? string.Empty,
                    REFRESH_TOKEN = refreshToken,
                    REFRESH_TOKEN_EXPIRY_DATE = DateTime.Now.AddDays(rtday),
                });
                return Ok(resultOk);
            }
            catch (Exception ex)
            {
                return BadRequest(new LoginResponse { Id = 1, Msg = ex.Message });
            }
        }

        //private async Task SetOrganization(UserInfoResponse UserInfo)
        //{
        //    //SetUserOrganization(UserInfo, false);
        //    await SetUserOrganizationNew(UserInfo);
        //    //SetSessionHrOrg(UserInfo);/* Lấy list child của phòng ban */
        //}

        //private async Task SetUserOrganizationNew(UserInfoResponse UserInfo)
        //{
        //    try
        //    {

        //        if (UserInfo.USER_ID == string.Empty)
        //        {
        //            // Mặc định lấy tên đăng nhập là SERVICE để phân biệt
        //            UserInfo.USER_ID = "SERVICE_AUTO";
        //        }
        //        //Update biến LocalNetWork
        //        string local_network = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + " - " + UserInfo.USER_ID;
        //        local_network = local_network.Length > 99 ? local_network.Substring(0, 99) : local_network;

        //        // Kiểm tra xem tài khoản đăng nhập đã được gán quyền chưa.( Từ service or từ web)
        //        //string sql;
        //        //DbCommand cmd;
        //        string userOrganizationID = UserInfo.ORGANIZATION_ID;
        //        string userGroupID = UserInfo.USER_GROUP_ID;

        //        // Danh sách đơn vị cha theo tài khoản chính
        //        //UserInfo.PARENT_ORGANIZATION_ID = await OrgCache.GetParentOrganizationID(userOrganizationID);
        //        // Danh sách đơn vị con theo tài khoản chính
        //        //UserInfo.ListChildOrganizationID = await OrgCache.GetListChildOrganizationID(userOrganizationID);

        //        // Nếu chạy từ servcie thì gán list danh sách nhóm
        //        if (UserInfo.LIST_USER_GROUP == string.Empty)
        //        {
        //            UserInfo.LIST_USER_GROUP = "," + userGroupID + ",";
        //        }

        //        // Nếu User group chưa có trong list thì add thêm vào
        //        // Đổi , thành : vì trong chuỗi so sánh cắt theo dầu ,
        //        if (!UserInfo.LIST_USER_GROUP.Split(',').Contains(userGroupID.ToString()))
        //        {
        //            UserInfo.LIST_USER_GROUP += userGroupID + ":";
        //        }
        //        string[] userGroups = await PermissionCache.GetArrayGroup(UserInfo.USER_ID);

        //        //sql = "SELECT * FROM SEC_USER_GROUP WHERE ACTIVE = 1 AND USER_GROUP_ID IN " + Functions.PopulateString(UserInfo.LIST_USER_GROUP);
        //        //cmd = _ftsMain.DbMain.CreateCommand(sql);
        //        //DataTable sec_user_group = _ftsMain.DbMain.LoadDataTable(cmd, "SEC_USER_GROUP");

        //        // Nếu tài khoản chỉ có riêng nhóm Cổng thông tin thì check riêng.
        //        // Phải tách kiểm tra riêng vì nếu có nhiều hơn 1 nhóm thì mặc định check quyền theo các nhóm khác.
        //        // Hoặc đang chạy phân quyền cũ.
        //        if ((userGroups.Length == 1 && userGroups[0] == "PERSONAL") || UserInfo.IsCheckSecurityNew == false)
        //        {
        //            var userEmpMap = await PermissionCache.GetUserEmployee(UserInfo.USER_ID);

        //            UserInfo.ListOrganizationID = userEmpMap?.ORGANIZATION_LIST ?? string.Empty;
        //            UserInfo.PR_ORGANIZATION_LIST = userEmpMap?.PR_ORGANIZATION_LIST ?? string.Empty;
        //            UserInfo.MODULE_LIST = userEmpMap?.MODULE_LIST ?? string.Empty;
        //            // 12/07/2022 Nếu ListPrOrganizationID = trắng => Sẽ lấy list phòng ban theo phòng ban hiện tại
        //            if (UserInfo.PR_ORGANIZATION_LIST == string.Empty)
        //            {
        //                UserInfo.PR_ORGANIZATION_LIST = (await PrOrgCache.GetListChildPrOrg(UserInfo.PR_ORGANIZATION_ID)).Replace("'", "");
        //            }
        //        }
        //        else if (userGroups.Length > 0)
        //        {
        //            //Duyệt vòng lặp theo nhóm tài khoản để lấy phân quyền 1 User có thể thuộc nhiều nhóm
        //            // tạo các hasttable để loại bỏ những dữ liệu trùng
        //            Hashtable htListModule = new Hashtable();
        //            Hashtable htListORG = new Hashtable();
        //            Hashtable? htPrORG = null;
        //            if (UserInfo.PR_ORGANIZATION_LIST == string.Empty) // Nếu không gán list phòng ban theo tài khoản thì sẽ lấy phòng ban theo nhóm
        //                htPrORG = new Hashtable();

        //            // check 1 nhóm đã được gán all thì toàn bộ các nhóm khác cũng gán all
        //            bool isAllOrgId = false;
        //            bool isAllPrOrgId = false;

        //            foreach (string groupId in userGroups)
        //            {
        //                var group = await UserGroupCache.Get(groupId);
        //                if (group != null && group.USER_GROUP_ID != "PERSONAL")// Loại bỏ nhóm cổng thông tin
        //                {
        //                    UserInfo.LIST_USER_GROUP += UserInfo.LIST_USER_GROUP == string.Empty ? "," + group.USER_GROUP_ID + "," : group.USER_GROUP_ID + ",";
        //                    UserInfo.LIST_USER_GROUP = string.Join(',', UserInfo.LIST_USER_GROUP.Split(',').Distinct().Where(x => !string.IsNullOrEmpty(x)));
        //                    // Module
        //                    string[] list = (group.MODULE_LIST ?? string.Empty).Split(',');
        //                    for (int i = 0; i < list.Length; i++)
        //                    {
        //                        if (list[i] != string.Empty && htListModule.ContainsKey(list[i]) == false)
        //                        {
        //                            htListModule.Add(list[i], list[i]);
        //                        }
        //                    }
        //                    // Đơn vị
        //                    // Load danh sách nhóm tài khoản được phép thao tác
        //                    // Chỉ áp dụng cho phân quyền mới
        //                    if (string.IsNullOrWhiteSpace(group.ORGANIZATION_LIST))
        //                    {
        //                        isAllOrgId = true;
        //                        UserInfo.ListOrganizationID = await OrgCache.GetListChildOrganizationID("00");
        //                    }
        //                    else if (isAllOrgId == false) // Nếu đơn vị đã được gán All ở 1 nhóm thì không cần check thêm các nhóm khác
        //                    {
        //                        list = (group.ORGANIZATION_LIST).Split(',');
        //                        for (int i = 0; i < list.Length; i++)
        //                        {
        //                            if (list[i] != string.Empty && htListORG.ContainsKey(list[i]) == false)
        //                            {
        //                                htListORG.Add(list[i], list[i]);
        //                            }
        //                        }
        //                    }

        //                    // Phòng ban
        //                    if (htPrORG != null)
        //                    {
        //                        if (string.IsNullOrWhiteSpace(group.PR_ORGANIZATION_LIST))
        //                        {
        //                            isAllPrOrgId = true;
        //                        }
        //                        else if (isAllPrOrgId == false) // Nếu ở nhóm khác đã cho gán all phòng ban thì không cần check nữa.
        //                        {
        //                            list = (group.PR_ORGANIZATION_LIST).Split(',');
        //                            for (int i = 0; i < list.Length; i++)
        //                            {
        //                                if (list[i] != string.Empty && htPrORG.ContainsKey(list[i]) == false)
        //                                {
        //                                    htPrORG.Add(list[i], list[i]);
        //                                }
        //                            }

        //                        }
        //                    }

        //                }

        //            }

        //            // Cộng lại các giá trị
        //            // Module
        //            foreach (DictionaryEntry item in htListModule)
        //            {
        //                if (UserInfo.MODULE_LIST == string.Empty)
        //                {
        //                    UserInfo.MODULE_LIST = item.Key.ToString()!;
        //                }
        //                else
        //                {
        //                    UserInfo.MODULE_LIST += "," + item.Key.ToString();
        //                }
        //            }

        //            // Đơn vị - Với phân quyền mới thì đơn vị lọc tạm thời chỉ khai ở nhóm, còn đơn vị ở user chỉ để in và lọc trên mẫu phiếu, báo cáo.
        //            if (isAllOrgId == true)
        //            {
        //                // Danh sách toàn bộ đơn vị
        //                UserInfo.ListOrganizationID = await OrgCache.GetListChildOrganizationID("00");
        //            }
        //            else
        //            {
        //                foreach (DictionaryEntry item in htListORG)
        //                {
        //                    if (UserInfo.ListOrganizationID == string.Empty)
        //                    {
        //                        UserInfo.ListOrganizationID = item.Key.ToString()!;
        //                    }
        //                    else
        //                    {
        //                        UserInfo.ListOrganizationID += "," + item.Key.ToString();
        //                    }
        //                }

        //            }

        //            // Phòng ban
        //            if (htPrORG != null)
        //            {
        //                if (isAllPrOrgId == true)
        //                {
        //                    UserInfo.PR_ORGANIZATION_LIST = string.Empty; // Gán bằng trắng là all phòng ban.
        //                }
        //                else
        //                {
        //                    foreach (DictionaryEntry item in htPrORG)
        //                    {
        //                        if (UserInfo.PR_ORGANIZATION_LIST == string.Empty)
        //                        {
        //                            UserInfo.PR_ORGANIZATION_LIST = item.Key.ToString()!;
        //                        }
        //                        else
        //                        {
        //                            UserInfo.PR_ORGANIZATION_LIST += "," + item.Key.ToString();
        //                        }
        //                    }

        //                }
        //            }
        //        }

        //        // Gán list phòng ban = list danh sách phòng ban con nếu không gán.
        //        if (UserInfo.ListOrganizationID == string.Empty && UserInfo.ListChildOrganizationID != string.Empty)
        //        {
        //            UserInfo.ListOrganizationID = UserInfo.ListChildOrganizationID;
        //        }
        //        if (!string.IsNullOrEmpty(UserInfo.PR_ORGANIZATION_ID))
        //        {
        //            UserInfo.HR_LIST_CHILD_ORGANIZATION_ID = await PrOrgCache.GetListChildPrOrg(UserInfo.PR_ORGANIZATION_ID);
        //        }

        //        // Load dữ liệu đơn vị và phòng ban vào bảng khởi tạo trong FTSMain
        //        //string filter = "ACTIVE = 1";
        //        //if (!string.IsNullOrEmpty(UserInfo.ListOrganizationID))
        //        //{
        //        //    filter += " AND ORGANIZATION_ID IN " + Functions.PopulateString(UserInfo.ListOrganizationID);

        //        //}

        //        //UserInfo.TableDm_Organization = dmorganizaiton.Select(filter, "ORGANIZATION_ID ASC").CopyToDataTable();
        //        //UserInfo.TableDm_Organization.TableName = "DM_ORGANIZATION";
        //        //UserInfo.TableDm_Organization.PrimaryKey = new DataColumn[] { UserInfo.TableDm_Organization.Columns["ORGANIZATION_ID"]! };

        //        // Gán lại ds đơn vị cho chuẩn Vì có thể có trường hợp bỏ active
        //        //if (UserInfo.TableDm_Organization.Rows.Count > 0)
        //        //{
        //        //    UserInfo.ListOrganizationID = string.Empty;
        //        //    foreach (DataRow row in UserInfo.TableDm_Organization.Rows)
        //        //    {
        //        //        UserInfo.ListOrganizationID += UserInfo.ListOrganizationID == string.Empty ? row["ORGANIZATION_ID"].ToString()!.Trim() : "," + row["ORGANIZATION_ID"].ToString()!.Trim();
        //        //    }
        //        //}

        //        //filter = "ACTIVE = 1"; //công luôn chuỗi lọc đơn vị
        //        //if (UserInfo.PR_ORGANIZATION_LIST != string.Empty)
        //        //{
        //        //    filter += " AND PR_ORGANIZATION_ID IN " + Functions.PopulateString(UserInfo?.PR_ORGANIZATION_LIST ?? string.Empty);
        //        //}

        //        // Thêm cột IS_CHILDREN để phân quyền hiển thị trên web.
        //        //sql = @"SELECT PR_ORG.*,
        //        //               CASE
        //        //                   WHEN '''' + PR_ORGANIZATION_ID +'''' = PR_LIST_CHILD_ORGANIZATION_ID THEN
        //        //                       CAST(0 AS BIT)
        //        //                   ELSE
        //        //                       CAST(1 AS BIT)
        //        //               END AS IS_CHILDREN
        //        //        FROM UView_PrHrOrganizationParent PR_ORG WHERE " + filter + " ORDER BY INDEX_VIEW, PR_ORGANIZATION_NAME ";
        //        //cmd = _ftsMain.DbMain.CreateCommand(sql);
        //        //UserInfo!.TablePr_Hr_Organization = _ftsMain.DbMain.LoadDataTable(cmd, "DM_PR_HR_ORGANIZATION");

        //        //UserInfo.TablePr_Hr_Organization.PrimaryKey = new DataColumn[] { UserInfo.TablePr_Hr_Organization.Columns["PR_ORGANIZATION_ID"]! };
        //        //// Gán lại ds phòng ban cho chuẩn Vì có thể có trường hợp bỏ active và đơn vị khác.
        //        //if (UserInfo.TablePr_Hr_Organization.Rows.Count > 0)
        //        //{
        //        //    UserInfo.PR_ORGANIZATION_LIST = string.Empty;
        //        //    foreach (DataRow row in UserInfo.TablePr_Hr_Organization.Rows)
        //        //    {
        //        //        string prOrgId = row["PR_ORGANIZATION_ID"]?.ToString() ?? string.Empty;
        //        //        UserInfo.PR_ORGANIZATION_LIST += (UserInfo.PR_ORGANIZATION_LIST == string.Empty) ? prOrgId.Trim() : ("," + prOrgId.Trim());
        //        //    }
        //        //}
        //    }
        //    catch (Exception)
        //    {
        //        //ExceptionManager.SaveLogError("FTSMainBase.SetUserOrganization", ex);
        //    }
        //}

        /// <summary>
        /// Hàm set phân quyền theo phòng ban đơn vị.
        /// Để public cho web gọi
        /// </summary>
        /// <param name="isLoadConfig">Biến lấy cấu hình user từ config hay không. Các service chạy ngầm sẽ khai từ config</param>
        private async Task SyncDevice(XDevice xdevice)
        {
            if (!string.IsNullOrEmpty(xdevice.DEVICE_ID) && xdevice.DEVICE_ID.Trim() != string.Empty)
            {
               await _deviceService.syncDevice(new Device_SessionModel()
                {
                    DEVICE_ID = xdevice.DEVICE_ID,
                    DEVICE_NAME = xdevice.DEVICE_NAME,
                    PLATFORM = xdevice.PLATFORM,
                    OS_VERSION = xdevice.OS_VERSION,
                    APP_VERSION = xdevice.APP_VERSION,
                    REFRESH_TOKEN = xdevice.REFRESH_TOKEN,
                    REFRESH_TOKEN_EXPIRY_DATE = xdevice.REFRESH_TOKEN_EXPIRY_DATE,
                    FCM_TOKEN = xdevice.FCM_TOKEN,
                    USER_ID = xdevice.USER_ID,
                    IP_ADDRESS = xdevice.IP_ADDRESS
               });
            }
        }
        private async Task<Sec_User_Device_SessionModel?> CreateDevice(XDevice xdevice)
        {
            if (!string.IsNullOrEmpty(xdevice.DEVICE_ID) && xdevice.DEVICE_ID.Trim() != string.Empty)
            {

                return await _deviceService.createDevice(new Device_SessionModel()
                {
                    DEVICE_ID = xdevice.DEVICE_ID,
                    DEVICE_NAME = xdevice.DEVICE_NAME,
                    PLATFORM = xdevice.PLATFORM,
                    OS_VERSION = xdevice.OS_VERSION,
                    APP_VERSION = xdevice.APP_VERSION,
                    FCM_TOKEN = xdevice.FCM_TOKEN,
                    USER_ID = xdevice.USER_ID,
                    IP_ADDRESS = xdevice.IP_ADDRESS,
                });
            }
            return null;
        }

        //public static string GetIndependantParentOrganization(DataTable dmorganization, string organizationid)
        //{
        //    DataRow? row = dmorganization.Rows.Find(organizationid);
        //    if (row != null)
        //    {
        //        if (row["ORGANIZATION_TYPE"]?.ToString() == OrganizationType.INDEPENDANT_ORGANIZATION ||
        //            row["ORGANIZATION_TYPE"]?.ToString() == OrganizationType.COMPANY)
        //        {
        //            return row["ORGANIZATION_ID"]?.ToString() ?? string.Empty;
        //        }
        //        else
        //        {
        //            return GetIndependantParentOrganization(dmorganization, row["PARENT_ORGANIZATION_ID"]?.ToString() ?? string.Empty);
        //        }
        //    }
        //    return string.Empty;
        //}

        //public static string GetChildOrganization(DataTable dmorganization, string organizationid)
        //{
        //    string listchild = "" + organizationid + "," + GetChildOrganizationRecursive(dmorganization, organizationid);
        //    if (listchild.Length > 0 && listchild.Substring(listchild.Length - 1, 1) == ",")
        //    {
        //        listchild = listchild.Substring(0, listchild.Length - 1);
        //    }
        //    return listchild;
        //}
        //private static string GetChildOrganizationRecursive(DataTable dmorganization, string organizationid)
        //{
        //    string listchild = string.Empty;
        //    foreach (DataRow row in dmorganization.Rows)
        //    {
        //        if (row["PARENT_ORGANIZATION_ID"].ToString() == organizationid)
        //        {
        //            listchild += "" + row["ORGANIZATION_ID"].ToString() + ",";
        //            listchild += GetChildOrganizationRecursive(dmorganization, row["ORGANIZATION_ID"]?.ToString() ?? string.Empty);
        //        }
        //    }
        //    return listchild;
        //}
        [HttpPost]
        [Authorize(Policy = "SmartOTP")]
        [Route("api/VerifySmartOTP")]
        public async Task<IActionResult> VerifyOtp([FromForm][Required] string userid, 
            [FromForm][Required] string otp, 
            [FromHeader(Name = "client")][Required] string client, 
            [FromHeader(Name = "X-Device-ID")][Required] string? deviceId,
            [FromHeader(Name = "X-IP-Address")] string? ipAddress = "",
            [FromHeader(Name = "X-FCM-Token")] string? fcmToken = "") 
        {
            /*3. Load dữ liệu đăng nhâp trả lại, thông tin token, user_info */
            try
            {
                if (string.IsNullOrWhiteSpace(deviceId))
                    throw new Exception(_userService.TranslateSys("MSG_DEVICE_INVALD", $"Chưa nhập mã thiết bị"));

                PlatformApi? platformApi = (PlatformApi?)HttpContext.Items["PlatformApi"];
                if (platformApi == null || string.IsNullOrWhiteSpace(platformApi.ToString()))
                {
                    throw new Exception(_userService.TranslateSys("MSG_DEVICE_VERIFY_FAILT", $"Không xác thực được thiết bị"));
                }
                int minute = 0;
                string? expiryInMinute = _config["MFA:" + platformApi.ToString() + ":expiryInMinute"];
                if (int.TryParse(expiryInMinute, out int expMin))
                {
                    minute = expMin;
                }

                string? lastMFA = _config["MFA:" + platformApi.ToString() + ":lastMethod"];
                if (string.IsNullOrWhiteSpace(lastMFA))
                {
                    throw new Exception(_userService.TranslateSys("MSG_MFA_CONFIG", $"Chưa cấu hình MFA") + ": " + platformApi);
                }
                string? refreshInDay = _config[$"MFA:{platformApi}:refreshTokenInDay"];
                int rtday = int.TryParse(refreshInDay, out int rtD) ? rtD : 0;


                Sec_User_Device_SessionModel? deviceSession = await _sesionService.DeviceUserAsync(deviceId, userid);
                SmartOTP SMART_TOTP = new()
                {
                    On = _ftsMain.systemVar.list.GetValue<int>("ON_SMART_TOTP", 0),
                    Time = _ftsMain.systemVar.list.GetValue<int>("ON_SMART_TOTP_TIME", 0),
                    Secret = deviceSession.TOTP_SECRET ?? string.Empty,
                    lastMethod = (string.Equals(lastMFA, nameof(MFAType.SmartOtp), StringComparison.OrdinalIgnoreCase)) ? true : false
                };
                if (SMART_TOTP.On == 1)
                {
                    bool IsTotp = Functions.VerifyTOTP(otp, SMART_TOTP.Secret, string.Empty, SMART_TOTP.Time);
                    if (IsTotp)
                    {
                        if (SMART_TOTP.lastMethod)
                        {
                            var entry = _jwt.GetToken(new[] {
                                    new Claim("client", client),
                                    new Claim("user_id", userid!),
                                    new Claim("device_id", deviceId!),
                                    ApiClaim.Default
                                },
                                minute
                            );
                            string refreshToken = Functions.GenerateRefreshToken();
                            await this.SyncDevice(new XDevice()
                            {
                                USER_ID = userid,
                                DEVICE_ID = deviceId,
                                IP_ADDRESS = ipAddress ?? string.Empty,
                                REFRESH_TOKEN = refreshToken,
                                REFRESH_TOKEN_EXPIRY_DATE = DateTime.Now.AddDays(rtday),
                                FCM_TOKEN = fcmToken ?? string.Empty

                            });

                            return Ok(new { Id = 0, Msg = "MSG_VERIFY_SMART_OTP_SUCCESS", entry.Token, entry.Expiry, refreshToken });
                        }
                        return Ok(new { Id = 0, Msg = "MSG_VERIFY_SMART_OTP_SUCCESS" });
                    }
                }
            }
            catch(Exception ex)
            {
                return BadRequest(new Result() { Id = 1, Msg = ex.Message });
            }
            return BadRequest(new Result() { Id = 1, Msg = _userService.TranslateSys("MSG_VERIFY_SMART_OTP_FAULT", $"Xác thực Smart OTP thất bại") });
        }

        [HttpGet]
        [Authorize]
        [Route("api/GetUserInfo")]
        public async Task<IActionResult> GetUserInfo()
        {
            //UserInfo? userInfo = await _userService.GetUserInfoAsync(UserContext.userId);
            //if (userInfo == null || string.IsNullOrEmpty(userInfo.USER_ID))
            //{
            //    throw new Exception("MSG_USERINFO_INVALID");
            //}
            //UserInfoResponse UserInfoRes = new UserInfoResponse(this._ftsMain, userInfo);
            //await this.SetOrganization(UserInfoRes);

            var userInfo = await PermissionCache.GetUserEmployee(UserContext.userId);
            if (userInfo == null || string.IsNullOrEmpty(userInfo.USER_ID))
            {
                throw new Exception(_userService.TranslateSys("MSG_USERINFO_INVALID", "Không tìm thấy thông tin User"));
            }
            UserInfoResponse UserInfoRes = await UserInfoResponse.SetUserInfoResponse(this._ftsMain, userInfo);
            string UserInfoStr = JsonConvert.SerializeObject(UserInfoRes);

            return Ok(new { 
                Id = 0, 
                Msg = _userService.TranslateSys("MSG_GET_USER_INFO_SUCCESS", "Lấy thông tin người dùng thành công"), 
                IS_PORTAL = "IS_PORTAL", 
                UserInfo = UserInfoStr 
            });
        }

        [HttpPost]
        [Route("api/RefreshTokens")]
        public async Task<IActionResult> RefreshTokens(
            [FromForm][Required] string userid,
            [FromHeader(Name = "X-Device-ID")][Required] string deviceId,
            [FromHeader(Name = "client")][Required] string client, 
            [FromHeader(Name = "refreshToken")][Required] string refreshToken)
        {
            try
            {
                int minute = 0;
                PlatformApi? platformApi = (PlatformApi?)HttpContext.Items["PlatformApi"];
                if (platformApi != null && !string.IsNullOrWhiteSpace(platformApi.ToString()))
                {
                    string? expiryInMinute = _config["MFA:" + platformApi.ToString() + ":expiryInMinute"];
                    if (int.TryParse(expiryInMinute, out int expMin))
                    {
                        minute = expMin;
                    }
                }
                string? refreshInDay = _config[$"MFA:{platformApi}:refreshTokenInDay"];
                int rtday = int.TryParse(refreshInDay, out int rtD) ? rtD : 0;

                Sec_User_Device_SessionModel? deviceSession = await _sesionService.DeviceUserActiveAsync(deviceId, userid);
                if (deviceSession == null)
                    throw new Exception(_sesionService.TranslateSys("MSG_DEVICE_SESSION_NOT_FOUND", "Không tìm thất phiên đăng nhập của thiết bị"));
                if(string.IsNullOrWhiteSpace(refreshToken) || string.IsNullOrWhiteSpace(deviceSession.REFRESH_TOKEN))
                    throw new Exception(_sesionService.TranslateSys("MSG_REFRESH_TOKEN_INVALID", "Refresh Token không tồn tại"));
                if (!string.Equals(refreshToken, deviceSession.REFRESH_TOKEN, StringComparison.OrdinalIgnoreCase))
                    throw new Exception(_sesionService.TranslateSys("MSG_REFRESH_TOKEN_NOT_MATCH", "Refresh Token không khớp trong hệ thống"));
                if (deviceSession.REFRESH_TOKEN_EXPIRY_DATE == null || deviceSession.REFRESH_TOKEN_EXPIRY_DATE <= DateTime.Now)
                    throw new Exception(_sesionService.TranslateSys("MSG_REFRESH_TOKEN_EXPIRY", "Refresh Token đã quá hạn"));

                var jwt = _jwt.GetToken(
                    new[] {
                        new Claim("client", client),
                        new Claim("user_id", userid!),
                        new Claim("device_id", deviceId!),
                        ApiClaim.Default,
                    }, minute
                );
                deviceSession.REFRESH_TOKEN = Functions.GenerateRefreshToken();
                deviceSession.REFRESH_TOKEN_EXPIRY_DATE = DateTime.Now.AddDays(rtday);
                deviceSession.LAST_ACCESS_DATE = DateTime.Now;

                _ = await _sesionService.Update<Sec_User_Device_SessionModel>(deviceSession);

                return Ok(new TokenResult { Id = 0, Msg = "MSG_REFRESH_SUCSSES", Token = jwt.Token, Expiry = jwt.Expiry, RefreshToken = deviceSession.REFRESH_TOKEN });

                
            }
            catch (Exception ex) 
            {
                return BadRequest(new Result(ex));
            }
        }

        [HttpPost]
        [Authorize]
        [Route("api/Logout")]
        public async Task<IActionResult> SetIsStateLogout(
            [FromHeader(Name = "UserId")][Required] string userId,
            [FromHeader(Name = "X-Device-ID")][Required] string deviceId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userId))
                {
                    throw new Exception(_sesionService.TranslateSys("MSG_ARGUMENT_INVALID", "Chưa truyền tham số ") + nameof(userId));
                }
                if (string.IsNullOrWhiteSpace(deviceId))
                {
                    throw new Exception(_sesionService.TranslateSys("MSG_ARGUMENT_INVALID", "Chưa truyền tham số ") + nameof(deviceId));
                }
                Sec_User_Device_SessionModel? deviceSession = await _sesionService.DeviceUserActiveAsync(deviceId, userId);
                if (deviceSession == null)
                {
                    throw new Exception(_sesionService.TranslateSys("MSG_DEVICE_SESSION_NOT_FOUND", "Không tìm thất phiên đăng nhập của thiết bị"));
                }
                deviceSession.IS_STATE = false;
                deviceSession.LAST_LOGOUT_DATE = DateTime.UtcNow;
                await _sesionService.Update<Sec_User_Device_SessionModel>(deviceSession);
                return Ok(new Result { Id = 0, Msg = "MSG_SET_IS_LOGOUT_SUCCESS" });
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }

        [HttpGet]
        [Route("api/GetLanguageDefault")]
        public async Task<IActionResult> GetLanguageDefault()
        {
            try
            {
                if (_language == null || string.IsNullOrWhiteSpace(_language.Default) || string.IsNullOrWhiteSpace(_language.LanguageList))
                {
                    throw new Exception(_sesionService.TranslateSys("MSG_LANGUAGE_INVALID", "Ngôn ngữ không tồn tại"));
                }
                return Ok(new { ID = 0, MSG = "", DATA = new { Default = _language.Default, LanguageList = _language.LanguageList } });
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }


        [HttpPost]
        [Authorize]
        [Route("api/CreateAppPIN")]
        public async Task<IActionResult> CreateAppPIN(
            [FromForm][Required] string userid, 
            [FromForm] string pin, 
            [FromHeader(Name = "X-Device-ID")][Required] string deviceId)
        {
            try
            {
                Sec_User_Device_SessionModel? deviceSession = await _sesionService.DeviceUserActiveAsync(deviceId, userid);
                if(deviceSession == null)
                {
                    throw new Exception(_sesionService.TranslateSys("MSG_DEVICE_NOT_FOUND_INVALD", "Không tìm thấy thiết bị"));
                }
                if (!System.Text.RegularExpressions.Regex.IsMatch(pin, @"^\d{6}$"))
                {
                    return BadRequest(new Result(1, _sesionService.TranslateSys("MSG_INVALID_PIN_FORMAT", "Định dạng mã Pin gồm 6 chữ số")));
                }
                deviceSession.APP_PIN = Functions.EncryptRfc2898(pin);
                int result = await _sesionService.Update<Sec_User_Device_SessionModel>(deviceSession, ["APP_PIN"]);
                return Ok(new Result(0, "MSG_CREATE_PIN_SUCCESS"));
            }
            catch (Exception ex) 
            {
                return BadRequest(new Result(ex));
            }
        }

        [HttpPost]
        [Authorize]
        [Route("api/RessetAppPIN")]
        public async Task<IActionResult> ResetAppPIN(
        [FromForm][Required] string userid,
        [FromForm][Required] string password,
        [FromForm] string pin,
        [FromHeader(Name = "X-Device-ID")][Required] string deviceId)
        {
            try
            {
                userid = userid.Trim();
                password = password.Trim();
                pin = pin.Trim();
                deviceId = deviceId.Trim();
                if (string.IsNullOrEmpty(userid))
                {
                    return BadRequest(new Result(1, _sesionService.TranslateSys("MSG_USERID_REQUIRED", "Yêu cầu nhập mã tài khoản")));
                }
                if (string.IsNullOrEmpty(password))
                {
                    if (string.IsNullOrEmpty(pin))
                        return BadRequest(new Result(1, _sesionService.TranslateSys("MSG_PASSWORD_REQUIRED", "Yêu cầu nhập mật khẩu")));
                }
                if (string.IsNullOrEmpty(deviceId))
                {
                    return BadRequest(new Result(1, _sesionService.TranslateSys("MSG_DEVICEID_REQUIRED", "Yêu cầu mã thiết bị")));
                }
                if (string.IsNullOrEmpty(pin))
                {
                    return BadRequest(new Result(1, _sesionService.TranslateSys("MSG_PIN_REQUIRED", "Yêu cầu nhập mã PIN")));
                }
                if (!System.Text.RegularExpressions.Regex.IsMatch(pin, @"^\d{6}$"))
                {
                    return BadRequest(new Result(1, _sesionService.TranslateSys("MSG_INVALID_PIN_FORMAT", "Định dạng mã Pin gồm 6 chữ số")));
                }
                var user = await _userService.CheckUserLoginAsync(userid, password);
                if (!user.isExist)
                {
                    return BadRequest(new Result(1, _sesionService.TranslateSys("MSG_INVALID_USERNAME_OR_PASSWORD", "Sai thông tin người dùng hoặc mật khẩu")));
                }
                Sec_User_Device_SessionModel? deviceSession = await _sesionService.DeviceUserActiveAsync(deviceId, userid);
                if (deviceSession == null)
                {
                    return BadRequest(new Result(1, _sesionService.TranslateSys("MSG_DEVICE_NOT_FOUND", "Không tìm thấy thiết bị")));
                }
                deviceSession.APP_PIN = Functions.EncryptRfc2898(pin);
                int result = await _sesionService.Update<Sec_User_Device_SessionModel>(deviceSession, ["APP_PIN"]);
                return Ok(new Result(0, _sesionService.TranslateSys("MSG_RESET_PIN_SUCCESS", "Đổi mã PIN thành công")));
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }

    }
}
