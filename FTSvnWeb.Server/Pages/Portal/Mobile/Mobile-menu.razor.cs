using axRazor.Components;
using axRazor.Shared;
using FTSvnWeb.Server.Base;
using Main.Dtos;
using Main.Extensions;
using Mapster;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Share.Mobile;
using Share.Sys;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FTSvnWeb.Server.Pages.Portal.Mobile
{
    public partial class Mobile_menu : ObjectBaseComponent
    {
        #region Row binding
        private RowContext<MobileMenuModel>? RowMenu;
        public MobileMenuModel row
        {
            get
            {
                if (RowMenu == null || !ReferenceEquals(RowMenu, model.row))
                    RowMenu = model.row as RowContext<MobileMenuModel>;
                return RowMenu?.Data ?? new MobileMenuModel();
            }
            set
            {
                if (RowMenu == null || !ReferenceEquals(RowMenu, model.row))
                    RowMenu = model.row as RowContext<MobileMenuModel> ?? new RowContext<MobileMenuModel>();
                if (RowMenu != null)
                {
                    RowMenu.SetData(value!, _hasChanged);
                    model.row = RowMenu;
                }
            }
        }

        public AxDynamicState rowState => (AxDynamicState)((RowContext<MobileMenuModel>)model.row).State;
        private AxGrid<MobileMenuModel>? ref_grid;
        #endregion
        protected override string GridConfigToQuery(string menu) => new Dictionary<string, object>() {
            { "id", menu },
            { "gridlist", "MOBILE_MENU,SEC_PERMISSION_NEW" }
        }.ToQueryString();

        #region Khởi tạo
        protected override SysObject CreateSysObject()
        {
            // Không có SysObject cho màn này — trả về rỗng
            return new SysObject(
                endpoint: string.Empty,
                args: new object { },
                data: string.Empty
            );
        }

        protected override async Task InitializedAsync()
        {
            if (_ctx == null)
            {
                if (model == null) return;

                model.row = new RowContext<MobileMenuModel>();

                _ctx = new EditContext(model).InitializeAutoNotify((object)model);
            }
            await Task.CompletedTask;
        }
        #endregion

        #region Load dữ liệu Grid
        private async Task<AxGridRequest<MobileMenuModel>> LoadMobileMenu(AxGridRequest request)
        {
            int skip = (request.Page - 1) * request.PageSize;
            int take = request.PageSize;

            var queryData = new Dictionary<string, object>()
            {
                { "Skip", skip },
                { "Take", take },
            };

            var response = await Http.PostAsJsonAsync("api/MobileMenu/GetAll", request, true);
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<PageView<MobileMenuModel>>(
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (result != null && result.Items != null)
                {
                    return new AxGridRequest<MobileMenuModel>
                    {
                        Data = result.Items,
                        TotalCount = result.Total
                    };
                }
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                await Alert(errorContent);
            }

            return new AxGridRequest<MobileMenuModel>
            {
                Data = new List<MobileMenuModel>(),
                TotalCount = 0
            };
        }
        #endregion

        #region Thêm / Sửa dòng
        private async Task OnGrid_AddRow(MobileMenuModel item)
        {
            try
            {
                var queryData = new Dictionary<string, object>();
                var response = await Http.PostAsJsonAsync("api/MobileMenu/NewRows", queryData, true);
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<List<MobileMenuModel>>(
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (result != null && result.Count > 0)
                    {
                        var newRow = result[0];
                        newRow.PROJECT_ID = "FTSVN";
                        newRow.MODULE_ID = "HRM";
                        newRow.MENU_TYPE = "module";
                        row = newRow;
                        result[0].Adapt(item);
                    }
                }
                else
                {
                    var err = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"[MobileMenu] AddRow error: {err}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[MobileMenu] AddRow exception: {ex.Message}");
            }
        }

        private async Task OnGrid_EditRow(MobileMenuModel item)
        {
            row = item;
            await Task.CompletedTask;
        }
        private async Task OnGrid_DeleteRow(object[] id)
        {
            await this.OnDelete<MobileMenuModel>(new MouseEventArgs(), ref_grid);
            await ref_grid!.Read();
        }
        #endregion

        #region Mã nhóm: GROUP_ID 
        private AxDropDownList<string, MobileMenuGroupModel>? ref_GROUP_ID;
        private async Task<AxDropDownResult<MobileMenuGroupModel>> OnReadGroup(AxDropDownReadEventArgs args)
        {
            // 1. Tính toán Skip và Take dựa trên trang hiện tại
            int skip = (args.Page - 1) * args.PageSize;
            int take = args.PageSize;

            // 2. Tạo Dictionary chứa tham số gửi lên API
            // Bổ sung thêm "Filter" để Server lọc theo tên trạng thái
            var queryData = new Dictionary<string, object>()
            {
                { "Value", args?.Value ?? string.Empty },
                { "Filter", args?.Filter ?? string.Empty },
                { "Skip", skip },
                { "Take", take },
                { "IsWeb", true }
            };

            // 3. Gọi API (Sử dụng DictionaryToQueryString giống hàm Grid của bạn)
            var response = await Http.GetAsync("api/MobileMenuGroup/Getlist" + queryData.ToQueryString(), true);
            if (response.IsSuccessStatusCode)
            {
                // 4. Đọc dữ liệu từ kết quả trả về (Dùng PageView như Grid)
                var result = await response.Content.ReadFromJsonAsync<PageView<MobileMenuGroupModel>>(
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (result != null && result.Items != null)
                {
                    return new AxDropDownResult<MobileMenuGroupModel>
                    {
                        Data = result.Items,
                        SelectedItems = result.SelectedItems ?? new(),
                        Total = result.Total // Tổng số dòng trên Server để tính toán Infinite Scroll
                    };
                }
            }
            else
            {
                // Xử lý lỗi API nếu cần (Log hoặc thông báo)
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"API Error: {errorContent}");
            }

            // Trả về danh sách rỗng nếu có lỗi hoặc không có dữ liệu
            return new AxDropDownResult<MobileMenuGroupModel>
            {
                Data = new List<MobileMenuGroupModel>(),
                Total = 0
            };
        }
        #endregion

        #region Cột hiện Menu: ACTIVE
        private async Task OnActiveChanged(AxCheckBoxChangedEventArgs e)
        {
            if (row != null)
            {
                //await OnActiveChanged();
            }
        }
        #endregion

        #region Dự án PROJECT_ID
        public record Project
        {
            [JsonPropertyName("PROJECT_ID")]
            public string? PROJECT_ID { get; set; }
            [JsonPropertyName("PROJECT_NAME")]
            public string? PROJECT_NAME { get; set; }
        }

        private static readonly List<Project> _projectList = new()
        {
            new Project { PROJECT_ID = "FTSVN", PROJECT_NAME = "FTSVN" },
            new Project { PROJECT_ID = "FTSCOM", PROJECT_NAME = "FTSCOM" },
        };

        private AxDropDownList<string, Project>? ref_PROJECT_ID;
        private Task<AxDropDownResult<Project>> OnReadProject(AxDropDownReadEventArgs args)
        {
            return Task.FromResult(new AxDropDownResult<Project>
            {
                Data = _projectList,
                Total = _projectList.Count
            });
        }
        #endregion

        #region Phân hệ MODULE_ID
        public record Module
        {
            [JsonPropertyName("MODULE_ID")]
            public string? MODULE_ID { get; set; }
            [JsonPropertyName("MODULE_NAME")]
            public string? MODULE_NAME { get; set; }
        }

        private static readonly List<Module> _moduleList = new()
        {
            new Module { MODULE_ID = "HRM", MODULE_NAME = "HRM" },
            new Module { MODULE_ID = "ASSET", MODULE_NAME = "ASSET" },
        };

        private AxDropDownList<string, Module>? ref_MODULE_ID;
        private Task<AxDropDownResult<Module>> OnReadModule(AxDropDownReadEventArgs args)
        {
            return Task.FromResult(new AxDropDownResult<Module>
            {
                Data = _moduleList,
                Total = _moduleList.Count
            });
        }
        #endregion

        #region Loại menu MENU_TYPE
        public record MenuType
        {
            [JsonPropertyName("TYPE_ID")]
            public string? TYPE_ID { get; set; }
            [JsonPropertyName("TYPE_NAME")]
            public string? TYPE_NAME { get; set; }
        }

        private static readonly List<MenuType> _menuTypeList = new()
        {
            new MenuType { TYPE_ID = "module", TYPE_NAME = "module" },
            new MenuType { TYPE_ID = "sub", TYPE_NAME = "sub" },
        };

        private AxDropDownList<string, MenuType>? ref_MENU_TYPE;
        private Task<AxDropDownResult<MenuType>> OnReadMenuType(AxDropDownReadEventArgs args)
        {
            return Task.FromResult(new AxDropDownResult<MenuType>
            {
                Data = _menuTypeList,
                Total = _menuTypeList.Count
            });
        }
        #endregion

        #region Phân quyền
        private string _selectedMenuId = string.Empty;
        private AxWindow? ref_permissionWindow;
        private AxGrid<Sec_Permission_NewModel>? ref_grid_permission;

        private async Task OnOpenPermission()
        {
            if (row == null || string.IsNullOrEmpty(row.MENU_ID))
            {
                await Alert("Vui lòng chọn 1 menu.");
                return;
            }

            _selectedMenuId = row.MENU_ID;

            if (ref_permissionWindow != null)
                await ref_permissionWindow.Open(true);
        }

        private async Task<AxGridRequest<Sec_Permission_NewModel>> LoadPermission(AxGridRequest request)
        {
            int skip = (request.Page - 1) * request.PageSize;
            int take = request.PageSize;

            var queryData = new Dictionary<string, object>()
            {
                { "idlist", _selectedMenuId },
                { "Skip", skip },
                { "Take", take },
            };

            var response = await Http.GetAsync("api/Sec_Permission_New/GetAll" + queryData.ToQueryString(), true);
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<PageView<Sec_Permission_NewModel>>(
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (result != null && result.Items != null)
                {
                    return new AxGridRequest<Sec_Permission_NewModel>
                    {
                        Data = result.Items,
                        TotalCount = result.Total
                    };
                }
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"[Permission] LoadData error: {errorContent}");
            }

            return new AxGridRequest<Sec_Permission_NewModel>
            {
                Data = new List<Sec_Permission_NewModel>(),
                TotalCount = 0
            };
        }
        #endregion
    }
}
