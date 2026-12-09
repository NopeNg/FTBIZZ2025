using axRazor.Components;
using axRazor.Shared;
using FTSvnWeb.Server.Base;
using FTSvnWeb.Server.Base.Scoped;
using FTSvnWeb.Server.Base.Singleton;
using FTSvnWeb.Server.Extensions;
using FTSvnWeb.Server.Pages.Auth;
using Main.Dtos;
using Main.Extensions;
using Main.Utilities;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using Share.Auth;
using Share.Hrm.Leave;
using Share.JobTran.Dtos;
using Share.Sys;
using Share.Utilities;
using System.Text.Json;
using System.Text.Json.Serialization;
using static axRazor.Shared.AxReflectionHelper;

namespace FTSvnWeb.Server.Shared
{
    public partial class MainLayout : LayoutComponentBase, IDisposable
    {
        //[Inject]
        //private ProtectedLocalStorage? _protectedLocalStorage { get; set; }
        [Inject] protected HttpService Http { get; set; } = default!;
        [Inject] protected IConfiguration Configuration { get; set; } = default!;
        [Inject] protected SessionService Session { get; set; } = default!;
        [Inject] protected IHttpContextAccessor HttpContextAccessor { get; set; } = default!;
        [Inject] protected FTSvnWeb.Server.Base.Singleton.OnlineUsersService OnlineUsers { get; set; } = default!;
        [Inject] protected LanguageService languageService { get; set; } = default!;
        [Inject] protected Microsoft.JSInterop.IJSRuntime IJSRuntime { get; set; } = default!;
        [Inject] protected NavigationManager Navigation { get; set; } = default!;
        [Inject] protected CustomAuthenticationStateProvider AuthProvider { get; set; } = default!;
        [Inject] protected JsInteropBridge JsBridge { get; set; } = default!;
        [Inject] protected InitializedLayoutService ILayout { get; set; } = default!;
        [Inject] protected TextKeyService? tkey { get; set; }
        [Inject] protected ConfigService? Config { get; set; }
        [CascadingParameter] protected Task<AuthenticationState> AuthenticationStateTask { get; set; } = default!;

        [JSInvokable] public async Task OnF9Pressed()
        {
            if (IJSRuntime != null)
            {
                _grids = await IJSRuntime.InvokeAsync<List<GridMetaDto>>("window.AppUI.getAxGridMeta");
            }
            StateHasChanged();
            ref_dialogF9?.Open();
        }
        [JSInvokable] public async Task OnGridFix(object? e)
        {
            string? menuId = string.Empty;
            string? fn = string.Empty;
            string? idField = string.Empty;
            string? fullNameTItem = string.Empty;
            string? gridName = string.Empty;
            if (e is JsonElement json)
            {
                fn = json.GetProperty("fn").GetString();
                _menuid = menuId = json.GetProperty("menuId").GetString();
                _gridName = gridName = json.GetProperty("gridName").GetString();
                _fieldId = idField = json.GetProperty("idField").GetString();
                _fullNameTItem = fullNameTItem = json.GetProperty("fullNameTItem").GetString();
            }
            if (fn == "SyncGridConfig")
            {
                if (ref_dlGridConfig != null)
                {
                    if (ref_Config != null)
                    {
                        AxGridRequest request = new AxGridRequest
                        { 
                            Page = 1, 
                            PageSize = ref_Config.PageSize, 
                            Param = new Dictionary<string, object>()
                            {
                                 { "menuId", menuId ?? (Session?.MENU_ID ?? string.Empty) },
                                 { "gridName", gridName ?? string.Empty },
                                 { "idField", idField ?? string.Empty },
                                 { "fullNameTItem", fullNameTItem ?? string.Empty },

                            }
                        }; 
                        await ref_Config.Read(request);
                    }
                    await ref_dlGridConfig.Open(true);
                } 
            }
            else
            {

            }
        }
        protected string? _menuid = string.Empty;
        protected string? _gridName = string.Empty;
        protected string? _fieldId = string.Empty;
        protected string? _fullNameTItem = string.Empty;
        protected bool _isReady = false;
        protected bool _isInitialized = false;
        private AxWindow? ref_dialogF9;
        private AxWindow? ref_dlGridConfig;
        private AxGrid<Sys_GridModel>? ref_Config;
        private List<GridMetaDto>? _grids;
        private Logout? logoutComponent;
        private DotNetObjectReference<JsInteropBridge>? _jsBridge;
        private DotNetObjectReference<MainLayout>? _jsMain;
        private AuthenticationState? authState;
        private NavMenu? NavMenuComponent;

        protected dynamic model = new AxObservableObject();
        public class AggregateModel
        {
            [JsonPropertyName("ID")] public string ID { get; set; } = string.Empty;
            [JsonPropertyName("NAME")] public string NAME { get; set; } = string.Empty;
        }
        public class SortModel
        {
            [JsonPropertyName("ID")] public string ID { get; set; } = string.Empty;
            [JsonPropertyName("NAME")] public string NAME { get; set; } = string.Empty;
        }
        public class FormatModel
        {
            [JsonPropertyName("ID")] public string ID { get; set; } = string.Empty;
            [JsonPropertyName("NAME")] public string NAME { get; set; } = string.Empty;
        }
        protected List<SourceColumn> GridSource { get; set; } = new List<SourceColumn>()
        {
            new SourceColumn() { GridName = "SYS_GRID_WEB" , Field = "PR_KEY", PrimaryKey = true, VisibleIndex = 0, Title = "Pr Key", Width = 100, Visible = false, Locked = false, DisplayFormat = string.Empty, Groupable = false, Colspan = -1 },
            new SourceColumn() { GridName = "SYS_GRID_WEB" , Field = "STT", PrimaryKey = false, VisibleIndex = 1, Title = "STT", Width = 60, Visible = true, Locked = false, DisplayFormat = string.Empty, Groupable = false, Colspan = -1 },
            new SourceColumn() { GridName = "SYS_GRID_WEB" , Field = "COLUMN_NAME", PrimaryKey = false, VisibleIndex = 2, Title = "Column Name", Width = 180, Visible = true, Locked = false, DisplayFormat = string.Empty, Groupable = false, Colspan = -1 },
            new SourceColumn() { GridName = "SYS_GRID_WEB" , Field = "TITLE", PrimaryKey = false, VisibleIndex = 3, Title = "Title", Width = 180, Visible = true, Locked = false, DisplayFormat = string.Empty, Groupable = false, Colspan = -1 },
            new SourceColumn() { GridName = "SYS_GRID_WEB" , Field = "VISIBLE", PrimaryKey = false, VisibleIndex = 4, Title = "Visible", Width = 70, Visible = true, Locked = false, DisplayFormat = string.Empty, Groupable = false, Colspan = -1, Type = AxDataType.Bool },
            new SourceColumn() { GridName = "SYS_GRID_WEB" , Field = "FIXCOLUMN", PrimaryKey = false, VisibleIndex = 5, Title = "Fix", Width = 70, Visible = true, Locked = false, DisplayFormat = string.Empty, Groupable = false, Colspan = -1, Type = AxDataType.Bool },
            new SourceColumn() { GridName = "SYS_GRID_WEB" , Field = "VISIBLEINDEX", PrimaryKey = false, VisibleIndex = 6, Title = "Index", Width = 80, Visible = true, Locked = false, DisplayFormat = "{0:n0}", Groupable = false, Colspan = -1 },
            new SourceColumn() { GridName = "SYS_GRID_WEB" , Field = "WIDTH", PrimaryKey = false, VisibleIndex = 7, Title = "Width", Width = 120, Visible = true, Locked = false, DisplayFormat = "{0:n0}", Groupable = false, Colspan = -1 },
            new SourceColumn() { GridName = "SYS_GRID_WEB" , Field = "AGGREGATE", PrimaryKey = false, VisibleIndex = 8, Title = "Aggregate", Width = 110, Visible = true, Locked = false, DisplayFormat = string.Empty, Groupable = false, Colspan = -1 },
            new SourceColumn() { GridName = "SYS_GRID_WEB" , Field = "SORT", PrimaryKey = false, VisibleIndex = 9, Title = "Sort", Width = 100, Visible = true, Locked = false, DisplayFormat = string.Empty, Groupable = false, Colspan = -1 },
            new SourceColumn() { GridName = "SYS_GRID_WEB" , Field = "FORMAT", PrimaryKey = false, VisibleIndex = 10, Title = "Format", Width = 120, Visible = true, Locked = false, DisplayFormat = string.Empty, Groupable = false, Colspan = -1 },
            new SourceColumn() { GridName = "SYS_GRID_WEB" , Field = "IS_READONLY", PrimaryKey = false, VisibleIndex = 11, Title = "Readonly", Width = 100, Visible = true, Locked = false, DisplayFormat = string.Empty, Groupable = false, Colspan = -1, Type = AxDataType.Bool },
            new SourceColumn() { GridName = "SYS_GRID_WEB" , Field = "IS_GROUP", PrimaryKey = false, VisibleIndex = 12, Title = "Group", Width = 85, Visible = true, Locked = false, DisplayFormat = string.Empty, Groupable = false, Colspan = -1, Type = AxDataType.Bool },
            new SourceColumn() { GridName = "SYS_GRID_WEB" , Field = "DEFAULT_VALUE", PrimaryKey = false, VisibleIndex = 13, Title = "Default", Width = 100, Visible = true, Locked = false, DisplayFormat = string.Empty, Groupable = false, Colspan = -1 },
            new SourceColumn() { GridName = "SYS_GRID_WEB" , Field = "MIN_L", PrimaryKey = false, VisibleIndex = 14, Title = "Min value", Width = 100, Visible = true, Locked = false, DisplayFormat = string.Empty, Groupable = false, Colspan = -1 },
            new SourceColumn() { GridName = "SYS_GRID_WEB" , Field = "MAX_L", PrimaryKey = false, VisibleIndex = 15, Title = "Max value", Width = 100, Visible = true, Locked = false, DisplayFormat = string.Empty, Groupable = false, Colspan = -1 },

        };
        protected List<GridColumn<Sys_GridModel>>? ManualColumns { get; set; } = new List<GridColumn<Sys_GridModel>>()
        {
            new(){ Field = "TITLE", Width = 180, Visible = true, Locked = false, Groupable = false, Enabled = true,
                Editor = (opts) => {
                    // Gọi hàm helper để viết trực tiếp logic
                    AxTextBoxOption<Sys_GridModel> opt = new(opts) {
                        OnChange = async (val) => {
                            //opts.Row.TITLE = val?.ToString();
                            await Task.CompletedTask;
                        },
                    };
                    return opt.CreateEditor<string>();
                }
            },
            new(){ Field = "VISIBLE", Enabled = true,
                Editor = (opts) => {
                    // Gọi hàm helper để viết trực tiếp logic
                    AxCheckBoxOption<Sys_GridModel> opt = new(opts) {
                        OnChange = async (val) => {
                            await Task.CompletedTask;
                        },
                    };
                    return opt.CreateEditor();
                }
            },
            new(){ Field = "FIXCOLUMN", Enabled = true,
                Editor = (opts) => {
                    // Gọi hàm helper để viết trực tiếp logic
                    AxCheckBoxOption<Sys_GridModel> opt = new(opts) {};
                    return opt.CreateEditor();
                }
            },
            new(){ Field = "VISIBLEINDEX", Enabled = true,
                Editor = (opts) => {
                    AxNumberOption<Sys_GridModel, int> opt = new(opts)
                    {
                        Min = "0",
                        Step = "1",
                        Format = "n0",
                        OnChange = async (args) =>
                        {
                            await Task.CompletedTask;
                        }
                    };
                    return opt.CreateEditor<int>();
                }
            },
            new(){ Field = "WIDTH", Enabled = true,
                Editor = (opts) => {
                    AxNumberOption<Sys_GridModel, int> opt = new(opts)
                    {
                        Min = "0",
                        Step = "1",
                        Format = "n0",
                        OnChange = async (args) =>
                        {
                            await Task.CompletedTask;
                        }
                    };
                    return opt.CreateEditor<int>();
                }
            },
            new(){ Field = "IS_READONLY", Enabled = true,
                Editor = (opts) => {
                    // Gọi hàm helper để viết trực tiếp logic
                    AxCheckBoxOption<Sys_GridModel> opt = new(opts) {};
                    return opt.CreateEditor();
                }
            },
            new(){ Field = "IS_GROUP", Enabled = true,
                Editor = (opts) => {
                    // Gọi hàm helper để viết trực tiếp logic
                    AxCheckBoxOption<Sys_GridModel> opt = new(opts) {};
                    return opt.CreateEditor();
                }
            },
            new(){ Field = "AGGREGATE", Enabled = true,
                Editor = (opts) => {
                    AxDropDownOption<Sys_GridModel,AggregateModel,string> opt = new(opts)
                    {
                        AutoBind = true,
                        FieldValue = "ID",
                        FieldText = "NAME",
                        OptionLabel = new AggregateModel { ID = string.Empty, NAME = "----------" },
                        OnRead = (args) => {
                           List<AggregateModel> data = new()
                            {
                                new AggregateModel { ID = "sum", NAME = "sum" },
                                new AggregateModel { ID = "max", NAME = "max" },
                                new AggregateModel { ID = "min", NAME = "min" },
                                new AggregateModel { ID = "count", NAME = "count" },
                                new AggregateModel { ID = "average", NAME = "average" },
                            };
                            // C# tự hiểu TLookupItem dựa trên Model
                            return Task.FromResult(new AxDropDownResult<AggregateModel> {
                                Data = data,
                                Total = data.Count
                            });
                        },
                    };
                    return opt.CreateEditor<string>();
                }
            },
            new(){ Field = "SORT", Enabled = true,
                Editor = (opts) => {
                    AxDropDownOption<Sys_GridModel,SortModel,string> opt = new(opts)
                    {
                        AutoBind = true,
                        FieldValue = "ID",
                        FieldText = "NAME",
                        OptionLabel = new SortModel { ID = string.Empty, NAME = "----------" },
                        OnRead = (args) => {
                           List<SortModel> data = new()
                            {
                                new SortModel { ID = "asc", NAME = "asc" },
                                new SortModel { ID = "desc", NAME = "desc" },
                            };
                            // C# tự hiểu TLookupItem dựa trên Model
                            return Task.FromResult(new AxDropDownResult<SortModel> {
                                Data = data,
                                Total = data.Count
                            });
                        },
                        OnChange = async (args) => 
                        {
                            await Task.CompletedTask;
                        }
                    };
                    return opt.CreateEditor<string>();
                }
            },
            new(){ Field = "FORMAT", Enabled = true,
                Editor = (opts) => {
                    AxDropDownOption<Sys_GridModel,FormatModel,string> opt = new(opts)
                    {
                        AutoBind = true,
                        FieldValue = "ID",
                        FieldText = "NAME",
                        OptionLabel = new FormatModel { ID = string.Empty, NAME = "----------" },
                        OnRead = (args) => {
                            List<FormatModel> data = new();
                            if(opts.Row.DATA_TYPE == "date")
                            {
                                data = new()
                                {
                                    new() { ID = "{0:HH:mm}", NAME = "{0:HH:mm}" },
                                    new() { ID = "{0:HH:mm:ss}", NAME = "{0:HH:mm:ss}" },
                                    new() { ID = "{0:dd/MM/yyyy}", NAME = "{0:dd/MM/yyyy}" },
                                    new() { ID = "{0:dd/MM/yyyy HH:mm}", NAME = "{0:dd/MM/yyyy HH:mm}" },
                                    new() { ID = "{0:dd/MM/yyyy HH:mm:ss}", NAME = "{0:dd/MM/yyyy HH:mm:ss}" },
                                    new() { ID = "{0:MM/dd/yyyy HH:mm}", NAME = "{0:MM/dd/yyyy HH:mm}" },
                                    new() { ID = "{0:MM/dd/yyyy HH:mm:ss}", NAME = "{0:MM/dd/yyyy HH:mm:ss}" },
                                };
                            }
                            else if(opts.Row.DATA_TYPE == "number")
                            {
                                data = new()
                                {
                                    new() { ID = "{0:n}", NAME = "{0:n}" },
                                    new() { ID = "{0:n0}", NAME = "{0:n0}" },
                                    new() { ID = "{0:n1}", NAME = "{0:n1}" },
                                    new() { ID = "{0:c}", NAME = "{0:c0}" },
                                    new() { ID = "{0:c1}", NAME = "{0:p}" },
                                    new() { ID = "{0:p0}", NAME = "{0:p1}" },
                                    new() { ID = "{0:#,#.######}", NAME = "{0:#,#.######}" },
                                };
                            }
                           
                            // C# tự hiểu TLookupItem dựa trên Model
                            return Task.FromResult(new AxDropDownResult<FormatModel> {
                                Data = data,
                                Total = data.Count
                            });
                        },
                        OnChange = async (args) =>
                        {
                            await Task.CompletedTask;
                        }
                    };
                    return opt.CreateEditor<string>();
                }
            },
            new(){ Field = "DEFAULT_VALUE", Enabled = true,
                Editor = (opts) => {
                    // Gọi hàm helper để viết trực tiếp logic
                    AxTextBoxOption<Sys_GridModel> opt = new(opts) {
                        OnChange = async (val) => { await Task.CompletedTask; },
                    };
                    return opt.CreateEditor<string>();
                }
            },
            //new(){ Field = "DEFAULT_VALUE", Enabled = true,
            //    Editor = (opts) => {
            //        // Gọi hàm helper để viết trực tiếp logic
            //        AxMultiSelectOption<Sys_GridModel, AggregateModel ,string> opt = new(opts) {
            //            AutoBind = true,
            //            FieldValue = "ID",
            //            FieldText = "NAME",
            //            OnRead = (args) => {
            //               List<AggregateModel> data = new()
            //                {
            //                    new AggregateModel { ID = "sum", NAME = "sum" },
            //                    new AggregateModel { ID = "max", NAME = "max" },
            //                    new AggregateModel { ID = "min", NAME = "min" },
            //                    new AggregateModel { ID = "count", NAME = "count" },
            //                    new AggregateModel { ID = "average", NAME = "average" },
            //                };
            //                // C# tự hiểu TLookupItem dựa trên Model
            //                return Task.FromResult(new AxMultiSelectResult<AggregateModel> {
            //                    Data = data,
            //                    Total = data.Count
            //                });
            //            },
            //            OnChange = async (val) => { 
            //                await Task.CompletedTask; 
            //            },
            //        };
            //        return opt.CreateEditor<string>();
            //    }
            //},
            new(){ Field = "MIN_L", Enabled = true,
                Editor = (opts) => {
                    // Gọi hàm helper để viết trực tiếp logic
                    AxTextBoxOption<Sys_GridModel> opt = new(opts) {
                        OnChange = async (val) => { await Task.CompletedTask; },
                    };
                    return opt.CreateEditor<string>();
                }
            },
            new(){ Field = "MAX_L", Enabled = true,
                Editor = (opts) => {
                    // Gọi hàm helper để viết trực tiếp logic
                    AxTextBoxOption<Sys_GridModel> opt = new(opts) {
                        OnChange = async (val) => { await Task.CompletedTask; },
                    };
                    return opt.CreateEditor<string>();
                }
            },
        };
        protected RowContext<Sys_GridModel>? RowGrid;
        public Sys_GridModel? row;
        private async Task<AxGridRequest<Sys_GridModel>> LoadConfig(AxGridRequest request)
        {
            if(Config == null)
            {
                throw new Exception("MSG_CONFIG_IS_NULL");
            }
            List<Sys_GridModel> gridColumn = new();
            MetadataModel metadata = default!;
            int Page = request.Page;
            int PageSize = request.PageSize;
            string menuId = request?.Param?.GetValue<string>("menuId") ?? _menuid ?? string.Empty;
            string gridName = request?.Param?.GetValue<string>("gridName") ?? _gridName ?? string.Empty;
            string idField = request?.Param?.GetValue<string>("idField") ?? string.Empty;
            string fullNameTItem = request?.Param?.GetValue<string>("fullNameTItem") ?? string.Empty;
            bool isSync = request?.Param?.GetValue<bool>("isSync") ?? false;
            if (!string.IsNullOrWhiteSpace(fullNameTItem))
            {
                string rootNamespace = fullNameTItem.Split('.')[0];
                Type? myType = Type.GetType(fullNameTItem + "," + rootNamespace);
                if (myType != null)
                {
                    AxModelMetadata axMetaData = AxReflectionHelper.GetModelMetadata(myType);
                    metadata = axMetaData.ToMetadataModel<LeaveAboutModel>();
                }
            }
            

            if (!string.IsNullOrWhiteSpace(menuId) && 
                !string.IsNullOrWhiteSpace(gridName) && 
                !string.IsNullOrWhiteSpace(idField) && 
                (metadata != null && metadata.Properties.Count > 0))
            {
                Dictionary<string, object> keyValues = new Dictionary<string, object>()
                {
                    { "menuId", menuId },
                    { "gridName", gridName },
                    { "idField", idField },
                    { "metaData", metadata },
                    { "isSync", isSync }
                };
                var response = await Http.PostAsJsonAsync("api/Sys_GridInfo_Web/SyncGrid", keyValues, true);
                if (response.IsSuccessStatusCode)
                {
                    string jsonResponse = await response.Content.ReadAsStringAsync();
                    var result = await response.Content.ReadFromJsonAsync<PageView<Sys_GridModel>>(new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (result != null && result.Items != null)
                    {
                        gridColumn = result.Items;
                        if (!Config.SysGrid.ContainsKey(menuId))
                        {
                            isSync = true;
                        }
                        else
                        {
                            if(Config.SysGrid[menuId].Where(x => string.Equals(x.GRID_NAME, gridName, StringComparison.OrdinalIgnoreCase)).Count() == 0)
                            {
                                isSync = true;
                            }
                        }

                        if (isSync)
                        {
                            if (gridColumn is not null && gridColumn.Count > 0)
                            {
                                if (Config != null)
                                {
                                    Config.SysGrid[menuId] = gridColumn.ToList();
                                }
                            }
                        }
                        
                    }
                }
                else
                {
                    string errorContent = await response.Content.ReadAsStringAsync();
                    Result rs = System.Text.Json.JsonSerializer.Deserialize<Result>(errorContent, new JsonSerializerOptions
                    {
                        // Bật chính sách đặt tên camelCase để khớp với JSON
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                    })!;
                    throw new Exception($"{response.StatusCode}:{rs.Msg}");
                }
            }

            if(string.IsNullOrWhiteSpace(menuId) || string.IsNullOrWhiteSpace(gridName))
            {
                return await Task.FromResult(new AxGridRequest<Sys_GridModel>
                {
                    Data = new List<Sys_GridModel>(),
                    TotalCount = 0
                });
            }
            if (Config != null && Config.SysGrid.ContainsKey(menuId) && Config.SysGrid[menuId].Count > 0)
            {
                gridColumn = Config.SysGrid[menuId].ToList();
                gridColumn = gridColumn.Where(x => x.GRID_NAME == gridName).ToList();
            }
            return await Task.FromResult(new AxGridRequest<Sys_GridModel>
            {
                Data = gridColumn!.Skip((Page - 1) * PageSize).Take(PageSize).ToList(),
                TotalCount = gridColumn!.Count
            });
        }
        public async Task onSaveConfig(MouseEventArgs e)
        {
            if (ILayout == null)
                return;
            if (ref_Config == null) {
                await ILayout.alert("MSG_GRIDINFO_CONFIG_INVALID");
                return;
            }
            string menuId = Session?.MENU_ID ?? string.Empty;
            if (string.IsNullOrEmpty(menuId))
            {
                await ILayout.alert("MSG_SESSION_MENU_ID_INVALID");
                return;
            }

            Result? response = default;
            DataChanges<Sys_GridModel> dataChanges = (await ref_Config.GetUpsertChangesAsync()).ToDataChanges<Sys_GridModel>();

            response = await ILayout.onSaveGridConfig(dataChanges);
            if (response == null)
                return;
            if(response.Id != 0) {
                await ILayout.alert(response.Msg);
                return;
            }
            

            string querydata = new Dictionary<string, object>() {
                { "id", menuId },
                { "gridlist", string.Empty }
            }.ToQueryString();

            List<Sys_GridModel>? gridColumn = await ILayout.onGetGridConfig(querydata);
            if (gridColumn is not null && gridColumn.Count > 0)
            {
                if (Config != null)
                {
                    Config.SysGrid[menuId] = gridColumn.ToList();

                    await ILayout.alert(response.Msg);
                    Navigation.Refresh();
                }
            }
            
        }
        public async Task onSyncConfig(MouseEventArgs e)
        {
            if (ILayout == null)
                return;
            if (ref_Config == null)
            {
                await ILayout.alert("MSG_GRIDINFO_CONFIG_INVALID");
                return;
            }
            string menuId = _menuid ?? Session?.MENU_ID ?? string.Empty;
            string gridName = _gridName ?? string.Empty;
            string idField = _fieldId ?? string.Empty;
            string fullNameTItem = _fullNameTItem ?? string.Empty;
            if (string.IsNullOrEmpty(menuId))
            {
                await ILayout.alert("MSG_MENU_ID_INVALID");
                return;
            }
            if (string.IsNullOrEmpty(gridName))
            {
                await ILayout.alert("MSG_GRID_NAME_INVALID");
                return;
            }
            if (string.IsNullOrEmpty(idField))
            {
                await ILayout.alert("MSG_ID_FIELD_INVALID");
                return;
            }
            if (string.IsNullOrEmpty(fullNameTItem))
            {
                await ILayout.alert("MSG_CLASS_NAME_ITIEM_INVALID");
                return;
            }

            if (!string.IsNullOrWhiteSpace(menuId) &&
                !string.IsNullOrWhiteSpace(gridName) &&
                !string.IsNullOrWhiteSpace(idField) &&
                !string.IsNullOrWhiteSpace(fullNameTItem))
            {
                AxGridRequest request = new AxGridRequest
                {
                    Page = 1,
                    PageSize = ref_Config.PageSize,
                    Param = new Dictionary<string, object>()
                    {
                        { "menuId", menuId },
                        { "gridName", gridName },
                        { "idField", idField },
                        { "fullNameTItem", fullNameTItem ?? string.Empty },
                        { "isSync", true },
                    }
                };
                await ref_Config.Read(request);
            }
        }

        //private async Task OnGrid_AddRow(Sys_GridModel item)
        //{
        //    //row = item;
        //    //row.EMPLOYEE_ID = Session?.EMPLOYEE_ID;
        //    //row.EMPLOYEE_NAME = Session?.EMPLOYEE_NAME;
        //    //row.JOB_TRAN_STATUS_ID = "CHECK";
        //    try
        //    {
        //        Dictionary<string, object> keyValues = new Dictionary<string, object>()
        //        {
        //            { "IsManage", false },
        //            { "isAddNewTran", true },
        //            { "employee_id", Session?.EMPLOYEE_ID ?? string.Empty },
        //            { "employee_name", Session?.EMPLOYEE_NAME ?? string.Empty },
        //            { "employee_id_reg", Session?.EMPLOYEE_ID ?? string.Empty },
        //            { "pr_org_id", Session?.PR_ORGANIZATION_ID ?? string.Empty },
        //            { "pr_org_name", Session?.PR_ORGANIZATION_NAME ?? string.Empty },
        //            { "pos_id", Session?.POSITION_ID ?? string.Empty },
        //            { "pos_name", Session?.POSITION_NAME ?? string.Empty },
        //        };
        //        var response = await Http.PostAsJsonAsync("api/Hr_Leave/NewRows", keyValues, true);
        //        if (response.IsSuccessStatusCode)
        //        {
        //            var result = await response.Content.ReadFromJsonAsync<List<Sys_GridModel>>(new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        //            if (result != null)
        //            {
        //                Sys_GridModel rs = result[0];
        //                rs.Adapt(item);
        //            }
        //        }
        //        else
        //        {
        //            // 💡 1. Đảm bảo đọc nội dung lỗi từ API
        //            var errorContent = await response.Content.ReadAsStringAsync();

        //            // 💡 2. Cố gắng giải mã thành đối tượng lỗi tùy chỉnh (ví dụ: Ex)
        //            Result? apiError = null;
        //            try
        //            {
        //                // Giả sử API trả về đối tượng Ex khi có lỗi 4xx/5xx
        //                apiError = System.Text.Json.JsonSerializer.Deserialize<Result>(errorContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        //            }
        //            catch { /* Bỏ qua nếu không giải mã được */ }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        // Hiển thị thông báo lỗi lên UI cho người dùng thay vì để nó nổ Unhandled Exception
        //        Console.WriteLine($"Lỗi kết nối rồi đại ca ơi: {ex.Message}");
        //        // Có thể dùng một cái Dialog Service để báo lỗi ở đây
        //    }

        //}
        //private async Task OnGrid_EditRow(Sys_GridModel item)
        //{
        //    await Task.CompletedTask;
        //    //row = item;
        //    //if (ref_JTStatusID != null)
        //    //{
        //    //    await ref_JTStatusID.LoadInitData();
        //    //}
        //    //if (ref_LEAVE_REASON_ID != null)
        //    //{
        //    //    await ref_LEAVE_REASON_ID.LoadInitData();
        //    //}
        //    //if (ref_NEXT_EMPLOYEE_ID != null)
        //    //{
        //    //    await ref_NEXT_EMPLOYEE_ID.RefreshData();
        //    //}
        //    //if (ref_Lot1 != null)
        //    //{
        //    //    await ref_Lot1.LoadInitData();
        //    //}
        //    //if (ref_Lot2 != null)
        //    //{
        //    //    await ref_Lot2.LoadInitData();
        //    //}
        //    //if (ref_EXCLUDE_WORKDAY_ID != null)
        //    //{
        //    //    await ref_EXCLUDE_WORKDAY_ID.LoadInitData();
        //    //}

        //    //StateHasChanged();
        //}

        protected async Task InitializedAsync()
        {
            await Task.CompletedTask;
        }
        private async Task Logout()
        {
            if (logoutComponent != null)
            {
                await logoutComponent.HandleLogout();
            }
        }
        private void HandleLogoutCallback()
        {
            // Logic bổ sung nếu cần sau khi đăng xuất (ví dụ: reload trang)
            StateHasChanged();
        }
        private async Task HandleLanguageChange(string lang)
        {
            await IJSRuntime.InvokeVoidAsync("AppStorage.setLocal", new { lang = lang });
            Navigation.NavigateTo(Navigation.Uri, forceLoad: true);
        }
        // Hàm sẽ được gọi khi sự kiện xảy ra
        private async Task ExecuteMainLayoutFunction()
        {
            // 3. Gọi phương thức công khai trên NavMenuComponent. Vẽ lại menu
            if (NavMenuComponent != null)
            {
                if (!NavMenuComponent.isReady)
                {
                    await NavMenuComponent.InitNavMenu();
                }
            }
            // if (authState != null)
            // {
            //     if (authState.User.Identity?.IsAuthenticated ?? true)
            //     {
            //         await IJSRuntime.InvokeVoidAsync("AppUI.setClass", "#body", "app sidebar-mini");
            //     }
            //     else
            //     {
            //         await IJSRuntime.InvokeVoidAsync("AppUI.setClass", "#body", "p-0 m-0 portal");
            //     }
            // }
            // Cập nhật giao diện của MainLayout
            await InvokeAsync(StateHasChanged);
        }

        protected override void OnInitialized()
        {
            base.OnInitialized();
            // 1. Đăng ký hàm xử lý vào sự kiện
            ILayout.OnLayoutActionRequested += ExecuteMainLayoutFunction;
        }
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            // Logic này sẽ chạy khi bạn điều hướng TỚI component này (firstRender = true)
            if (firstRender)
            {
                // if (authState?.User.Identity?.IsAuthenticated ?? true)
                // {
                //     string Url = Navigation.ToBaseRelativePath(Navigation.Uri);
                //     if (string.IsNullOrEmpty(Url) || Url == "/" || Url == "login" || Url == "/login")
                //     {
                //         Navigation.NavigateTo("/index");
                //     }
                //     string language = await IJSRuntime.InvokeAsync<string>("localStorage.getItem", "lang");
                //     if (!string.IsNullOrEmpty(language))
                //     {
                //         Session.lang = language;
                //     }
                //     if (tkey != null)
                //     {
                //         tkey.GetSessionLang();
                //         await IJSRuntime.InvokeVoidAsync("AppStorage.setSession", new ResponseData() { MENU_ID = Session.MENU_ID });
                //     }
                //     // 3. Gọi phương thức công khai trên NavMenuComponent
                //     if (NavMenuComponent != null)
                //     {
                //         await NavMenuComponent.InitNavMenu();
                //     }
                // }
                await InitializedAsync();
                _isReady = true; // Chỉ render nếu đã đăng nhập
                                 // Tạo tham chiếu đối tượng
                _jsBridge = DotNetObjectReference.Create(JsBridge);
                _jsMain = DotNetObjectReference.Create(this);
                // Truyền tham chiếu sang JavaScript
                await IJSRuntime.InvokeVoidAsync("setDotNetBridge",
                new
                {
                    JsBridge = _jsBridge,
                    JsMain = _jsMain
                });
                await IJSRuntime.InvokeVoidAsync("eval", "window.isReady = true;");
                if (AuthenticationStateTask != null)
                {
                    authState = await AuthenticationStateTask;
                }
                if (authState != null)
                {
                    if (authState.User.Identity?.IsAuthenticated ?? true)
                    {
                        await IJSRuntime.InvokeVoidAsync("AppUI.setClass", "#body", "app sidebar-mini");
                    }
                    else
                    {
                        await IJSRuntime.InvokeVoidAsync("AppUI.setClass", "#body", "p-0 m-0 portal");
                    }
                }
                //StateHasChanged();
            }
        }


        public void Dispose()
        {
            _jsBridge?.Dispose();
            _jsMain?.Dispose();
            ILayout.OnLayoutActionRequested -= ExecuteMainLayoutFunction;
        }
    }
}
