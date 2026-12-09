//using AutoMapper;
using FTSvn.Bussiness.Cache;
using FTSvn.Bussiness.Fms;
using FTSvn.Bussiness.Jwt;
using FTSvn.Bussiness.Service;
using FTSvn.Bussiness.Service.Hrm.Hr;
using FTSvn.Data.Repositories;
using FTSvn.Data.Repositories.Asset;
using FTSvn.Data.Repositories.Asset.DanhMuc;
using FTSvn.Data.Repositories.Auth;
using FTSvn.Data.Repositories.Hrm.Dm;
using FTSvn.Data.Repositories.Hrm.DM;
using FTSvn.Data.Repositories.Hrm.Hr;
using FTSvn.Data.Repositories.Hrm.Leave;
using FTSvn.Data.Repositories.Hrm.OT;
using FTSvn.Data.Repositories.Hrm.PR;
using FTSvn.Data.Repositories.Hrm.Sys;
using FTSvn.Data.Repositories.Hrm.TK;
using FTSvn.Data.Repositories.Incosaf;
using FTSvn.Data.Repositories.JobTran;
using FTSvn.Data.Repositories.Mobile;
using FTSvn.Data.Repositories.Sys;
using FTSvnWeb.Api;
using Main;
using Main.Singleton;
using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Authorization;
using Share.Fms;
using Share.Permission;

namespace FTSvnNetCore.Api
{
    public static class ServiceRegistration
    {
        public static void BuildServices(WebApplicationBuilder builder)
        {
            /* 1. Khai báo Hệ thông FTSMain */
            builder.Services.AddSingleton<FTSMain>();
            //builder.Services.AddSingleton<SystemVar>();
            builder.Services.AddSingleton<Language>();
            /* 2. Cấu hình biến hệ thống */
            SystemVar.RunConfiguration(builder.Configuration);
            /* 3. Business Layer (Logic nghiệp vụ): Các Service */
            RegisterService(builder.Services);
            /* 4. Data Layer (Truy cập dữ liệu): Các Repository, DbContext */
            RegisterRepository(builder.Services);
        }
        public static void BuildMapsterMapper(WebApplicationBuilder builder)
        {
            /* Cài đặt Mapster, và MapsterExtensions.Generator trên Nuget.
            * Install-Packag Mapster
            * Install-Package Mapster.DependencyInjection
            * Install-Packag MapsterExtensions.Generator
            */

            /* Phải đặt đúng thứ tự bên dưới:
             * 1. MappingProfile
             * 2. TypeAdapterConfig.GlobalSettings
             * 3. IMapper < ServiceMapper
             */
            MappingProfile.Register();
            builder.Services.AddSingleton(TypeAdapterConfig.GlobalSettings);
            builder.Services.AddScoped<MapsterMapper.IMapper, ServiceMapper>();
        }
        private static void RegisterService(IServiceCollection services)
        {
            services.AddScoped(typeof(IService<>), typeof(Service<>));
            var allLoadedAssemblies = AppDomain.CurrentDomain.GetAssemblies();
            // Thay đổi "YourApp.Bussiness" và "YourApp.Data.Contracts" để khớp với tên project của bạn
            var specificAssemblies = allLoadedAssemblies
                .Where(a => a.FullName != null && a.FullName.StartsWith("FTSvn.Bussiness"))
                .Distinct()
                .ToArray();
            // Danh sách các namespace không muốn quét tự động
            var excludedNamespaces = new[] { "FTSvn.Bussiness.Permission" };

            //3.Quét TẤT CẢ Service / Contract trong các Assembly đã chọn
            foreach (var assembly in specificAssemblies)
            {
                // Tìm tất cả các Interface và Class không trừu tượng
                var types = assembly.GetTypes();

                foreach (var implementation in types.Where(t => t.IsClass && !t.IsAbstract &&
                    t.Namespace != null &&
                    t.Namespace.StartsWith("FTSvn.Bussiness.Service") &&
                    t.Name.EndsWith("Service"))
                    )
                {
                    // Lấy Interface đầu tiên mà lớp triển khai, có tên khớp (ví dụ: BudgetService -> IBudgetService)
                    var serviceInterface = implementation.GetInterfaces()
                        .FirstOrDefault(i => i.Name == $"I{implementation.Name}");

                    // Đảm bảo Interface không phải là Generic (như IService<...>)
                    if (serviceInterface != null && serviceInterface.IsGenericType == false)
                    {
                        // 4. Đăng ký Service cụ thể: IBudgetService -> BudgetService
                        services.AddScoped(serviceInterface, implementation);
                    }
                }
            }
        }
        private static void RegisterRepository(IServiceCollection services)
        {
            services.AddScoped<ISys_Cache_TrackerRepository, Sys_Cache_TrackerRepository>();
            services.AddScoped<ISys_SystemVarRepository, Sys_SystemVarRepository>();
            services.AddScoped<IDm_OrganizationRepository, Dm_OrganizationRepository>();
            services.AddScoped<IDm_Pr_Hr_OrganizationRepository, Dm_Pr_Hr_OrganizationRepository>();
            services.AddScoped<IJob_TranRepository, Job_TranRepository>();
            services.AddScoped<IJob_Bell_NowRepository, Job_Bell_NowRepository>();
            services.AddScoped<IFcm_Job_Tran_ConfigRepository, Fcm_Job_Tran_ConfigRepository>();
            services.AddScoped<IHr_Document_FilestreamRepository, Hr_Document_FilestreamRepository>();
            services.AddScoped<IJob_Tran_File_AttachRepository, Job_Tran_File_AttachRepository>();
            services.AddScoped<IJob_TransactionRepository, Job_TransactionRepository>();
            services.AddScoped<IDm_Hr_Leave_ReasonRepository, Dm_Hr_Leave_ReasonRepository>();
            services.AddScoped<IDm_Hrm_WorkdayRepository, Dm_Hrm_WorkdayRepository>();
            services.AddScoped<IHr_Employee_Info_ViewRepository, Hr_Employee_Info_ViewRepository>();
            services.AddScoped<IHr_NotificationRepository, Hr_NotificationRepository>();
            services.AddScoped<IJob_Tran_StepRepository, Job_Tran_StepRepository>();
            services.AddScoped<IJobStatusRepository, JobStatusRepository>();
            services.AddScoped<IJT_FrKey_StepRepository, JT_FrKey_StepRepository>();
            services.AddScoped<IDm_Hr_Holiday_InfoRepository, Dm_Hr_Holiday_InfoRepository>();
            services.AddScoped<ISys_GridInfo_WebRepository, Sys_GridInfo_WebRepository>();
            services.AddScoped<IMobileConfigRepository, MobileConfigRepository>();
            services.AddScoped<ISec_App_DeviceRepository, Sec_App_DeviceRepository>();
            services.AddScoped<ISec_User_GroupRepository, Sec_User_GroupRepository>();
            services.AddScoped<ISec_User_Device_SessionRepository, Sec_User_Device_SessionRepository>();
            services.AddScoped<ISec_UserRepository, Sec_UserRepository>();
            services.AddScoped<ISys_Password_HistoryRepository, Sys_Password_HistoryRepository>();
            services.AddScoped<IHr_Position_OrganizationRepository, Hr_Position_OrganizationRepository>();
            services.AddScoped<IHr_Training_EmployeeRepository, Hr_Training_EmployeeRepository>();
            services.AddScoped<IHr_Employee_StatusRepository, Hr_Employee_StatusRepository>();
            services.AddScoped<IHr_Employee_InfoRepository, Hr_Employee_InfoRepository>();
            services.AddScoped<IHr_Employee_HistoryRepository, Hr_Employee_HistoryRepository>();
            services.AddScoped<IHr_Employee_EducationRepository, Hr_Employee_EducationRepository>();
            services.AddScoped<IPr_Pit_ReductionRepository, Pr_Pit_ReductionRepository>();
            services.AddScoped<IHr_Employee_HealthRepository, Hr_Employee_HealthRepository>();
            services.AddScoped<IHr_Employee_CertificationRepository, Hr_Employee_CertificationRepository>();
            services.AddScoped<IHr_CertificationRepository, Hr_CertificationRepository>();
            services.AddScoped<IHr_Employee_Emergency_ContactRepository, Hr_Employee_Emergency_ContactRepository>();
            services.AddScoped<IHr_Employee_ImagesRepository, Hr_Employee_ImagesRepository>();
            services.AddScoped<IHr_Employee_SignRepository, Hr_Employee_SignRepository>();
            services.AddScoped<IHr_Profile_ExitRepository, Hr_Profile_ExitRepository>();
            services.AddScoped<IMobileMenuRepository, MobileMenuRepository>();
            services.AddScoped<IMobileMenuGroupRepository, MobileMenuGroupRepository>();
            services.AddScoped<ISys_App_ConfigRepository, Sys_App_ConfigRepository>();
            services.AddScoped<ISec_Permission_NewRepository, Sec_Permission_NewRepository>();
            services.AddScoped<ISec_Permission_ApiRepository, Sec_Permission_ApiRepository>();
            services.AddScoped<IPr_Employee_Salary_NewRepository, Pr_Employee_Salary_NewRepository>();
            services.AddScoped<IHr_Project_JobRepository, Hr_Project_JobRepository>();
            services.AddScoped<IDm_ProvincesRepository, Dm_ProvincesRepository>();
            services.AddScoped<IDm_DistrictsRepository, Dm_DistrictsRepository>();
            services.AddScoped<IDm_JobRepository, Dm_JobRepository>();
            services.AddScoped<IDm_Contract_TypeRepository, Dm_Contract_TypeRepository>();
            services.AddScoped<IDm_Pr_ReasonRepository, Dm_Pr_ReasonRepository>();
            services.AddScoped<IDm_CommunesRepository, Dm_CommunesRepository>();
            services.AddScoped<IDm_Address_VersionRepository, Dm_Address_VersionRepository>();
            services.AddScoped<ISys_TranslateRepository, Sys_TranslateRepository>();
            services.AddScoped<IJT_BranchRepository, JT_BranchRepository>();
            services.AddScoped<IJT_Branch_StepRepository, JT_Branch_StepRepository>();
            services.AddScoped<IJT_Role_SetupRepository, JT_Role_SetupRepository>();
            services.AddScoped<IJob_Tran_Role_AssigmentRepository, Job_Tran_Role_AssigmentRepository>();
            services.AddScoped<IHr_Time_Checkinout_MapRepository, Hr_Time_Checkinout_MapRepository>();
            services.AddScoped<IHr_Time_Work_V4Repository, Hr_Time_Work_V4Repository>();
            services.AddScoped<IHr_Employee_Leave_AboutRepository, Hr_Employee_Leave_AboutRepository>();
            services.AddScoped<IHr_Employee_LeaveRepository, Hr_Employee_LeaveRepository>();
            services.AddScoped<IHr_Employee_Leave_About_NewRepository, Hr_Employee_Leave_About_NewRepository>();
            services.AddScoped<IHr_Employee_Leave_NewRepository, Hr_Employee_Leave_NewRepository>();
            services.AddScoped<IHr_Plan_OverTime_NewRepository, Hr_Plan_OverTime_NewRepository>();
            services.AddScoped<IHr_Employee_ContractRepository, Hr_Employee_ContractRepository>();
            services.AddScoped<IHr_Employee_EContractRepository, Hr_Employee_EContractRepository>();

            services.AddScoped<IHr_Employee_PoliticsRepository, Hr_Employee_PoliticsRepository>();
            services.AddScoped<IHr_Employee_RewardsRepository, Hr_Employee_RewardsRepository>();
            services.AddScoped<IHr_Employee_FaultsRepository, Hr_Employee_FaultsRepository>();
            services.AddScoped<IHr_Cd_DocDetailRepository, Hr_Cd_DocDetailRepository>();
            services.AddScoped<IHrm_Job_Desc_Position_LevelRepository, Hrm_Job_Desc_Position_LevelRepository>();
            services.AddScoped<IHr_AskRepository, Hr_AskRepository>();
            //services.AddScoped<IHr_Employee_ContractService, Hr_Employee_ContractService>();

            #region Asset
            services.AddScoped<IAsm_AssetRepository, Asm_AssetRepository>();
            services.AddScoped<IAsm_MT_TicketRepository, Asm_MT_TicketRepository>();
            services.AddScoped<IAsm_Dm_Assets_GroupRepository, Asm_Dm_Assets_GroupRepository>();
            #endregion

            //var repositoryassembly = typeof(Repository<>).Assembly; // Hoặc Assembly chứa các lớp con cụ thể
            //// Tìm tất cả các lớp CỤ THỂ (không abstract) kế thừa từ Repository<>
            //var repositoryImplementations = repositoryassembly.GetTypes()
            //    .Where(t => t.BaseType != null &&
            //                t.BaseType.IsGenericType &&
            //                t.BaseType.GetGenericTypeDefinition() == typeof(Repository<>) &&
            //                !t.IsAbstract);

            //foreach (var implementation in repositoryImplementations)
            //{
            //    // 1. Lấy kiểu Entity (ví dụ: Product từ Repository<Product>)
            //    var entityType = implementation.BaseType!.GetGenericArguments()[0];
            //    // 2. Tạo kiểu Interface (ví dụ: IRepository<Product>)
            //    var serviceInterface = typeof(IRepository<>).MakeGenericType(entityType);
            //    // 3. Đăng ký: IRepository<Product> -> ProductRepository
            //    // Container sẽ tự động inject FTSMain vào constructor của ProductRepository
            //    services.AddScoped(serviceInterface, implementation);
            //}

            ////Dòng này phải nằm cuối vì mức độ ưu tiên thấp nhất
            //services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        }
        public static void BuildPermission(WebApplicationBuilder builder)
        {
            var ApiRouteMode = builder.Configuration["ApiRouteMode"] ?? "All";
            var services = builder.Services;
            
            // Đăng ký tiện ích tạo Jwt Token
            builder.Services.AddScoped<IJwtHandler, JwtHandler>();
            if(ApiRouteMode == "APICustomer")
            {
                services.AddSingleton<ISystemVarCacheService, SystemVarCacheService>();
            }
            else /*if (ApiRouteMode != "APICustomer")*/
            {
                if (ApiRouteMode != "APIFMS")
                {
                    //services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();
                    /* CacheService  */
                    
                    services.AddSingleton<ISystemVarCacheService, SystemVarCacheService>();
                    services.AddSingleton<IPermissionCacheService, PermissionCacheService>();
                    
                    /* IStartupTask  */
                    services.AddScoped<IStartupTask, AppServicesTask>();
                    services.AddScoped<IStartupTask, SystemVarReloadTask>();
                    services.AddScoped<IStartupTask, EmployeeViewReloadTask>();
                    services.AddScoped<IStartupTask, PermissionReloadTask>();
                    services.AddScoped<IStartupTask, UserGroupReloadTask>();
                    services.AddScoped<IStartupTask, OrgCacheReloadTask>();
                    services.AddScoped<IStartupTask, PrOrgCacheReloadTask>();
                    services.AddScoped<IStartupTask, SysTranslateReloadTask>();
                    services.AddScoped<IStartupTask, JTBranchCacheReloadTask>();
                    services.AddScoped<IStartupTask, RoleOrgCacheReloadTask>();
                    services.AddScoped<IStartupTask, RoleSetupCacheReloadTask>();
                    services.AddScoped<IStartupTask, BranchStepCacheReloadTask>();
                    services.AddScoped<IStartupTask, JobTranCacheReloadTask>();
                    services.AddScoped<IStartupTask, TrackerReloadTask>();
                    

                    /* IAuthorizationHandler */
                    services.AddScoped<IAuthorizationHandler, PermissionHandler>();
                    
                }
                if (("," + ApiRouteMode + ",").Contains(",APIFMS,"))
                {
                    MappingFms.Register(builder.Services);
                    services.AddScoped<IAuthorizationHandler, FmsPermissionHandler>();

                    /* Hệ thống quản lý file */
                    services.AddSingleton<FileWatcherService>(sp =>
                    {
                        // Lấy môi trường hosting
                        var env = sp.GetRequiredService<IWebHostEnvironment>();

                        // Kết hợp đường dẫn web root (hoặc content root) với thư mục App_Data
                        string appDataPath = Path.Combine(env.ContentRootPath, FmsOptions.RootFolder, FmsOptions.DocumentFolder);

                        // Trả về service đã khởi tạo với đường dẫn động
                        return new FileWatcherService(appDataPath);
                    });
                }
            }
            services.AddHostedService<AppInitializer>();


        }


    }
}
