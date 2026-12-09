using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;
using System.Threading.Tasks;
using FTSvnWeb.Server.Models.Account;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.JSInterop;
using System.Text.Json.Serialization;
using System;
using FTSvnWeb.Server.Base.Singleton;
using Microsoft.AspNetCore.Components;
using static System.Collections.Specialized.BitVector32;
using Newtonsoft.Json;
using StackExchange.Redis;
using System.Security.AccessControl;
using static FTSvnWeb.Server.Base.Singleton.UserData;
using Newtonsoft.Json.Linq;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Main.Utilities;

namespace FTSvnWeb.Server.Base.Scoped
{
    public class CustomAuthenticationStateProvider : AuthenticationStateProvider
    {
        //private MenuAccess _menuAccess { get; set; }
        public SessionService _sessionService { get; private set; }
        private readonly IServerManager _serverManager;
        private readonly ProtectedLocalStorage _protectedLocalStorage;
        private readonly IJSRuntime _jsRuntime;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly LanguageService _languageService;
        private readonly NavigationManager _Navigation;
        private readonly TextKeyService _tkey;
        private bool _isAuthenticated = false;
        public bool _isExist { get; private set; } = false;

        public CustomAuthenticationStateProvider(
            SessionService sessionService,
            IServerManager serverManager,
            ProtectedLocalStorage protectedLocalStorage,
            IJSRuntime jsRuntime,
            IHttpContextAccessor httpContextAccessor,
            LanguageService languageService,
            NavigationManager Navigation,
            TextKeyService tkey)
        {
            _sessionService = sessionService;
            _serverManager = serverManager;
            _protectedLocalStorage = protectedLocalStorage;
            _jsRuntime = jsRuntime;
            _httpContextAccessor = httpContextAccessor;
            _languageService = languageService;
            _Navigation = Navigation;
            _tkey = tkey;
        }

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            try
            {
                _isExist = false;
                string SessionId = _httpContextAccessor.HttpContext?.Request.Cookies["SessionId"]!;
                if (!string.IsNullOrEmpty(SessionId))
                {
                    _sessionService.SessionId = SessionId;
                    var entry = await _serverManager.GetTokenValueAsync(_sessionService.SessionId);
                    if (!string.IsNullOrEmpty(entry.Token))
                    {
                        _sessionService.Token = entry.Token;
                        _sessionService.Expiry = entry.Expiry;
                        string dataCompress = await _serverManager.GetUserDataAsync(entry.UserId);
                        SessionData sessionData = JsonConvert.DeserializeObject<SessionData>(Functions.Decompress(dataCompress))!;
                        if (sessionData != null && !string.IsNullOrEmpty(sessionData.USER_ID) && !string.IsNullOrEmpty(sessionData.EMPLOYEE_ID))
                        {
                            /*  Cần bốc ra ngoài */
                            //string language = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", "lang");
                            //if (!string.IsNullOrEmpty(language))
                            //{
                            //    _sessionService.lang = language;
                            //}
                            _isExist = true;
                            _sessionService.Set(sessionData);
                            //bool isAccess = false;
                            string Url = _Navigation.ToBaseRelativePath(_Navigation.Uri);
                            if(string.IsNullOrEmpty(Url) || Url == "/" || Url == "login" || Url == "/login")
                            {
                                
                            }
                            else 
                            {
                                //(isAccess, MenuAccess? ma) = await JsInteropStatic.Access(_sessionService, Url);
                                //_menuAccess = ma ?? new MenuAccess(_sessionService.MENU_ID, false);
                                //if (isAccess)
                                //{
                                //    /*  Cần bốc ra ngoài */
                                //    //_tkey.GetSessionLang();
                                //    //await _jsRuntime.InvokeVoidAsync("AppStorage.setSession", new ResponseData() { MENU_ID = ma?.MENU_ID });
                                //}
                                //else
                                //{
                                    
                                //    return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
                                //}
                            }
                            _isAuthenticated = true;
                            return await CreateAuthenticatedState();
                        }
                    }                    
                }
            }
            catch (Exception)
            {
                _sessionService.Clear();
                _isAuthenticated = false;
                try
                {
                    await _jsRuntime.InvokeVoidAsync("AppStorage.removeSession", new SessionData(false));
                    await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", "मेनू");
                    //await _protectedLocalStorage.DeleteAsync("UserInfo");
                }
                catch { }
            }

            return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
        }

        //public void SetPrerenderingCompleted()
        //{
        //    // Không cần thiết nữa vì đã loại bỏ _isPrerendering
        //    NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        //}

        private async Task<AuthenticationState> CreateAuthenticatedState()
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, _sessionService.USER_NAME ?? string.Empty),
                new Claim(ClaimTypes.NameIdentifier, _sessionService.USER_ID ?? string.Empty),
                new Claim(ClaimTypes.Role, _sessionService.USER_GROUP_ID ?? string.Empty),
                new Claim("USER_TYPE", _sessionService.USER_TYPE ?? string.Empty),
                new Claim("EMPLOYEE_ID", _sessionService.EMPLOYEE_ID ?? string.Empty),
                new Claim("POSITION_ID", _sessionService.POSITION_ID ?? string.Empty),
                new Claim("PR_ORGANIZATION_ID", _sessionService.PR_ORGANIZATION_ID ?? string.Empty),
                new Claim("ORGANIZATION_ID", _sessionService.ORGANIZATION_ID ?? string.Empty),
                new Claim("COMPANY_NAME", _sessionService.COMPANY_NAME ?? string.Empty),
                new Claim(ClaimTypes.Expired, _sessionService.Expiry.ToString("yyyy-MM-dd HH:mm:ss"))
            };

            var identity = new ClaimsIdentity(claims, "SessionAuth");
            var user = new ClaimsPrincipal(identity);
            return await Task.FromResult(new AuthenticationState(user));
        }

        public record ActionState(string action = "login", string language = "");

        public async Task UpdateAuthenticationStateAsync(SessionService sessionService, ActionState actionState)
        {
            if (!string.IsNullOrEmpty(sessionService.Token) && !string.IsNullOrEmpty(sessionService.SessionId))
            {
                try
                {
                    if(actionState.action == "logout")
                    {
                        _isAuthenticated = false;
                        sessionService.Clear();
                        await _serverManager.RemoveTokenAsync(sessionService.SessionId, sessionService.USER_ID);
                        try
                        {
                            await _protectedLocalStorage.SetAsync("authStatus", "loggedOut");
                            await _jsRuntime.InvokeVoidAsync("AppStorage.removeSession", new SessionData(false));
                            await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", "मेनू");
                        }
                        catch { }
                        var anonymous = new ClaimsPrincipal(new ClaimsIdentity());
                        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(anonymous)));
                        return;
                    }
                    

                    // Lấy ngôn ngữ từ trình duyệt
                    string langu = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", "lang");
                    langu = !string.IsNullOrEmpty(langu) ? langu : _languageService.Default;
                    if (!string.IsNullOrEmpty(langu) && langu != actionState.language)
                    {
                        if (!string.IsNullOrEmpty(actionState.language))
                        {
                            langu = actionState.language;
                            await _jsRuntime.InvokeVoidAsync("AppStorage.setLocal", new { lang = actionState.language });
                        }
                        else
                        {
                            await _jsRuntime.InvokeVoidAsync("AppStorage.setLocal", new { lang = langu });
                        }

                    }
                    
                    _sessionService.SessionId = sessionService.SessionId;
                    _sessionService.Token = sessionService.Token;
                    _sessionService.Expiry = sessionService.Expiry;
                    _sessionService.USER_ID = sessionService.USER_ID ?? string.Empty;
                    _sessionService.USER_NAME = sessionService.USER_NAME ?? string.Empty;
                    _sessionService.USER_TYPE = sessionService.USER_TYPE ?? string.Empty;
                    _sessionService.USER_GROUP_ID = sessionService.USER_GROUP_ID ?? string.Empty;
                    _sessionService.LIST_USER_GROUP = sessionService.LIST_USER_GROUP ?? string.Empty;
                    _sessionService.COMPANY_NAME = sessionService.COMPANY_NAME ?? string.Empty;
                    _sessionService.EMPLOYEE_ID = sessionService.EMPLOYEE_ID ?? string.Empty;
                    _sessionService.EMPLOYEE_NAME = sessionService.EMPLOYEE_NAME ?? string.Empty;
                    _sessionService.ORGANIZATION_ID = sessionService.ORGANIZATION_ID ?? string.Empty;
                    _sessionService.ORGANIZATION_NAME = sessionService.ORGANIZATION_NAME ?? string.Empty;
                    _sessionService.ORGANIZATION_NAME_SHORT = sessionService.ORGANIZATION_NAME_SHORT ?? string.Empty;
                    _sessionService.ORGANIZATION_LIST = sessionService.ORGANIZATION_LIST ?? string.Empty;
                    _sessionService.PR_ORGANIZATION_ID = sessionService.PR_ORGANIZATION_ID ?? string.Empty;
                    _sessionService.PR_ORGANIZATION_NAME = sessionService.PR_ORGANIZATION_NAME ?? string.Empty;
                    _sessionService.PR_ORGANIZATION_LIST = sessionService.PR_ORGANIZATION_LIST ?? string.Empty;
                    _sessionService.POSITION_ID = sessionService.POSITION_ID ?? string.Empty;
                    _sessionService.POSITION_NAME = sessionService.POSITION_NAME ?? string.Empty;
                    _sessionService.FTSVNCUSTOMER = sessionService.FTSVNCUSTOMER ?? string.Empty;
                    _sessionService.AccessUrl = sessionService.AccessUrl;
                    _sessionService.lang = langu ;
                    SessionData sessionData = new SessionData(sessionService, false);

                    string compress = Functions.Compress(JsonConvert.SerializeObject(sessionData));
                    await _serverManager.SetTokenAsync(_sessionService.SessionId, _sessionService.Token, _sessionService.USER_ID, compress, _sessionService.Expiry);

                    //await _protectedLocalStorage.SetAsync("UserInfo", sessionData);
                    await _jsRuntime.InvokeVoidAsync("AppStorage.setSession", new SessionDataForJs(sessionService));
                    _isAuthenticated = true;
                    NotifyAuthenticationStateChanged(Task.FromResult(await CreateAuthenticatedState()));
                }
                catch (Exception)
                {
                    _isAuthenticated = false;
                    sessionService.Clear();
                    await _serverManager.RemoveTokenAsync(sessionService.SessionId, sessionService.USER_ID);
                    //await _protectedLocalStorage.DeleteAsync("UserInfo");
                    try
                    {
                        await _jsRuntime.InvokeVoidAsync("AppStorage.removeSession", new SessionData(false));
                        await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", "मेनू");
                    }
                    catch { }
                    var anonymous = new ClaimsPrincipal(new ClaimsIdentity());
                    NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(anonymous)));
                }
            }
            else
            {
                _isAuthenticated = false;
                sessionService.Clear();
                //await _protectedLocalStorage.DeleteAsync("UserInfo");
                try
                {
                    await _jsRuntime.InvokeVoidAsync("AppStorage.removeSession", new SessionData(false));
                    await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", "मेनू");
                }
                catch { }
                var anonymous = new ClaimsPrincipal(new ClaimsIdentity());
                NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(anonymous)));
            }
        }

    }
    // Class để lưu trữ dữ liệu phiên
    public class SessionData
    {
        private string _sessionId = string.Empty;
        private string _token = string.Empty;
        private readonly bool _allowGet; // Cờ kiểm soát get

        [System.Text.Json.Serialization.JsonConstructor]
        public SessionData()
        {
            _allowGet = false;
        }
        public SessionData(bool allowGet = false)
        {
            _allowGet = allowGet;
        }
        public SessionData(SessionService Session, bool allowGet = false)
        {
            _allowGet = allowGet;
            SessionId = Session.SessionId;
            Token = Session.Token;
            USER_ID = Session.USER_ID;
            USER_NAME = Session.USER_NAME;
            USER_TYPE = Session.USER_TYPE;
            USER_GROUP_ID = Session.USER_GROUP_ID;
            LIST_USER_GROUP = Session.LIST_USER_GROUP;
            COMPANY_NAME = Session.COMPANY_NAME;
            EMPLOYEE_ID = Session.EMPLOYEE_ID;
            EMPLOYEE_NAME = Session.EMPLOYEE_NAME;
            ORGANIZATION_ID = Session.ORGANIZATION_ID;
            ORGANIZATION_NAME = Session.ORGANIZATION_NAME;
            ORGANIZATION_NAME_SHORT = Session.ORGANIZATION_NAME_SHORT;
            ORGANIZATION_LIST = Session.ORGANIZATION_LIST;
            PR_ORGANIZATION_ID = Session.PR_ORGANIZATION_ID;
            PR_ORGANIZATION_NAME = Session.PR_ORGANIZATION_NAME;
            PR_ORGANIZATION_LIST = Session.PR_ORGANIZATION_LIST;
            POSITION_ID = Session.POSITION_ID;
            POSITION_NAME = Session.POSITION_NAME;
            FTSVNCUSTOMER = Session.FTSVNCUSTOMER;
            LANGUAGE = Session.lang;
            AccessUrl = Session.AccessUrl;
        }
        /// <summary>
        /// Bỏ qua không cho convert SessionId sang json
        /// </summary>
        [System.Text.Json.Serialization.JsonIgnore] 
        [Newtonsoft.Json.JsonIgnore]
        public string SessionId
        {
            set => _sessionId = value;
            get
            {
                if (!_allowGet)
                    throw new InvalidOperationException("Reading SessionId is not allowed.");
                return _sessionId;
            }
        }
        /// <summary>
        /// Bỏ qua không cho convert Token sang json
        /// </summary>
        [System.Text.Json.Serialization.JsonIgnore]
        [Newtonsoft.Json.JsonIgnore]
        public string Token
        {
            set => _token = value;
            get
            {
                if (!_allowGet)
                    throw new InvalidOperationException("Reading Token is not allowed.");
                return _token;
            }
        }
        [JsonPropertyName("USER_ID")]
        public string USER_ID { get; set; } = string.Empty;
        [JsonPropertyName("USER_NAME")]
        public string USER_NAME { get; set; } = string.Empty;
        [JsonPropertyName("USER_TYPE")]
        public string USER_TYPE { get; set; } = string.Empty;
        [JsonPropertyName("USER_GROUP_ID")]
        public string USER_GROUP_ID { get; set; } = string.Empty;
        [JsonPropertyName("LIST_USER_GROUP")]
        public string LIST_USER_GROUP { get; set; } = string.Empty;
        [JsonPropertyName("COMPANY_NAME")]
        public string COMPANY_NAME { get; set; } = string.Empty;
        [JsonPropertyName("EMPLOYEE_ID")]
        public string EMPLOYEE_ID { get; set; } = string.Empty;
        [JsonPropertyName("EMPLOYEE_NAME")]
        public string EMPLOYEE_NAME { get; set; } = string.Empty;
        [JsonPropertyName("ORGANIZATION_ID")]
        public string ORGANIZATION_ID { get; set; } = string.Empty;
        [JsonPropertyName("ORGANIZATION_NAME")]
        public string ORGANIZATION_NAME { get; set; } = string.Empty;
        [JsonPropertyName("ORGANIZATION_NAME_SHORT")]
        public string ORGANIZATION_NAME_SHORT { get; set; } = string.Empty;
        [JsonPropertyName("ORGANIZATION_LIST")]
        public string ORGANIZATION_LIST { get; set; } = string.Empty;
        [JsonPropertyName("PR_ORGANIZATION_ID")]
        public string PR_ORGANIZATION_ID { get; set; } = string.Empty;
        [JsonPropertyName("PR_ORGANIZATION_NAME")]
        public string PR_ORGANIZATION_NAME { get; set; } = string.Empty;
        [JsonPropertyName("PR_ORGANIZATION_LIST")]
        public string PR_ORGANIZATION_LIST { get; set; } = string.Empty;
        [JsonPropertyName("POSITION_ID")]
        public string POSITION_ID { get; set; } = string.Empty;
        [JsonPropertyName("POSITION_NAME")]
        public string POSITION_NAME { get; set; } = string.Empty;
        [JsonPropertyName("FTSVNCUSTOMER")]
        public string FTSVNCUSTOMER { get; set; } = string.Empty;
        [JsonPropertyName("LANGUAGE")]
        public string LANGUAGE { get; set; } = string.Empty;
        [JsonPropertyName("AccessUrl")]
        public Dictionary<string, MenuAccess> AccessUrl { get; set; } = new Dictionary<string, MenuAccess>();

    }

    public class SessionDataForJs
    {
        [JsonPropertyName("USER_ID")]
        public string USER_ID { get; set; } = string.Empty;
        [JsonPropertyName("USER_NAME")]
        public string USER_NAME { get; set; } = string.Empty;
        [JsonPropertyName("USER_TYPE")]
        public string USER_TYPE { get; set; } = string.Empty;
        [JsonPropertyName("USER_GROUP_ID")]
        public string USER_GROUP_ID { get; set; } = string.Empty;
        [JsonPropertyName("LIST_USER_GROUP")]
        public string LIST_USER_GROUP { get; set; } = string.Empty;
        [JsonPropertyName("COMPANY_NAME")]
        public string COMPANY_NAME { get; set; } = string.Empty;
        [JsonPropertyName("EMPLOYEE_ID")]
        public string EMPLOYEE_ID { get; set; } = string.Empty;
        [JsonPropertyName("EMPLOYEE_NAME")]
        public string EMPLOYEE_NAME { get; set; } = string.Empty;
        [JsonPropertyName("ORGANIZATION_ID")]
        public string ORGANIZATION_ID { get; set; } = string.Empty;
        [JsonPropertyName("ORGANIZATION_NAME")]
        public string ORGANIZATION_NAME { get; set; } = string.Empty;
        [JsonPropertyName("ORGANIZATION_NAME_SHORT")]
        public string ORGANIZATION_NAME_SHORT { get; set; } = string.Empty;
        [JsonPropertyName("ORGANIZATION_LIST")]
        public string ORGANIZATION_LIST { get; set; } = string.Empty;
        [JsonPropertyName("PR_ORGANIZATION_ID")]
        public string PR_ORGANIZATION_ID { get; set; } = string.Empty;
        [JsonPropertyName("PR_ORGANIZATION_NAME")]
        public string PR_ORGANIZATION_NAME { get; set; } = string.Empty;
        [JsonPropertyName("PR_ORGANIZATION_LIST")]
        public string PR_ORGANIZATION_LIST { get; set; } = string.Empty;
        [JsonPropertyName("POSITION_ID")]
        public string POSITION_ID { get; set; } = string.Empty;
        [JsonPropertyName("POSITION_NAME")]
        public string POSITION_NAME { get; set; } = string.Empty;
        [JsonPropertyName("FTSVNCUSTOMER")]
        public string FTSVNCUSTOMER { get; set; } = string.Empty;
        [JsonPropertyName("LANGUAGE")]
        public string LANGUAGE { get; set; } = string.Empty;

        public SessionDataForJs(SessionService Session)
        {
            USER_ID = Session.USER_ID;
            USER_NAME = Session.USER_NAME;
            USER_TYPE = Session.USER_TYPE;
            USER_GROUP_ID = Session.USER_GROUP_ID;
            LIST_USER_GROUP = Session.LIST_USER_GROUP;
            COMPANY_NAME = Session.COMPANY_NAME;
            EMPLOYEE_ID = Session.EMPLOYEE_ID;
            EMPLOYEE_NAME = Session.EMPLOYEE_NAME;
            ORGANIZATION_ID = Session.ORGANIZATION_ID;
            ORGANIZATION_NAME = Session.ORGANIZATION_NAME;
            ORGANIZATION_NAME_SHORT = Session.ORGANIZATION_NAME_SHORT;
            ORGANIZATION_LIST = Session.ORGANIZATION_LIST;
            PR_ORGANIZATION_ID = Session.PR_ORGANIZATION_ID;
            PR_ORGANIZATION_NAME = Session.PR_ORGANIZATION_NAME;
            PR_ORGANIZATION_LIST = Session.PR_ORGANIZATION_LIST;
            POSITION_ID = Session.POSITION_ID;
            POSITION_NAME = Session.POSITION_NAME;
            FTSVNCUSTOMER = Session.FTSVNCUSTOMER;
            LANGUAGE = Session.lang;
        }
    }

    public class ResponseData
    {
        [System.Text.Json.Serialization.JsonConstructor]
        [Newtonsoft.Json.JsonConstructor]
        public ResponseData()
        {
            MENU_ID = string.Empty;
        }

        [JsonPropertyName("MENU_ID")]
        public required string? MENU_ID { get; set; }
    }
}