using Azure.Core;
using FTSvn.Bussiness.Fms;
using FTSvn.Data.Entities.Hrm.Hr;
using FTSvn.Data.Entities.Hrm.PR;
using FTSvn.Data.Repositories.Hrm.PR;
using Main;
using Main.Extensions;
using MapsterMapper;
using Microsoft.Extensions.Configuration;
using Share.Auth;
using Share.Constants;
using Share.Fms;
using Share.Hrm.PR;
using Share.Permission;
using System;
using System.Collections.Generic;
using System.Text;

namespace FTSvn.Bussiness.Service.Hrm.PR
{
    public interface IPr_Employee_Salary_NewService : IService<Pr_Employee_Salary_New>
    {
        Task<(List<PayslipModel> Payslips, string ApiTransmitUrl)> GetPaylipsYear(int Year, string? EmployeeId, string? TkType);
    }

    public class Pr_Employee_Salary_NewService : Service<Pr_Employee_Salary_New>, IPr_Employee_Salary_NewService
    {
        private readonly IPr_Employee_Salary_NewRepository _repo;
        private readonly IConfiguration _config;
        private readonly FmsClient _fmsClient;

        public Pr_Employee_Salary_NewService(IPr_Employee_Salary_NewRepository repo, IMapper mapper,
            IConfiguration config,
            FmsClient fmsClient)
            : base(repo, mapper)
        {
            _repo = repo;
            _config = config;
            _fmsClient = fmsClient;
        }
        public async Task<(List<PayslipModel> Payslips, string ApiTransmitUrl)> GetPaylipsYear(int Year, string? EmployeeId, string? TkType)
        {
            if(Year < 1)
                throw new ArgumentException("MSG_YEAR_INVALD");
            if (string.IsNullOrWhiteSpace(EmployeeId))
                throw new ArgumentException("MSG_EMPLOYEE_ID_INVALD");
            string ApiTransmitUrl = string.Empty;
            List<string> filePaths = new();
            List<PayslipModel> Payslips = await _repo.GetPaylipsYearAsync(Year, EmployeeId, TkType);
            string ApibaseUrl = _config["FmsApiBase:URL"]?.ToString() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(ApibaseUrl))
            {
                ApiTransmitUrl = _fmsClient.BuildApiUrl(ApiRoutes.Fms.Transmit);
                foreach (var item in Payslips)
                {
                    item.FILE_NAME = (item.EMPLOYEE_ID + "_" + item.TIMEKEEPING_TYPE + ".pdf");
                    item.FILE_PATH = Path.Combine(FmsModules.payslip, item.YEAR_VIEW.ToString(), item.MONTH_VIEW.ToString("00"), item.FILE_NAME);
                    filePaths.Add(item.FILE_PATH);
                }
                filePaths = filePaths.Distinct().ToList();
                List<BuildClaim> buildClaims = new()
                {
                    new() { Type = "module", Value = FmsModules.payslip },
                    new() { Type = FmsModules.payslip, Value = ApiRoutes.Fms.FileExists },
                    new() { Type = "minute", Value = "1" },
                };
                var response = await _fmsClient.PostAsJsonAsync<List<string>>(ApiRoutes.Fms.FileExists, filePaths, buildClaims);
                if (!response.IsSuccessStatusCode)
                {
                    (Result? apiError, string json) = await response.GetContentAsync<Result>();
                    if (apiError == null) throw new Exception(json);
                }
                var (data, _) = await response.GetContentAsync<Dictionary<string, bool>>();
                if (data == null) throw new Exception("MSG_DATA_INVALID");
                Dictionary<string, bool> rs = new Dictionary<string, bool>(data, StringComparer.OrdinalIgnoreCase);
                Payslips.ForEach(x => x.FILE_EXISTS = rs.TryGetValue(x.FILE_PATH, out var exists) && exists);
            }
            return (Payslips, ApiTransmitUrl);
        }
    }
}
