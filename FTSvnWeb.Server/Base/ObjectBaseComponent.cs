using axRazor.Components;
//using Telerik.Blazor.Components;
using axRazor.Shared;
using FTSvnWeb.Server.Base.Scoped;
using FTSvnWeb.Server.Base.Singleton;
using FTSvnWeb.Server.Extensions;
using FTSvnWeb.Server.Models.Account;
using FTSvnWeb.Server.Shared;
using Main.Dtos;
using Main.Extensions;
using Main.Utilities;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Share.Auth;
using Share.Hrm.Hr;
using Share.Sys;
using System;
using System.ComponentModel;
using System.Data;
using System.Dynamic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using static axRazor.Components.AxComboBox;
using static FTSvnWeb.Server.Base.Singleton.UserData;
using static System.Net.WebRequestMethods;
using static System.Runtime.InteropServices.JavaScript.JSType;
//using Telerik.Windows.Documents.Model.Drawing.Charts;

namespace FTSvnWeb.Server.Base
{
    public abstract class ObjectBaseComponent : ComponentBase, IDisposable
    {
        // Vẫn phải dùng DI để quản lý HttpClient an toàn!
        // Inject một Service API cơ sở (Non-Generic)
        //[Inject]
        //protected IApiBaseService ApiService { get; set; } = default!;
        [Inject]
        protected HttpService Http { get; set; } = default!;
        [Inject] public SystemVarService? systemVar { get; set; }
        [Inject] protected CustomAuthenticationStateProvider? AuthProvider { get; set; }
        [Inject]
        protected NavigationManager? Navigation { get; set; }
        [Inject] public SessionService? Session { get; set; }
        [Inject] public TextKeyService? tkey { get; set; }
        [Inject] protected Microsoft.JSInterop.IJSRuntime? JS { get; set; }
        [Inject] protected JsInteropBridge JsBridge { get; set; } = default!;
        [Inject]
        protected InitializedLayoutService? ILayout { get; set; }
        [Inject]
        protected ConfigService? Config { get; set; }
        
        [CascadingParameter]
        protected Task<AuthenticationState> AuthenticationStateTask { get; set; } = default!;


        protected EditContext? _ctx;
        //private NavMenu NavMenuComponent;
        protected bool _isReady = false;
        protected bool _isExpired = false;
        protected bool _isAccess = false;
        protected bool _hasChanged = false;
        protected bool _isRedirectAccessDenied = false;
        protected readonly Dictionary<string, Func<object?, Task<Result>>> _actions = new();
        protected AuthenticationState? authState;
        protected dynamic model = new AxObservableObject();
        protected AxWindow? ref_dialogDefault;
        protected Dictionary<string, object> systemValue = new ();
        protected Dictionary<string, object> defaultValue = new ();
        protected string gridConfig = string.Empty;
        //protected List<Sys_GridModel> gridColumn = new();
        protected List<SourceColumn> GridSource { get; set; } = new List<SourceColumn>();
        protected IDictionary<string, string> HeaderData { get; set; } = new Dictionary<string, string>();
        protected object ReadParams { get; set; } = new {};
        public record SysObject (string endpoint, object args, string data);
        protected SysObject sysObject { get; set; } = default!;
        protected Func<string?, string, string> GetTKeyAccessor =>
        (keyname, defaultText) =>
        {
            // Sử dụng TextKeyService đã được tiêm (tkey)
            return tkey?[keyname!, defaultText] ?? defaultText;
        };
        protected T? GetRequest<T>(string key)
        {
            if(Navigation != null)
            {
                var uri = Navigation.ToAbsoluteUri(Navigation.Uri);
                if (QueryHelpers.ParseQuery(uri.Query).TryGetValue(key, out var value))
                {
                    string stringValue = value.ToString();

                    // 1. Xử lý logic giống hệt hàm JS của bạn (cho kiểu bool)
                    if (typeof(T) == typeof(bool) || typeof(T) == typeof(bool?))
                    {
                        if (string.Equals(stringValue, "true", StringComparison.OrdinalIgnoreCase))
                            return (T)(object)true;
                        if (string.Equals(stringValue, "false", StringComparison.OrdinalIgnoreCase))
                            return (T)(object)false;
                    }

                    // 2. Tự động chuyển đổi sang các kiểu khác (int, double, string, Guid...)
                    try
                    {
                        var converter = System.ComponentModel.TypeDescriptor.GetConverter(typeof(T));
                        return (T?)converter.ConvertFromString(stringValue);
                    }
                    catch
                    {
                        return default;
                    }
                }
            }
            return default;
        }
        //private DotNetObjectReference<JsInteropBridge>? DotNetHelper;
        protected virtual SysObject CreateSysObject()
        {
            return default!;
            //return new SysObject(
            //    endpoint: "api/SysObject",
            //    args: new string[] { },
            //    data: string.Empty
            //);
        }
        public virtual async Task GetSysObjectAsync()
        {
            sysObject = CreateSysObject();
            if (sysObject != null && !string.IsNullOrEmpty(sysObject.endpoint))
            {
                var response = await Http.GetAsync(sysObject.endpoint + sysObject.args.ToQueryString(), true);
                if (response.IsSuccessStatusCode)
                {
                    string jsonResponse = await response.Content.ReadAsStringAsync();
                    Result rs = System.Text.Json.JsonSerializer.Deserialize<Result>(jsonResponse, new JsonSerializerOptions
                    {
                        // Bật chính sách đặt tên camelCase để khớp với JSON
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                    })!;
                    if (rs.Data is JsonElement element)
                    {
                        sysObject = sysObject with
                        {
                            data = element.ValueKind == JsonValueKind.String
                            ? element.GetString() ?? string.Empty
                            : element.GetRawText()
                        };
                    }
                    else
                    {
                        sysObject = sysObject with { data = rs.Data ?? string.Empty };
                    }
                }
            }
        }
        
        #region Đăng ký action cho component cha và con 
        protected void Register(string name, Func<object?, Task<Result>> action)
        {
            if (!_actions.ContainsKey(name))
                _actions.Add(name, action);
        }
        public async Task<Result> Dispatch(string name, object? data = null)
        {
            if (_actions.TryGetValue(name, out var action))
            {
                return await action.Invoke(data);
            }
            return new Result(-2, $"Action '{name}' not found");
        }

        protected virtual async Task<Result> ExcuteUIDefault(object? data)
        {
            if (ref_dialogDefault != null)
                await ref_dialogDefault.Open();
            return new Result(0, string.Empty);
        }
        #endregion


        // Thuộc tính để giữ dữ liệu phải được khai báo ở lớp con
        // (Ví dụ: public LeaveRequest DataItem { get; set; })
        // 1. Hàm READ: Phải trả về Object hoặc String JSON
        [JSInvokable]
        public async Task<object?> Read(string endpoint, string data)
        {
            return await ReadDataAsync(endpoint, data);
        }
        //public virtual async Task ReadComponent(string data)
        //{
        //    await ReadDataAsync("api/api123", data);
        //}
        protected virtual async Task<Result> ReadDataAsync(string endpoint, string data)
        {
            Result rs = new Result();
            var response = await Http.GetAsync(endpoint + data.ToQueryString(), true);
            if (response.IsSuccessStatusCode)
            {
                string jsonResponse = await response.Content.ReadAsStringAsync();
                rs = System.Text.Json.JsonSerializer.Deserialize<Result>(jsonResponse, new JsonSerializerOptions
                {
                    // Bật chính sách đặt tên camelCase để khớp với JSON
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                })!;
            }
            else
            {
                rs = new Result(1, $@"{response.StatusCode}:{rs.Msg}");
            }
            return rs;
        }

        // 2. Hàm UPDATE/DELETE: Phải nhận Object hoặc String JSON
        public async Task UpdateDataAsync(string endpoint, object dataToSave)
        {
            // Lớp con phải truyền đối tượng dữ liệu và endpoint cụ thể.
            //await ApiService.ExecuteUpdateAsync(endpoint, dataToSave);
        }
        protected virtual void GetSystemVars() {
        
        }
        protected virtual void GetDefaultConfig() {
            if (Config?.Default?.TryGetValue(Session?.MENU_ID!, out object? value) ?? false && value != null)
            {
                // Chuyển đổi JsonElement thành chuỗi JSON, sau đó deserialize thành Dictionary
                try
                {
                    Dictionary<string, object>? defaultDictionary = JsonConvert.DeserializeObject<Dictionary<string, object>>(value.ToString() ?? string.Empty);
                    if (defaultDictionary != null)
                    {
                        defaultValue = defaultDictionary;
                    }
                }
                catch{ }
            }
            
            //this.GetDefaultValue();
        }
        protected virtual string GridConfigToQuery(string menu) => new Dictionary<string, object>() { 
            { "id", menu },
            { "gridlist", string.Empty }
        }.ToQueryString();
        protected virtual async Task GetGridConfig()
        {
            try
            {
                string menu = Session?.MENU_ID ?? string.Empty;
                List<Sys_GridModel>? gridColumn = default;
                if (Config != null && Config.SysGrid.ContainsKey(menu) && Config.SysGrid[menu].Count > 0)
                {
                    gridColumn = Config.SysGrid[menu].ToList();
                }
                else
                {
                    if (ILayout != null)
                    {
                        gridColumn = await ILayout.onGetGridConfig(this.GridConfigToQuery(menu));
                    }
                    if (gridColumn is not null && gridColumn.Count > 0)
                    {
                        /* Tạm thời đóng dòng này. Chưa đẩy dữ liệu cột lên JS vội */
                        //gridConfig = JsonConvert.SerializeObject(gridColumn);
                        
                        if (Config != null)
                        {
                            Config.SysGrid[menu] = gridColumn.ToList();
                        }
                    }
                }
                if(gridColumn is not null)
                {
                    if (ILayout != null)
                    {
                        GridSource = ILayout.ToGridSource(gridColumn, tkey);
                    }
                }
                
            }
            catch (Exception ex)
            {
                if(ILayout != null) await ILayout.alert(ex.Message);
            }
            
        }
        protected virtual async void SetJSDefault()
        {
            object define = new
            {
                systemVar = systemValue,
                configVar = defaultValue,
                gridInfo = gridConfig,
                sys = sysObject?.data ?? new object {},
                componentName = this.GetType().Name
            };
            try
            {
                await JS!.InvokeVoidAsync("AppStorage.setDefineGlobal", define);
            }
            catch (Exception) { }

        }
        protected virtual async Task Alert(string msg) 
            => await (JS?.InvokeVoidAsync("axAlert", msg).AsTask() ?? Task.CompletedTask);

        protected virtual async Task OnSave<T>(MouseEventArgs e, AxGrid<T>? grid)
            where T : class, new()
        {
            try
            {
                if (grid == null)
                    throw new InvalidOperationException("MSG_INVALID_GRID");

                string actionApi = string.Empty;
                if (grid._lastAction == "Add")
                {
                    actionApi = grid.Action?.Create ?? string.Empty;
                }
                else
                {
                    actionApi = grid.Action?.Update ?? string.Empty;
                }
                if (string.IsNullOrWhiteSpace(actionApi))
                    throw new ArgumentException("MSG_INVALID_ARGUMENT", nameof(actionApi));
                
                if(grid.Value != null)
                {
                    Dictionary<string, object> keyValues = new Dictionary<string, object>()
                    {
                        { "Data", grid.Value },
                    };
                    Result? result = default;
                    var response = await Http.PostAsJsonAsync(actionApi, keyValues, true);
                    if (response.IsSuccessStatusCode)
                    {
                        result = await response.Content.ReadFromJsonAsync<Result>(new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    }
                    else
                    {
                        // 1. Đảm bảo đọc nội dung lỗi từ API
                        var errorContent = await response.Content.ReadAsStringAsync();
                        // Giả sử API trả về đối tượng Ex khi có lỗi 4xx/5xx
                        result = System.Text.Json.JsonSerializer.Deserialize<Result>(errorContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if(result != null)
                            throw new Exception(result.Msg);
                    }
                    if (result == null)
                        throw new Exception("MSG_RESULT_NULL");
                    if (result.Id != 0)
                        throw new Exception(result.Msg);
                }
                
            }
            catch (Exception ex)
            {
                await Alert(ex.Message);
            }
        }
        protected virtual async Task OnUpsert<T>(MouseEventArgs e, AxGrid<T>? grid)
            where T : class, new()
        {
            try
            {
                if (grid == null) 
                    throw new InvalidOperationException("MSG_INVALID_GRID");

                string actionApi = grid.Action?.Upsert ?? string.Empty;

                if (string.IsNullOrWhiteSpace(actionApi))
                    throw new ArgumentException("MSG_INVALID_ARGUMENT", nameof(actionApi));

                if(grid.Value != null)
                {
                    Result? result = default;
                    DataChanges<T> dataChanges = (await grid.GetUpsertChangesAsync()).ToDataChanges<T>();

                    if (dataChanges != null && dataChanges.data.Count > 0)
                    {
                        Dictionary<string, object> keyValues = new Dictionary<string, object>()
                    {
                        { "Data", dataChanges },
                        //{ "localNetWork", "Web" },
                    };
                        var response = await Http.PostAsJsonAsync(actionApi, keyValues, true);
                        if (response.IsSuccessStatusCode)
                        {
                            result = await response.Content.ReadFromJsonAsync<Result>(new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        }
                        else
                        {
                            // 1. Đảm bảo đọc nội dung lỗi từ API
                            var errorContent = await response.Content.ReadAsStringAsync();
                            // Giả sử API trả về đối tượng Ex khi có lỗi 4xx/5xx
                            result = System.Text.Json.JsonSerializer.Deserialize<Result>(errorContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                            if (result != null)
                                throw new Exception(result.Msg);
                        }
                    }

                    if (result == null)
                        throw new Exception("MSG_RESULT_NULL");
                    if (result.Id != 0)
                        throw new Exception(result.Msg);
                }
                
            }
            catch (Exception ex)
            {
                await Alert(ex.Message);
            }
            
        }
        protected virtual async Task OnDelete<T>(MouseEventArgs e, AxGrid<T>? grid)
            where T : class, new()
        {
            try
            {
                if (grid == null)
                    throw new InvalidOperationException("MSG_INVALID_GRID");

                string actionApi = grid.Action?.Upsert ?? string.Empty;

                if (string.IsNullOrWhiteSpace(actionApi))
                    throw new ArgumentException("MSG_INVALID_ARGUMENT", nameof(actionApi));

                if (grid.Value != null)
                {
                    Result? result = default;
                    DataChanges<T> dataChanges = (await grid.GetUpsertChangesAsync()).ToDataChanges<T>();

                    if (dataChanges != null && dataChanges.data.Count > 0)
                    {
                        Dictionary<string, object> keyValues = new Dictionary<string, object>()
                    {
                        { "Data", dataChanges },
                        //{ "localNetWork", "Web" },
                    };
                        var response = await Http.PostAsJsonAsync(actionApi, keyValues, true);
                        if (response.IsSuccessStatusCode)
                        {
                            result = await response.Content.ReadFromJsonAsync<Result>(new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        }
                        else
                        {
                            // 1. Đảm bảo đọc nội dung lỗi từ API
                            var errorContent = await response.Content.ReadAsStringAsync();
                            // Giả sử API trả về đối tượng Ex khi có lỗi 4xx/5xx
                            result = System.Text.Json.JsonSerializer.Deserialize<Result>(errorContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                            if (result != null)
                                throw new Exception(result.Msg);
                        }
                    }

                    if (result == null)
                        throw new Exception("MSG_RESULT_NULL");
                    if (result.Id != 0)
                        throw new Exception(result.Msg);
                }

            }
            catch (Exception ex)
            {
                await Alert(ex.Message);
            }

        }

        //protected virtual void InitModelContext()
        //{
        //    if (model == null) return;
        //    // 1. Khởi tạo các "vùng chứa" dữ liệu
        //    model.row = new LeaveAboutModel();
        //    model.filter = new ServerFilter();
        //    // Gán các mã động cho Filter (STATUS không cần khai báo trong ServerFilter)
        //    model.filter.STATUS = "DRAFT";
        //    // 2. Tạo EditContext sau khi model đã "đầy đủ phụ tùng"
        //    _ctx = new EditContext(model);
        //    // 3. Đăng ký sự kiện theo dõi biến động dữ liệu
        //    // Cái này cực quan trọng để EditForm nhận biết được hàng Dynamic (Dictionary) thay đổi
        //    var notifyModel = model as System.ComponentModel.INotifyPropertyChanged;
        //    if (notifyModel != null)
        //    {
        //        notifyModel.PropertyChanged += (s, e) =>
        //        {
        //            if (_ctx != null && !string.IsNullOrEmpty(e.PropertyName))
        //            {
        //                // Thông báo cho EditContext rằng trường e.PropertyName đã thay đổi
        //                _ctx.NotifyFieldChanged(new FieldIdentifier(model, e.PropertyName));
        //            }
        //        };
        //    }
        //}
        //protected virtual void GetDefaultValue() 
        //{

        //}
        protected override void OnInitialized()
        {
            Register("ExcuteUIDefault", ExcuteUIDefault);
            // ĐĂNG KÝ: Component đăng ký hàm ReadData của nó với Bridge
            // Truyền chính đối tượng này (this) vào Bridge
            JsBridge.RegisterComponent(this.GetType().Name, this);
            //base.OnInitialized();
        }
        protected virtual async Task InitializedAsync() {
            await Task.CompletedTask;
        }
        protected override async Task OnInitializedAsync()
        {
            if (AuthenticationStateTask != null)
            {
                authState = await AuthenticationStateTask;
            }
            if (authState == null || !(authState?.User.Identity?.IsAuthenticated ?? true))
            {
                if (AuthProvider != null)
                {
                    authState = await AuthProvider.GetAuthenticationStateAsync();
                }
            }
            if (authState != null && (authState?.User.Identity?.IsAuthenticated ?? true))
            {
                //bool isExpired = false;
                Claim expiredClaim = authState?.User.FindFirst(ClaimTypes.Expired)!;
                string expiryDateString = expiredClaim?.Value!;
                if (string.IsNullOrEmpty(expiryDateString))
                {
                    _isExpired = true;
                }
                else
                {
                    if (DateTime.TryParseExact(expiryDateString, "yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime expiryDate))
                    {
                        if (expiryDate.ToLocalTime() <= DateTime.Now)
                        {
                            _isExpired = true;
                        }
                    }
                }
                string Url = Navigation?.ToBaseRelativePath(Navigation.Uri) ?? string.Empty;
                if (Session != null)
                {
                    (_isAccess, MenuAccess? ma) = await JsInteropStatic.Access(Session!, Url);
                    MenuAccess? menuAccess = ma ?? new MenuAccess(Session.MENU_ID, false);
                    if (!_isAccess)
                    {
                        if (!string.IsNullOrEmpty(Url) && Url != "/" && Url != "login" && Url != "/login")
                        {
                            if (Url != "access-denied")
                            {
                                _isRedirectAccessDenied = true;
                            }
                                
                        }
                    }
                }
            }
            HeaderData = new Dictionary<string, string>
            {
                { "Authorization", $"Bearer {Session?.Token ?? string.Empty}" },
            };
        }
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            
            // Logic này sẽ chạy khi bạn điều hướng TỚI component này (firstRender = true)
            if (firstRender)
            {
                

                if (authState != null && (authState?.User.Identity?.IsAuthenticated ?? true))
                {
                    if (_isExpired)
                    {
                        Navigation?.NavigateTo("/logout-redirect");
                        return;
                    }
                    if (!_isAccess)
                    {
                        if (_isRedirectAccessDenied)
                        {
                            Navigation?.NavigateTo("/access-denied");
                            return;
                        }
                    }
                }
                else
                {
                    Navigation?.NavigateTo("/", true);
                    return;
                }
                
                GetSystemVars();
                GetDefaultConfig();
                await InitializedAsync();

                //Chờ cả hai Task hoàn thành đồng thời
                await Task.WhenAll(GetGridConfig(), GetSysObjectAsync());

                if (authState != null && (authState.User.Identity?.IsAuthenticated ?? true))
                {
                    string Url = Navigation?.ToBaseRelativePath(Navigation.Uri) ?? string.Empty;
                    if (string.IsNullOrEmpty(Url) || Url == "/" || Url == "login" || Url == "/login")
                    {
                        Navigation?.NavigateTo("/index");
                    }
                    string language = await JS!.InvokeAsync<string>("localStorage.getItem", "lang");
                    if (!string.IsNullOrEmpty(language))
                    {
                        if (Session != null)
                        {
                            Session.lang = language;
                        }
                    }
                    if (tkey != null)
                    {
                        tkey.GetSessionLang();
                        await JS!.InvokeVoidAsync("AppStorage.setSession", new ResponseData() { MENU_ID = Session!.MENU_ID });
                    }
                    /* Gọi hàm action khi khởi tạo layout như vẽ navMenu... */
                    if (ILayout != null)
                    {
                        await ILayout.RequestLayoutAction();
                    }
                    this.SetJSDefault();
                }
                _isReady = true;
                StateHasChanged();

            }
        }

        public void Dispose()
        {
            _actions.Clear();
            JsBridge.UnregisterComponent(this.GetType().Name);
        }

    }
}
