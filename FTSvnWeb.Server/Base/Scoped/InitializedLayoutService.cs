using axRazor.Shared;
using Main.Dtos;
using Main.Extensions;
using Main.Utilities;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using Share.Auth;
using Share.Sys;
using System.Text.Json;
using static System.Collections.Specialized.BitVector32;
using static System.Net.WebRequestMethods;

namespace FTSvnWeb.Server.Base.Scoped
{
    // File: InitializedLayoutService.cs
    public class InitializedLayoutService
    {
        private readonly HttpService _http;
        private readonly IJSRuntime _js;
        public InitializedLayoutService(HttpService http, IJSRuntime JS)
        {
            _http = http;
            _js = JS;
        }
        // Sự kiện để Layout đăng ký lắng nghe
        public event Func<Task>? OnLayoutActionRequested;


        // Phương thức để kích hoạt sự kiện
        public async Task RequestLayoutAction()
        {
            if (OnLayoutActionRequested != null)
            {
                // Kích hoạt tất cả các người đăng ký (là hàm trong MainLayout)
                await OnLayoutActionRequested.Invoke();
            }
        }

        public async Task alert(string msg)
        {
            if (_js is not null)
            {
                 await _js.InvokeVoidAsync("axAlert", msg);
            }
        }

        public async Task<Result?> onSaveGridConfig(DataChanges<Sys_GridModel> dataChanges)
        {
            Result? result = default;
            if (dataChanges != null && dataChanges.data.Count > 0)
            {
                //DataChanges<Sys_GridModel> dataChanges = (await ref_Config.GetUpsertChangesAsync()).ToDataChanges<Sys_GridModel>();
                Dictionary<string, object> keyValues = new Dictionary<string, object>()
                {
                    { "Data", dataChanges },
                    { "localNetWork", "Web" },
                };
                var response = await _http.PostAsJsonAsync("api/Sys_GridInfo_Web/Update", keyValues, true);
                if (response.IsSuccessStatusCode)
                {
                    result = await response.Content.ReadFromJsonAsync<Result>(new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }
                else
                {
                    // 1. Đảm bảo đọc nội dung lỗi từ API
                    var errorContent = await response.Content.ReadAsStringAsync();
                    try
                    {
                        // Giả sử API trả về đối tượng Ex khi có lỗi 4xx/5xx
                        result = System.Text.Json.JsonSerializer.Deserialize<Result>(errorContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    }
                    catch { /* Bỏ qua nếu không giải mã được */ }
                }
            }
            return result;
        }

        public async Task<List<Sys_GridModel>?> onGetGridConfig(string queryData)
        {
            List<Sys_GridModel>? gridColumn = default;
            if (string.IsNullOrWhiteSpace(queryData))
            {
                return gridColumn;
            }
            var response = await _http.GetAsync($@"api/Sys_GridInfo_Web/GetByMenuID{queryData}", true);
            if (response.IsSuccessStatusCode)
            {
                string jsonResponse = await response.Content.ReadAsStringAsync();
                var result = await response.Content.ReadFromJsonAsync<PageView<Sys_GridModel>>(new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (result != null && result.Items != null)
                {
                    gridColumn = result.Items;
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
            return gridColumn;
        }

        public List<SourceColumn> ToGridSource(List<Sys_GridModel> gridColumn, TextKeyService? tkey)
        {
            List<SourceColumn>? GridSource = new();

            foreach (Sys_GridModel row in gridColumn)
            {
                string gridname = row.GRID_NAME?.ToString() ?? string.Empty;
                string field = row.COLUMN_NAME?.ToString() ?? string.Empty;
                bool isprimary = row.IS_PRIMARY_KEY;
                bool isgroup = row.IS_GROUP;
                bool isrequire = row.REQUIRE;
                bool visible = row.VISIBLE;
                int VisibleIndex = row.VISIBLEINDEX;
                bool fixcolumn = row.FIXCOLUMN;
                bool isReadonly = row.IS_READONLY;
                int width = row.WIDTH;
                //string width = !visible ? "0px" : (row["WIDTH"].ToString() + "px");
                string format = row?.FORMAT ?? string.Empty;
                string title = @tkey?[field, row?.TITLE ?? string.Empty] ?? string.Empty;
                string sort = row?.SORT ?? string.Empty;
                string[] aggregates = ((row?.AGGREGATE ?? string.Empty)).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                bool isaggregate = aggregates.Any();
                string datatype = (row?.DATA_TYPE ?? string.Empty).ToLower();
                if (datatype == "guid" || datatype == "string") { }
                else if (datatype == "number") { }
                else if (datatype == "date")
                {
                    format = !string.IsNullOrEmpty(format) ? format : "{0:dd/MM/yyyy}";
                }
                else if (datatype == "boolean") { }

                GridSource.Add(new SourceColumn()
                {
                    GridName = gridname,
                    Field = field,
                    PrimaryKey = isprimary,
                    VisibleIndex = VisibleIndex,
                    Title = title,
                    Width = width,
                    Visible = visible,
                    Locked = fixcolumn,
                    DisplayFormat = format,
                    Min = row?.MIN_L ?? string.Empty,
                    Max = row?.MAX_L ?? string.Empty,
                    Groupable = isgroup,
                    Colspan = -1,
                    Enabled = !isReadonly,
                    Aggregate = aggregates,
                    Sort = sort,
                    Type = AxType.GetAxDataType(datatype)
                });
            }

            return GridSource;
        }
    }
}
