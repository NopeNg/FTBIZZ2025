//using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using FTSvn.Data.Entities;
using FTSvn.Data.Entities.Hrm.Hr;
using FTSvn.Data.Entities.Hrm.Leave;
using FTSvn.Data.Entities.JobTran;
using Share.Hrm.Hr;
using Share.Hrm.Leave;
using Share.JobTran;
using Mapster;
using Share.Sys;
using FTSvn.Data.Entities.Sys;
using FTSvn.Data.Entities.Incosaf;
using Share.Incosaf;
namespace FTSvnWeb.Api
{
    //public class MappingProfile : Profile
    //{
    //    public MappingProfile()
    //    {
    //        //CreateMap<BudgetModel, Budget>()
    //        //    .ForMember(dest => dest.DateCreate, opt => opt.MapFrom(src => DateTime.Now))
    //        //    .ForMember(dest => dest.Id, opt => opt.Ignore());
    //        //CreateMap<Budget, BudgetModel>();

    //        CreateMap<LeaveAboutModel, Hr_Employee_Leave_About>();
    //        CreateMap<Hr_Employee_Leave_About, LeaveAboutModel>();

    //        CreateMap<JobTranStatusModel, Job_Tran_Status>();
    //        CreateMap<Job_Tran_Status, JobTranStatusModel>();

    //        CreateMap<Dm_Hr_Leave_ReasonModel, Dm_Hr_Leave_Reason>();
    //        CreateMap<Dm_Hr_Leave_Reason, Dm_Hr_Leave_ReasonModel>();

    //        CreateMap<Dm_Hrm_WorkdayModel, Dm_Hrm_Workday>();
    //        CreateMap<Dm_Hrm_Workday, Dm_Hrm_WorkdayModel>();

    //    }
    //    public static void Register()
    //    {
    //        //TypeAdapterConfig<BudgetModel, Budget>
    //        //.NewConfig()
    //        //.Map(dest => dest.DateCreate, src => DateTime.Now)
    //        //.Ignore(dest => dest.Id);

    //        //TypeAdapterConfig<Budget, BudgetModel>
    //        //    .NewConfig();

    //        TypeAdapterConfig<LeaveAboutModel, Hr_Employee_Leave_About>.NewConfig();
    //        TypeAdapterConfig<Hr_Employee_Leave_About, LeaveAboutModel>.NewConfig();

    //        TypeAdapterConfig<JobTranStatusModel, Job_Tran_Status>.NewConfig();
    //        TypeAdapterConfig<Job_Tran_Status, JobTranStatusModel>.NewConfig();

    //        TypeAdapterConfig<Dm_Hr_Leave_ReasonModel, Dm_Hr_Leave_Reason>.NewConfig();
    //        TypeAdapterConfig<Dm_Hr_Leave_Reason, Dm_Hr_Leave_ReasonModel>.NewConfig();

    //        TypeAdapterConfig<Dm_Hrm_WorkdayModel, Dm_Hrm_Workday>.NewConfig();
    //        TypeAdapterConfig<Dm_Hrm_Workday, Dm_Hrm_WorkdayModel>.NewConfig();
    //    }

    //}

    public class MappingProfile
    {
        public static void Register()
        {
            //TypeAdapterConfig<BudgetModel, Budget>
            //.NewConfig()
            //.Map(dest => dest.DateCreate, src => DateTime.Now)
            //.Ignore(dest => dest.Id);

            //TypeAdapterConfig<Budget, BudgetModel>
            //    .NewConfig();

            TypeAdapterConfig<LeaveAboutModel, Hr_Employee_Leave_About>.NewConfig();
            TypeAdapterConfig<Hr_Employee_Leave_About, LeaveAboutModel>.NewConfig();

            TypeAdapterConfig<JobTranStatusModel, Job_Tran_Status>.NewConfig();
            TypeAdapterConfig<Job_Tran_Status, JobTranStatusModel>.NewConfig();

            TypeAdapterConfig<Dm_Hr_Leave_ReasonModel, Dm_Hr_Leave_Reason>.NewConfig();
            TypeAdapterConfig<Dm_Hr_Leave_Reason, Dm_Hr_Leave_ReasonModel>.NewConfig();

            TypeAdapterConfig<Dm_Hrm_WorkdayModel, Dm_Hrm_Workday>.NewConfig();
            TypeAdapterConfig<Dm_Hrm_Workday, Dm_Hrm_WorkdayModel>.NewConfig();

            TypeAdapterConfig<Hr_Project_JobModel, Hr_Project_Job>.NewConfig();
            TypeAdapterConfig<Hr_Project_Job, Hr_Project_JobModel>.NewConfig();

            // Map từ ViewModel (smallint) sang Entity (bool)
            //TypeAdapterConfig<Sys_GridModel, Sys_GridInfo_Web>.NewConfig()
            //    .Map(dest => dest.VISIBLE, src => src.VISIBLE ? (short)1 : (short)0)
            //    .Map(dest => dest.REQUIRE, src => src.REQUIRE ? (short)1 : (short)0)
            //    .Map(dest => dest.FIXCOLUMN, src => src.FIXCOLUMN ? (short)1 : (short)0)
            //    .Map(dest => dest.IS_SUM, src => src.IS_SUM ? (short)1 : (short)0)
            //    .Map(dest => dest.IS_GROUP, src => src.IS_GROUP ? (short)1 : (short)0)
            //    .Map(dest => dest.IS_READONLY, src => src.IS_READONLY ? (short)1 : (short)0);

            //// Map từ Entity (smallint) sang ViewModel (bool)
            //TypeAdapterConfig<Sys_GridInfo_Web, Sys_GridModel>.NewConfig()
            //    .Map(dest => dest.VISIBLE, src => src.VISIBLE == 1)
            //    .Map(dest => dest.REQUIRE, src => src.REQUIRE == 1)
            //    .Map(dest => dest.FIXCOLUMN, src => src.FIXCOLUMN == 1)
            //    .Map(dest => dest.IS_SUM, src => src.IS_SUM == 1)
            //    .Map(dest => dest.IS_GROUP, src => src.IS_GROUP == 1)
            //    .Map(dest => dest.IS_READONLY, src => src.IS_READONLY == 1);

        }
    }
}
