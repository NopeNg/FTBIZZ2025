using FTSvnWeb.Server.Base;
using FTSvnWeb.Server.Base.Hubs;
using FTSvnWeb.Server.Base.Scoped;
using FTSvnWeb.Server.Base.Singleton;
using FTSvnWeb.Server.Base.Utilities;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Identity.Web;
using Microsoft.Identity.Web.UI;
using Radzen;
using System.Security.Claims;
//using Syncfusion.Blazor;


var builder = WebApplication.CreateBuilder(args);


// Add services to the container.

// Cấu hình SignalR
//builder.Services.AddSignalR(options =>
//{
//    options.KeepAliveInterval = TimeSpan.FromSeconds(15);
//    options.ClientTimeoutInterval = TimeSpan.FromSeconds(60);
//});
builder.Services.AddSignalR().AddJsonProtocol(options =>
{
    options.PayloadSerializerOptions.PropertyNamingPolicy = null; // Giữ nguyên tên thuộc tính
});
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor().AddHubOptions(options =>
{
    options.MaximumReceiveMessageSize = 500 * 1024; // 500 KB
});
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
bool is_MS = builder.Configuration.GetValue<bool>("AppSettings:IS_MS_MAIL", false);
if (is_MS)
{
    // Thêm xác thực Azure AD
    builder.Services.AddAuthentication(OpenIdConnectDefaults.AuthenticationScheme)
        .AddMicrosoftIdentityWebApp(options =>
        {
            options.ClientId = builder.Configuration["AppSettings:MS_AZURE_AD_CLIENT_ID"];
            options.TenantId = builder.Configuration["AppSettings:MS_AZURE_AD_TENANT_ID"];
            options.Instance = builder.Configuration.GetValue<string>("AppSettings:MS_AZURE_AUTHORITY", "https://login.microsoftonline.com/");
            options.CallbackPath = builder.Configuration["AppSettings:MS_AZURE_REDIRECT"];
            options.SignedOutCallbackPath = builder.Configuration["AppSettings:MS_AZURE_REDIRECT_LOGOUT"];
            options.Scope.Add("openid"); // Thêm scope cần thiết
            options.Scope.Add("profile");
            options.ResponseType = "code id_token";
            // Xử lý lỗi xác thực
            options.ErrorPath = "/?errormessage={0}";
        });
    // Thêm controller để hỗ trợ UI đăng nhập
    builder.Services.AddControllersWithViews().AddMicrosoftIdentityUI();
}
builder.Services.AddHttpContextAccessor();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.Name = "FtsvnSession";
});

ConfigurationHelper.RunConfiguration(builder);

#region Dich vụ caching trong bộ nhớ: Singleton
builder.Services.AddSingleton<SystemVarService>();
builder.Services.AddSingleton<LanguageService>();
builder.Services.AddSingleton<IServerManager, ServerManager>();
builder.Services.AddSingleton<OnlineUsersService>();
builder.Services.AddSingleton<ConfigService>();
builder.Services.AddSingleton<JsInteropStatic>();
//builder.Services.AddSingleton<PersistentComponentState>();
#endregion

#region Dich vụ caching trong bộ nhớ: Scoped
builder.Services.AddScoped<SessionService>();
builder.Services.AddScoped<JsInteropBridge>();
// Đăng ký CustomAuthenticationStateProvider trong DI (dependency injection)
builder.Services.AddScoped<CustomAuthenticationStateProvider>();
// Đăng ký CustomAuthenticationStateProvider làm dịch vụ xác thực quản lý và thay thế AuthenticationStateProvider (implementation interface)
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthenticationStateProvider>();
builder.Services.AddScoped<TextKeyService>();
//builder.Services.AddScoped<IApiBaseService, ApiBaseService>();
builder.Services.AddScoped<InitializedLayoutService>();
#endregion 


// Thêm dịch vụ ủy quyền và trạng thái xác thực
builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddHttpClient<HttpService>();
builder.Services.AddHostedService(provider => provider.GetRequiredService<SystemVarService>());
/* Cài đặt Radzen.Blazor */
builder.Services.AddRadzenComponents();

var app = builder.Build();
JsInteropStatic.Initialize(app.Services);

// Thêm Content Security Policy (CSP)
//app.Use(async (context, next) =>
//{
//    context.Response.Headers.Append("Content-Security-Policy", "default-src 'self'; script-src 'self'; object-src 'none';");
//    await next();
//});

app.UseSession();
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapBlazorHub();
app.MapHub<FtsvnHub>("/ftsvnhub");
app.MapFallbackToPage("/_Host");

// Tạo một API endpoint để đặt cookie
app.MapGet("/login-success-redirect", (HttpContext context) =>
{
    // Lấy mã thông báo một lần từ URL
    var oneTimeToken = context.Request.Query["ott"].ToString();

    if (!string.IsNullOrEmpty(oneTimeToken))
    {
        string? sessionId = TempTokenService.GetSessionId(oneTimeToken);
        // 💡 Lấy sessionId từ cache bằng mã thông báo
        if (!string.IsNullOrEmpty(sessionId))
        {
            // Đặt cookie an toàn
            context.Response.Cookies.Append("sessionId", sessionId, new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddMinutes(60),
                HttpOnly = true,
                SameSite = SameSiteMode.Strict,
                Secure = true // Bắt buộc phải là false khi dùng HTTP
            });
            // Chuyển hướng người dùng
            context.Response.Redirect("/index", false);
            return;
        }
    }
    context.Response.Cookies.Delete("sessionId", new CookieOptions
    {
        SameSite = SameSiteMode.Strict,
        Secure = false,
        HttpOnly = true
    });

    context.Response.Redirect("/logout-redirect", false);
    
});

app.Run();
