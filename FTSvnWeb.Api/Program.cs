using FirebaseAdmin;
using FTSvn.Bussiness.Fms;
using FTSvnNetCore.Api;
using FTSvnWeb.Api;
using FTSvnWeb.Api.Attributes;
using FTSvnWeb.Api.Base.Utilities;
using Google.Apis.Auth.OAuth2;
using Main;
using Main.Extensions;
using Main.Singleton;
using Main.Utilities;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Share.Constants;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpContextAccessor();

var ApiRouteMode = builder.Configuration["ApiRouteMode"] ?? "All";
// 1. Hạ tầng (Infrastructure): Mapster, Logging, Cache, HttpClient...
ServiceRegistration.BuildMapsterMapper(builder);

if (ApiRouteMode != "APIFMS")
{
    /* 2. Nạp cấu hình DI cho Services, Repository */
    ServiceRegistration.BuildServices(builder);
}
else
{
    /* 3. Cấu hình Api Upload  */
    FmsConfigHelper.RunConfiguration(builder);
}
ServiceRegistration.BuildPermission(builder);

string jwtIssuer = builder.Configuration["JwtIssuer"] ?? string.Empty;
string jwtAudience = builder.Configuration["JwtAudience"] ?? string.Empty;
string jwtSecKey = builder.Configuration["FtsvnTenant:JwtSecurityKey"] ?? string.Empty;
if (!string.IsNullOrWhiteSpace(jwtSecKey))
{
    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecKey)),
        };
    });
}

builder.Services.AddAuthorization(options =>
{  // LUẬT MẶC ĐỊNH: Áp dụng cho mọi chỗ ghi [Authorize] thông thường để load dữ liệu
   options.DefaultPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .RequireClaim(ApiClaim.Default.Type, ApiClaim.Default.Value) // Token chặng cuối mới có cái này
        .Build();

    // LUẬT RIÊNG CHO TRẠM GÁC 2: Hàm verify Smart OTP
    options.AddPolicy(ApiPolicy.SmartOTP, policy =>
        policy.RequireAuthenticatedUser()
              .RequireClaim(ApiClaim.SmartOTP.Type, ApiClaim.SmartOTP.Value)); // Phải xong bước 1

    options.AddPolicy(ApiPolicy.APIFMS, policy => policy.RequireAuthenticatedUser().RequireClaim(ApiClaim.APIFMS.Type, ApiClaim.APIFMS.Value));
    //options.AddPolicy("Permission", policy => policy.RequireAuthenticatedUser());

});

builder.Services.AddHttpClient();
builder.Services.AddHttpClient<FmsClient>();
// 2. Định nghĩa riêng một con "FirebaseClient" cực trâu bò cho con Middleware mới viết
builder.Services.AddHttpClient("FirebaseClient", client =>
{
    client.DefaultRequestHeaders.UserAgent.Clear();
    client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");
})
.ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
{
    PooledConnectionLifetime = TimeSpan.FromMinutes(2),
    PooledConnectionIdleTimeout = TimeSpan.FromMinutes(1),
    MaxConnectionsPerServer = 5000
});

builder.WebHost.ConfigureKestrel(options =>
{
    // Đặt 100MB (hoặc lớn hơn) để khớp với FormOptions. Cấu hình Kestrel
    options.Limits.MaxRequestBodySize = 100 * 1024 * 1024;
});
builder.Services.Configure<FormOptions>(options =>
{
    // Ép đẩy dữ liệu xuống đĩa ngay lập tức, không dùng RAM làm bộ đệm
    options.MemoryBufferThreshold = 0;

    // Giới hạn tổng kích thước request (tính bằng bytes)
    // 100MB = 100 * 1024 * 1024 = 104,857,600 bytes
    options.MultipartBodyLengthLimit = 100 * 1024 * 1024;
});
builder.Services.AddRateLimiter(options =>
{
    // Định nghĩa chính sách DownloadPolicy
    options.AddConcurrencyLimiter("DownloadPolicy", opt =>
    {
        // Cho phép tối đa 100 người tải cùng lúc (tùy chỉnh theo CPU/RAM server)
        opt.PermitLimit = 100;

        // Hàng đợi tối đa 1.000 người, giúp user không bị lỗi 429
        opt.QueueLimit = 1000;

        // Người vào trước được xử lý trước
        opt.QueueProcessingOrder = System.Threading.RateLimiting.QueueProcessingOrder.OldestFirst;
    });

    // Trả về lỗi 429 nếu server quá tải (hàng đợi cũng đầy)
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
});
builder.Services.AddControllers(options =>
{
    // Bơm IConfiguration vào bộ lọc route của mình
    options.Conventions.Add(new ApiVisibilityConvention(builder.Configuration));
    options.Filters.Add<UserInfoFilter>();
});
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = builder.Configuration["ApiNameGroup"],
        Version = "v1"
    });
    // 1. ĐỊNH NGHĨA THÊM Ô NHẬP Bearer token
    c.AddSecurityDefinition("bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
    });
    // 2. ĐỊNH NGHĨA THÊM Ô NHẬP FIREBASE APPCHECK token
    c.AddSecurityDefinition("FirebaseAppCheck", new OpenApiSecurityScheme
    {
        Description = "Enter your Firebase AppCheck token here.",
        Name = "X-Firebase-AppCheck",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "ApiKeyScheme"
    });
    // 3. Định nghĩa Web AppCheck
    c.AddSecurityDefinition("WebAppCheck", new OpenApiSecurityScheme
    {
        Description = "Enter your Web AppCheck token here.",
        Name = "X-Web-AppCheck",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "ApiKeyScheme"
    });

    // 4. Định nghĩa Windows AppCheck
    c.AddSecurityDefinition("WinAppCheck", new OpenApiSecurityScheme
    {
        Description = "Enter your Windows AppCheck token here.",
        Name = "X-Win-AppCheck",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "ApiKeyScheme"
    });
    // 4. Định nghĩa bọn ngoại lai
    c.AddSecurityDefinition("ExternalAppCheck", new OpenApiSecurityScheme
    {
        Description = "Enter your External AppCheck token here.",
        Name = "X-External-AppCheck",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "ApiKeyScheme"
    });

    c.AddSecurityRequirement(document =>
    {
        return new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecuritySchemeReference("bearer", document),
                new List<string>()
            },
            {
                new OpenApiSecuritySchemeReference("FirebaseAppCheck", document),
                new List<string>()
            },
            {
                new OpenApiSecuritySchemeReference("WebAppCheck", document),
                new List<string>()
            },
            {
                new OpenApiSecuritySchemeReference("WinAppCheck", document),
                new List<string>()
            },
            {
                new OpenApiSecuritySchemeReference("ExternalAppCheck", document),
                new List<string>()
            }
        };
    });
    c.DocumentFilter<SwaggerUniquePathFilter>();
});

// KHỞI TẠO FIREBASE ADMIN SDK TỪ CHUỖI STRING
if (!string.IsNullOrEmpty(builder.Configuration["firebaseAdmin"]))
{
    if (FirebaseApp.DefaultInstance == null)
    {
        // Gọi hàm FromJson và chỉ định rõ kiểu dữ liệu là <ServiceAccountCredential>
        var specificCredential = CredentialFactory.FromJson<ServiceAccountCredential>(Functions.DecryptRfc2898(builder.Configuration["firebaseAdmin"] ?? string.Empty));
        // Đổi sang đối tượng GoogleCredential thông qua extension method .ToGoogleCredential()
        var googleCredential = specificCredential.ToGoogleCredential();
        // Nạp vào FirebaseApp là xong sạch sẽ
        FirebaseApp.Create(new AppOptions()
        {
            Credential = googleCredential
        });
    }
}

var app = builder.Build();
if(ApiRouteMode != "APIFMS")
{
    var ftsMain = app.Services.GetRequiredService<FTSMain>();
    await ftsMain.RunFTSMain();
    app.Services.GetRequiredService<Language>();
}

var enableSwagger = app.Environment.IsDevelopment() || builder.Configuration.GetValue<bool>("Swagger:Enabled");
if (enableSwagger)
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.DocumentTitle = builder.Configuration["ApiNameGroup"];
        c.SwaggerEndpoint("v1/swagger.json", builder.Configuration["ApiNameGroup"]);
    });
}

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.MapOpenApi();
//}
app.UseStaticFiles();
app.UseHttpsRedirection();
// 2. BẬT TẦNG ROUTING TRƯỚC (Để .NET định tuyến các link API nội bộ xong xuôi đã)
app.UseRouting();
app.UseRateLimiter();
// 3. ĐẶT MIDDLEWARE Ở ĐÂY: Chỉ kích hoạt khi có request thực tế đâm vào link API
app.UseMiddleware<FlexibleAppCheckMiddleware>();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.UseBridge(); // Khởi tạo toàn bộ cầu nối tĩnh cho Repository
app.UseException();
app.Run();


