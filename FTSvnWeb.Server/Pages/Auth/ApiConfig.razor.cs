using FTSvnWeb.Server.Base;
using FTSvnWeb.Server.Base.Singleton;
using FTSvnWeb.Server.Base.Utilities;
using Main.Utilities;
using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FTSvnWeb.Server.Pages.Auth
{
    public partial class ApiConfig
    {
        [Inject] protected IConfiguration Configuration { get; set; } = default!;
        [Inject] protected IWebHostEnvironment Env { get; set; } = default!;
        [Inject] protected SystemVarService SysVarService { get; set; } = default!;
        [Inject] protected NavigationManager Navigation { get; set; } = default!;
        private string client { get; set; } = "";
        private string apiUrl { get; set; } = ""; // Biến lưu trữ Link URL mới
        private string secret { get; set; } = "";
        private string error { get; set; } = "";

        private async Task SaveConfigFile()
        {
            FtsvnTenant Tenant = new FtsvnTenant { Api = apiUrl, Client = client, Secret = Functions.Hash265ASCII(secret) };
            bool result = ConfigurationHelper.CreateTenant(Tenant, Env);
            if (result)
            {
                try
                {
                    Configuration["FtsvnTenant:Api"] = Tenant.Api;
                    Configuration["FtsvnTenant:Client"] = Tenant.Client;
                    Configuration["FtsvnTenant:Secret"] = Tenant.Secret;

                    await SysVarService.RefreshSystemVarsAsync();

                    Navigation.NavigateTo("/", forceLoad: false);
                }
                catch(Exception ex) 
                {
                    error = ex.Message;
                    StateHasChanged();
                }
            }
        }
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                if (!string.IsNullOrEmpty(Configuration["FtsvnTenant:Api"]))
                {
                    apiUrl = Configuration["FtsvnTenant:Api"] ?? string.Empty;
                    StateHasChanged();
                }
            }
        }
    }
}
