using axRazor.Components;
using axRazor.Shared;
using FTSvnWeb.Server.Base;
using FTSvnWeb.Server.Models.Account;
using FTSvnWeb.Server.Shared.Partial;
using Main.Dtos;
using Main.Extensions;
using Main.Utilities;
using Mapster;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Share.Auth;
using Share.Hrm.Leave;
using Share.JobTran;
using Share.JobTran.Dtos;
using System.Data;
using System.Text.Json;
using System.Text.Json.Serialization;
using static FTSvnWeb.Server.Shared.Partial.ServerFilter;

namespace FTSvnWeb.Server.Pages.Portal.Hrm.Leave
{
    public partial class Apply_leaves_day: ObjectBaseComponent
    {

        #region Cấu hình defaulvalue
        public bool is_employeeSubPrORG { get; set; } = false;
        public string visibleControl { get; set; } = "IS_HOLIDAY,EXCLUDE_WORKDAY_ID,SUB_EMPLOYEE_ID,EMPLOYEE_ID_CHECK,EMPLOYEE_ID_APPROVED";
        private async Task<AxMultiSelectResult<ItemVisible>> OnReadItemVisible(AxMultiSelectEventArgs args)
        {
            List<ItemVisible> Items = new()
            {
                new ItemVisible { Id = "IS_HOLIDAY", Name = "IS_HOLIDAY" },
                new ItemVisible { Id = "EXCLUDE_WORKDAY_ID", Name = "EXCLUDE_WORKDAY_ID" },
                new ItemVisible { Id = "SUB_EMPLOYEE_ID", Name = "SUB_EMPLOYEE_ID" },
                new ItemVisible { Id = "EMPLOYEE_ID_CHECK", Name = "EMPLOYEE_ID_CHECK" },
                new ItemVisible { Id = "EMPLOYEE_ID_APPROVED", Name = "EMPLOYEE_ID_APPROVED" },
                new ItemVisible { Id = "NEXT_EMPLOYEE_ID", Name = "NEXT_EMPLOYEE_ID" },
                new ItemVisible { Id = "leaveinfo1", Name = "leaveinfo1" },
                new ItemVisible { Id = "LEAVE_DATE_1", Name = "LEAVE_DATE_1" },
                new ItemVisible { Id = "LEAVE_NUM_1", Name = "LEAVE_NUM_1" },
                new ItemVisible { Id = "LEAVE_EXTRA_1", Name = "LEAVE_EXTRA_1" },
                new ItemVisible { Id = "leaveinfo2", Name = "leaveinfo2" },
                new ItemVisible { Id = "LEAVE_DATE_2", Name = "LEAVE_DATE_2" },
                new ItemVisible { Id = "LEAVE_NUM_2", Name = "LEAVE_NUM_2" },
                new ItemVisible { Id = "LEAVE_EXTRA_2", Name = "LEAVE_EXTRA_2" },
                new ItemVisible { Id = "leaveinfo3", Name = "leaveinfo3" },
                new ItemVisible { Id = "LEAVE_DATE_3", Name = "LEAVE_DATE_3" },
                new ItemVisible { Id = "LEAVE_NUM_3", Name = "LEAVE_NUM_3" },
                new ItemVisible { Id = "LEAVE_EXTRA_3", Name = "LEAVE_EXTRA_3" },
            };
            return await Task.FromResult(
                new AxMultiSelectResult<ItemVisible>
                {
                    Data = Items,
                    Total = Items.Count
                }
            );
        }
        private string columnSAB { get; set; } = string.Empty;
        protected class ConfigSAB
        {
            public string Id { get; set; } = string.Empty;
            public string Name { get; set; } = string.Empty;
        }
        private async Task<AxMultiSelectResult<ConfigSAB>> OnReadColumnSAB(AxMultiSelectEventArgs args)
        {
            List<ConfigSAB> Items = new()
            {
                new ConfigSAB { Id = "YEAR_SUM", Name = "YEAR_SUM" },
                new ConfigSAB { Id = "SABBATICAL_LAST_YEAR", Name = "SABBATICAL_LAST_YEAR" },
                new ConfigSAB { Id = "SABBATICAL_YEAR", Name = "SABBATICAL_YEAR" },
                new ConfigSAB { Id = "SABBATICAL_CANCEL", Name = "SABBATICAL_CANCEL" },
                new ConfigSAB { Id = "LIMIT", Name = "LIMIT" },
                new ConfigSAB { Id = "REST", Name = "REST" },
                new ConfigSAB { Id = "NOTES", Name = "NOTES" },
                new ConfigSAB { Id = "SABBATICAL_YEAR_MAX", Name = "SABBATICAL_YEAR_MAX" },
                new ConfigSAB { Id = "SABBATICAL_SENIORITY", Name = "SABBATICAL_SENIORITY" },
                new ConfigSAB { Id = "SABBATICAL_LIQUIDATION", Name = "SABBATICAL_LIQUIDATION" },
                new ConfigSAB { Id = "SABBATICAL_LIQUIDATION_MONTH", Name = "SABBATICAL_LIQUIDATION_MONTH" },
                new ConfigSAB { Id = "OFFSET", Name = "OFFSET" },
                new ConfigSAB { Id = "EX_A1", Name = "EX_A1" },
                new ConfigSAB { Id = "EX_A2", Name = "EX_A2" },
                new ConfigSAB { Id = "EX_A3", Name = "EX_A3" },
                new ConfigSAB { Id = "EX_A4", Name = "EX_A4" },
                new ConfigSAB { Id = "EX_A5", Name = "EX_A5" },
                new ConfigSAB { Id = "EX_A6", Name = "EX_A6" },
                new ConfigSAB { Id = "EX_A7", Name = "EX_A7" },
                new ConfigSAB { Id = "EX_A8", Name = "EX_A8" },
                new ConfigSAB { Id = "EX_A9", Name = "EX_A9" },
                new ConfigSAB { Id = "EX_B1", Name = "EX_B1" },
                new ConfigSAB { Id = "EX_B2", Name = "EX_B2" },
                new ConfigSAB { Id = "EX_B3", Name = "EX_B3" },
                new ConfigSAB { Id = "EX_B4", Name = "EX_B4" },
                new ConfigSAB { Id = "EX_B5", Name = "EX_B5" },
                new ConfigSAB { Id = "EX_B6", Name = "EX_B6" },
                new ConfigSAB { Id = "EX_B7", Name = "EX_B7" },
                new ConfigSAB { Id = "EX_B8", Name = "EX_B8" },
                new ConfigSAB { Id = "EX_B9", Name = "EX_B9" },
                new ConfigSAB { Id = "COPY_B1", Name = "COPY_B1" },
                new ConfigSAB { Id = "COPY_B2", Name = "COPY_B2" },
                new ConfigSAB { Id = "COPY_B3", Name = "COPY_B3" },
                new ConfigSAB { Id = "COPY_B4", Name = "COPY_B4" },
                new ConfigSAB { Id = "COPY_B5", Name = "COPY_B5" },
                new ConfigSAB { Id = "COPY_B6", Name = "COPY_B6" },
                new ConfigSAB { Id = "COPY_B7", Name = "COPY_B7" },
                new ConfigSAB { Id = "COPY_B8", Name = "COPY_B8" },
                new ConfigSAB { Id = "COPY_B9", Name = "COPY_B9" },
                new ConfigSAB { Id = "COPY_TX_A1", Name = "COPY_TX_A1" },
                new ConfigSAB { Id = "COPY_TX_A2", Name = "COPY_TX_A2" },
                new ConfigSAB { Id = "COPY_TX_A3", Name = "COPY_TX_A3" },
                new ConfigSAB { Id = "COPY_TX_A4", Name = "COPY_TX_A4" },
                new ConfigSAB { Id = "COPY_TX_A5", Name = "COPY_TX_A5" },
                new ConfigSAB { Id = "COPY_DT_A1", Name = "COPY_DT_A1" },
                new ConfigSAB { Id = "COPY_DT_A2", Name = "COPY_DT_A2" },
                new ConfigSAB { Id = "COPY_DT_A3", Name = "COPY_DT_A3" },
                new ConfigSAB { Id = "COPY_DT_A4", Name = "COPY_DT_A4" },
                new ConfigSAB { Id = "COPY_DT_A5", Name = "COPY_DT_A5" },
                new ConfigSAB { Id = "EX_C1", Name = "EX_C1" },
                new ConfigSAB { Id = "EX_C2", Name = "EX_C2" },
                new ConfigSAB { Id = "EX_C3", Name = "EX_C3" },
                new ConfigSAB { Id = "EX_C4", Name = "EX_C4" },
                new ConfigSAB { Id = "EX_C5", Name = "EX_C5" },
                new ConfigSAB { Id = "EX_C6", Name = "EX_C6" },
                new ConfigSAB { Id = "EX_C7", Name = "EX_C7" },
                new ConfigSAB { Id = "EX_C8", Name = "EX_C8" },
                new ConfigSAB { Id = "EX_C9", Name = "EX_C9" },
                new ConfigSAB { Id = "EX_D1", Name = "EX_D1" },
                new ConfigSAB { Id = "EX_D2", Name = "EX_D2" },
                new ConfigSAB { Id = "EX_D3", Name = "EX_D3" },
                new ConfigSAB { Id = "EX_D4", Name = "EX_D4" },
                new ConfigSAB { Id = "EX_D5", Name = "EX_D5" },
                new ConfigSAB { Id = "EX_D6", Name = "EX_D6" },
                new ConfigSAB { Id = "EX_D7", Name = "EX_D7" },
                new ConfigSAB { Id = "EX_D8", Name = "EX_D8" },
                new ConfigSAB { Id = "EX_D9", Name = "EX_D9" },
                new ConfigSAB { Id = "COPY_A1", Name = "COPY_A1" },
                new ConfigSAB { Id = "COPY_A2", Name = "COPY_A2" },
                new ConfigSAB { Id = "COPY_A3", Name = "COPY_A3" },
                new ConfigSAB { Id = "COPY_A4", Name = "COPY_A4" },
                new ConfigSAB { Id = "COPY_A5", Name = "COPY_A5" },
                new ConfigSAB { Id = "COPY_A6", Name = "COPY_A6" },
                new ConfigSAB { Id = "COPY_A7", Name = "COPY_A7" },
                new ConfigSAB { Id = "COPY_A8", Name = "COPY_A8" },
                new ConfigSAB { Id = "COPY_A9", Name = "COPY_A9" },
                new ConfigSAB { Id = "COPY_C1", Name = "COPY_C1" },
                new ConfigSAB { Id = "COPY_C2", Name = "COPY_C2" },
                new ConfigSAB { Id = "COPY_C3", Name = "COPY_C3" },
                new ConfigSAB { Id = "COPY_C4", Name = "COPY_C4" },
                new ConfigSAB { Id = "COPY_C5", Name = "COPY_C5" },
                new ConfigSAB { Id = "COPY_C6", Name = "COPY_C6" },
                new ConfigSAB { Id = "COPY_C7", Name = "COPY_C7" },
                new ConfigSAB { Id = "COPY_C8", Name = "COPY_C8" },
                new ConfigSAB { Id = "COPY_C9", Name = "COPY_C9" },
                new ConfigSAB { Id = "COPY_D1", Name = "COPY_D1" },
                new ConfigSAB { Id = "COPY_D2", Name = "COPY_D2" },
                new ConfigSAB { Id = "COPY_D3", Name = "COPY_D3" },
                new ConfigSAB { Id = "COPY_D4", Name = "COPY_D4" },
                new ConfigSAB { Id = "COPY_D5", Name = "COPY_D5" },
                new ConfigSAB { Id = "COPY_D6", Name = "COPY_D6" },
                new ConfigSAB { Id = "COPY_D7", Name = "COPY_D7" },
                new ConfigSAB { Id = "COPY_D8", Name = "COPY_D8" },
                new ConfigSAB { Id = "COPY_D9", Name = "COPY_D9" },
                new ConfigSAB { Id = "STR_EXTR_A1", Name = "STR_EXTR_A1" },
                new ConfigSAB { Id = "STR_EXTR_A2", Name = "STR_EXTR_A2" },
                new ConfigSAB { Id = "STR_EXTR_A3", Name = "STR_EXTR_A3" },
                new ConfigSAB { Id = "STR_EXTR_A4", Name = "STR_EXTR_A4" },
                new ConfigSAB { Id = "STR_EXTR_A5", Name = "STR_EXTR_A5" },
                new ConfigSAB { Id = "STR_EXTR_A6", Name = "STR_EXTR_A6" },
                new ConfigSAB { Id = "STR_EXTR_A7", Name = "STR_EXTR_A7" },
                new ConfigSAB { Id = "STR_EXTR_A8", Name = "STR_EXTR_A8" },
                new ConfigSAB { Id = "STR_EXTR_A9", Name = "STR_EXTR_A9" },
                new ConfigSAB { Id = "MONTH_ADD1", Name = "MONTH_ADD1" },
                new ConfigSAB { Id = "MONTH_ADD2", Name = "MONTH_ADD2" },
                new ConfigSAB { Id = "MONTH_ADD3", Name = "MONTH_ADD3" },
                new ConfigSAB { Id = "MONTH_ADD4", Name = "MONTH_ADD4" },
                new ConfigSAB { Id = "MONTH_ADD4", Name = "MONTH_ADD4" },
                new ConfigSAB { Id = "MONTH_ADD5", Name = "MONTH_ADD5" },
                new ConfigSAB { Id = "MONTH_ADD6", Name = "MONTH_ADD6" },
                new ConfigSAB { Id = "MONTH_ADD7", Name = "MONTH_ADD7" },
                new ConfigSAB { Id = "MONTH_ADD9", Name = "MONTH_ADD9" },
                new ConfigSAB { Id = "MONTH_ADD10", Name = "MONTH_ADD10" },
                new ConfigSAB { Id = "MONTH_ADD11", Name = "MONTH_ADD11" },
                new ConfigSAB { Id = "MONTH_ADD12", Name = "MONTH_ADD12" },
                new ConfigSAB { Id = "MONTH_CALC1", Name = "MONTH_CALC1" },
                new ConfigSAB { Id = "MONTH_CALC2", Name = "MONTH_CALC2" },
                new ConfigSAB { Id = "MONTH_CALC3", Name = "MONTH_CALC3" },
                new ConfigSAB { Id = "MONTH_CALC4", Name = "MONTH_CALC4" },
                new ConfigSAB { Id = "MONTH_CALC5", Name = "MONTH_CALC5" },
                new ConfigSAB { Id = "MONTH_CALC6", Name = "MONTH_CALC5" },
                new ConfigSAB { Id = "MONTH_CALC7", Name = "MONTH_CALC7" },
                new ConfigSAB { Id = "MONTH_CALC8", Name = "MONTH_CALC8" },
                new ConfigSAB { Id = "MONTH_CALC9", Name = "MONTH_CALC9" },
                new ConfigSAB { Id = "MONTH_CALC10", Name = "MONTH_CALC10" },
                new ConfigSAB { Id = "MONTH_CALC11", Name = "MONTH_CALC11" },
                new ConfigSAB { Id = "MONTH_CALC12", Name = "MONTH_CALC12" },
                new ConfigSAB { Id = "MONTH_CALC_SUM", Name = "MONTH_CALC_SUM" },
                new ConfigSAB { Id = "ORIGIN_YEAR_SUM", Name = "ORIGIN_YEAR_SUM" },
                new ConfigSAB { Id = "ORIGIN_SABBATICAL_LAST_YEAR", Name = "ORIGIN_SABBATICAL_LAST_YEAR" },
                new ConfigSAB { Id = "ORIGIN_SABBATICAL_YEAR", Name = "ORIGIN_SABBATICAL_YEAR" },
                new ConfigSAB { Id = "ORIGIN_SABBATICAL_CANCEL", Name = "ORIGIN_SABBATICAL_CANCEL" },
                new ConfigSAB { Id = "ORIGIN_LIMIT", Name = "ORIGIN_LIMIT" },
                new ConfigSAB { Id = "ORIGIN_REST", Name = "ORIGIN_REST" },
                new ConfigSAB { Id = "ORIGIN_SABBATICAL_YEAR_MAX", Name = "ORIGIN_SABBATICAL_YEAR_MAX" },
                new ConfigSAB { Id = "ORIGIN_SABBATICAL_SENIORITY", Name = "ORIGIN_SABBATICAL_SENIORITY" },
                new ConfigSAB { Id = "ORIGIN_SABBATICAL_LIQUIDATION", Name = "ORIGIN_SABBATICAL_LIQUIDATION" },
                new ConfigSAB { Id = "ORIGIN_SABBATICAL_LIQUIDATION_MONTH", Name = "ORIGIN_SABBATICAL_LIQUIDATION_MONTH" },
                new ConfigSAB { Id = "REST_YEAR", Name = "REST_YEAR" },
                new ConfigSAB { Id = "EMPLOYEE_NAME", Name = "EMPLOYEE_NAME" },
                new ConfigSAB { Id = "DATE_COMPANY", Name = "DATE_COMPANY" },
                new ConfigSAB { Id = "DATE_GROUP_COMPANY", Name = "DATE_GROUP_COMPANY" },
                new ConfigSAB { Id = "PR_ORGANIZATION_ID", Name = "PR_ORGANIZATION_ID" },
                new ConfigSAB { Id = "PR_ORGANIZATION_NAME", Name = "PR_ORGANIZATION_NAME" },
                new ConfigSAB { Id = "HR_ORGANIZATION_TYPE", Name = "HR_ORGANIZATION_TYPE" },
                new ConfigSAB { Id = "PR_ORGANIZATION_NAME_EN", Name = "PR_ORGANIZATION_NAME_EN" },
                new ConfigSAB { Id = "PR_ORGANIZATION_NAME_OTHER", Name = "PR_ORGANIZATION_NAME_OTHER" },
                new ConfigSAB { Id = "POSITION_ID", Name = "POSITION_ID" },
                new ConfigSAB { Id = "EMPLOYEE_LEVEL_NAME", Name = "EMPLOYEE_LEVEL_NAME" },
                new ConfigSAB { Id = "EMPLOYEE_LEVEL_NAME_OTHER", Name = "EMPLOYEE_LEVEL_NAME_OTHER" },
                new ConfigSAB { Id = "POSITION_NAME_EN", Name = "POSITION_NAME_EN" },
                new ConfigSAB { Id = "POSITION_NAME_OTHER", Name = "POSITION_NAME_OTHER" },
                new ConfigSAB { Id = "HR_PARENT_ORGANIZATION_ID", Name = "HR_PARENT_ORGANIZATION_ID" },
                new ConfigSAB { Id = "ORGANIZATION_ID", Name = "ORGANIZATION_ID" },
                new ConfigSAB { Id = "PR_ORG_LV1_ID", Name = "PR_ORG_LV1_ID" },
                new ConfigSAB { Id = "PR_ORG_LV2_ID", Name = "PR_ORG_LV2_ID" },
                new ConfigSAB { Id = "PR_ORG_LV3_ID", Name = "PR_ORG_LV3_ID" },
                new ConfigSAB { Id = "PR_ORG_LV4_ID", Name = "PR_ORG_LV4_ID" },
                new ConfigSAB { Id = "PR_ORG_LV5_ID", Name = "PR_ORG_LV5_ID" },
                new ConfigSAB { Id = "PR_ORG_LV6_ID", Name = "PR_ORG_LV6_ID" },
                new ConfigSAB { Id = "PR_ORG_NAME_LV1", Name = "PR_ORG_NAME_LV1" },
                new ConfigSAB { Id = "PR_ORG_NAME_EN_LV1", Name = "PR_ORG_NAME_EN_LV1" },
                new ConfigSAB { Id = "PR_ORG_NAME_OTHER_LV1", Name = "PR_ORG_NAME_OTHER_LV1" },
                new ConfigSAB { Id = "PR_ORG_NAME_LV2", Name = "PR_ORG_NAME_LV2" },
                new ConfigSAB { Id = "PR_ORG_NAME_EN_LV2", Name = "PR_ORG_NAME_EN_LV2" },
                new ConfigSAB { Id = "PR_ORG_NAME_OTHER_LV2", Name = "PR_ORG_NAME_OTHER_LV2" },
                new ConfigSAB { Id = "PR_ORG_NAME_LV3", Name = "PR_ORG_NAME_LV3" },
                new ConfigSAB { Id = "PR_ORG_NAME_EN_LV3", Name = "PR_ORG_NAME_EN_LV3" },
                new ConfigSAB { Id = "PR_ORG_NAME_OTHER_LV3", Name = "PR_ORG_NAME_OTHER_LV3" },
                new ConfigSAB { Id = "PR_ORG_NAME_LV4", Name = "PR_ORG_NAME_LV4" },
                new ConfigSAB { Id = "PR_ORG_NAME_EN_LV4", Name = "PR_ORG_NAME_EN_LV4" },
                new ConfigSAB { Id = "PR_ORG_NAME_OTHER_LV4", Name = "PR_ORG_NAME_OTHER_LV4" },
                new ConfigSAB { Id = "PR_ORG_NAME_LV5", Name = "PR_ORG_NAME_LV5" },
                new ConfigSAB { Id = "PR_ORG_NAME_EN_LV5", Name = "PR_ORG_NAME_EN_LV5" },
                new ConfigSAB { Id = "PR_ORG_NAME_OTHER_LV5", Name = "PR_ORG_NAME_OTHER_LV5" },
                new ConfigSAB { Id = "PR_ORG_NAME_LV6", Name = "PR_ORG_NAME_LV6" },
                new ConfigSAB { Id = "PR_ORG_NAME_EN_LV6", Name = "PR_ORG_NAME_EN_LV6" },
                new ConfigSAB { Id = "PR_ORG_NAME_OTHER_LV6", Name = "PR_ORG_NAME_OTHER_LV6" },
                new ConfigSAB { Id = "ORGANIZATION_NAME", Name = "ORGANIZATION_NAME" },
                new ConfigSAB { Id = "START_DATE_IS_OFFICIAL", Name = "START_DATE_IS_OFFICIAL" },
                new ConfigSAB { Id = "START_DATE_SABBATICAL", Name = "START_DATE_SABBATICAL" },
                new ConfigSAB { Id = "SABBATICAL_START", Name = "SABBATICAL_START" },
                new ConfigSAB { Id = "STR_START_DATE", Name = "STR_START_DATE" },
                new ConfigSAB { Id = "STR_END_DATE", Name = "STR_END_DATE" },
                new ConfigSAB { Id = "STR_LAST_UPDATE", Name = "STR_LAST_UPDATE" },
                new ConfigSAB { Id = "STR_COPY_DT_A1", Name = "STR_COPY_DT_A1" },
                new ConfigSAB { Id = "STR_COPY_DT_A2", Name = "STR_COPY_DT_A2" },
                new ConfigSAB { Id = "STR_COPY_DT_A3", Name = "STR_COPY_DT_A3" },
                new ConfigSAB { Id = "STR_COPY_DT_A4", Name = "STR_COPY_DT_A4" },
                new ConfigSAB { Id = "STR_COPY_DT_A5", Name = "STR_COPY_DT_A5" },
                new ConfigSAB { Id = "STR_DATE_COMPANY", Name = "STR_DATE_COMPANY" },
                new ConfigSAB { Id = "STR_DATE_GROUP_COMPANY", Name = "STR_DATE_GROUP_COMPANY" },
                new ConfigSAB { Id = "STR_EMPLOYEE_STATUS_DATE", Name = "STR_EMPLOYEE_STATUS_DATE" },
                new ConfigSAB { Id = "STR_START_DATE_IS_OFFICIAL", Name = "STR_START_DATE_IS_OFFICIAL" },
                new ConfigSAB { Id = "STR_START_DATE_SABBATICAL", Name = "STR_START_DATE_SABBATICAL" }

            };
            return await Task.FromResult(
                new AxMultiSelectResult<ConfigSAB>
                {
                    Data = Items,
                    Total = Items.Count
                }
            );
        }

        protected string numDayOff { get; set; } = string.Empty;
        protected string numDayOffRemain { get; set; } = string.Empty;
        private async Task OnClickSetDefault(MouseEventArgs e)
        {
            if(Config != null)
            {
                if(Session != null && !string.IsNullOrEmpty(Session?.MENU_ID))
                {
                    await Config.SyncDefault(Session.MENU_ID, new
                    {
                        is_employeeSubPrORG,
                        visibleControl,
                        columnSAB,
                        NUM_DAYOFF = numDayOff ?? string.Empty,
                        NUM_DAYOFF_REMAIN = numDayOffRemain ?? string.Empty
                    });
                }
            }
            if (ref_dialogDefault != null)
            {
               await ref_dialogDefault.Close();
            }
            
        }
        #endregion
        /// <summary>
        /// textdayReg: Mô tả số ngày hạn đăng ký từ thời điểm ngày nghỉ
        /// </summary>
        public string textdayReg { get; set; } = string.Empty;
        protected override string GridConfigToQuery(string menu) => new Dictionary<string, object>() {
            { "id", menu },
            { "gridlist", "HR_EMPLOYEE_LEAVE_ABOUT" }
        }.ToQueryString();
        protected override void GetSystemVars()
        {
            base.GetSystemVars();
            if (!systemValue.ContainsKey("NUM_DAY_LEAVE"))
            {
                decimal NUM_DAY_LEAVE = 0; // NUM_DAY_LEAVE: Số ngày đơn để tách quy trình duyệt
                if (systemVar?.list?.TryGetValue("NUM_DAY_LEAVE", out object? valueNumDay) ?? false)
                {
                    if (valueNumDay != null && decimal.TryParse(valueNumDay.ToString(), out decimal result))
                        NUM_DAY_LEAVE = result;
                }
                systemValue.Add("NUM_DAY_LEAVE", NUM_DAY_LEAVE);
            }
            if (!systemValue.ContainsKey("DAY_START_PERIOD_PR"))
            {
                decimal DAY_START_PERIOD_PR = 1; // DAY_START_PERIOD_PR: Ngày đầu kỳ công lương
                if (systemVar?.list?.TryGetValue("DAY_START_PERIOD_PR", out object? valuePeriod) ?? false)
                {
                    if (valuePeriod != null && int.TryParse(valuePeriod.ToString(), out int result))
                        DAY_START_PERIOD_PR = result;
                }
                systemValue.Add("DAY_START_PERIOD_PR", DAY_START_PERIOD_PR);
            }
            if (!systemValue.ContainsKey("HR_IS_LEAVE_REASON_SABBATICAL"))
            {
                string HR_IS_LEAVE_REASON_SABBATICAL = string.Empty; // HR_IS_LEAVE_REASON_SABBATICAL: Loại tính vào phép
                if (systemVar?.list?.TryGetValue("HR_IS_LEAVE_REASON_SABBATICAL", out object? valueReason) ?? false && valueReason != null)
                {
                    string[] ArrJson = valueReason.ToString()!.Split(':').Where(x => !string.IsNullOrEmpty(x)).Distinct().ToArray();
                    HR_IS_LEAVE_REASON_SABBATICAL = string.Join(",", ArrJson);
                }
                systemValue.Add("HR_IS_LEAVE_REASON_SABBATICAL", HR_IS_LEAVE_REASON_SABBATICAL);
            }
            int IS_AUTO_APPROVED_LEAVE = 0;  //Cho phép duyệt chế độ leave tự động Service
            if (!systemValue.ContainsKey("IS_AUTO_APPROVED_LEAVE")) 
            {
                if (systemVar?.list?.TryGetValue("IS_AUTO_APPROVED_LEAVE", out object? valueAutoApp) ?? false) 
                {
                    if (valueAutoApp != null && int.TryParse(valueAutoApp.ToString(), out int result))
                        IS_AUTO_APPROVED_LEAVE = result;
                }
                systemValue.Add("IS_AUTO_APPROVED_LEAVE", IS_AUTO_APPROVED_LEAVE);
            }
            int NUM_DAY_AUTO_APPROVED_LEAVE = 0; //Số ngày duyệt chế độ tự động
            if (!systemValue.ContainsKey("NUM_DAY_AUTO_APPROVED_LEAVE")) 
            {
                if (systemVar?.list?.TryGetValue("NUM_DAY_AUTO_APPROVED_LEAVE", out object? valueNumApp) ?? false)
                {
                    if (valueNumApp != null && int.TryParse(valueNumApp.ToString(), out int result))
                        NUM_DAY_AUTO_APPROVED_LEAVE = result;
                }
                systemValue.Add("NUM_DAY_AUTO_APPROVED_LEAVE", NUM_DAY_AUTO_APPROVED_LEAVE);
            }
            if (!systemValue.ContainsKey("isApprovedWithdraw"))
            {
                int isApprovedWithdraw = 0; //Cài đặt duyệt leave tự động và số ngày duyệt tự động trước so hiện tại > 0 => thì cho phép thu hồi ngày không nghỉ
                if (IS_AUTO_APPROVED_LEAVE == 1 && NUM_DAY_AUTO_APPROVED_LEAVE > 0)
                {
                    isApprovedWithdraw = 1;
                }
                systemValue.Add("isApprovedWithdraw", isApprovedWithdraw);
            }
            int dayReg = 0; //Số ngày hạn đăng ký từ thời điểm ngày nghỉ (có thể số âm, số dương)
            if (!systemValue.ContainsKey("LEAVE_ABOUT_DAY_REG"))
            {
                if (systemVar?.list?.TryGetValue("LEAVE_ABOUT_DAY_REG", out object? valueDayReg) ?? false)
                {
                    if (valueDayReg != null && int.TryParse(valueDayReg.ToString(), out int result))
                        dayReg = result;
                }
                systemValue.Add("LEAVE_ABOUT_DAY_REG", dayReg);
            }
            if (dayReg < 0)
            {
                textdayReg = "Đăng ký trước ít nhất " + Math.Abs(dayReg) + " ngày";
            }
            else if (dayReg > 0)
            {
                textdayReg = "Đăng ký sau nhiều nhất " + Math.Abs(dayReg) + " ngày sau ngày bắt đầu nghỉ";
            }
            if (!systemValue.ContainsKey("JOB_TRAN_ID"))
            {
                systemValue.Add("JOB_TRAN_ID", Share.Constants.Dm_Job_Tran.EMPLOYEE_LEAVE);
            }
            if (!systemValue.ContainsKey("TYPE_PLAN"))
            {
                systemValue.Add("TYPE_PLAN", 0);
            }

            //var a = Syncfusion.Blazor.Grids.GridGroupSettings;
            //var a = Syncfusion.Blazor.Grids.GridColumn; 
            
        }
        protected override SysObject CreateSysObject()
        {
            return new SysObject(
                endpoint: "api/Hr_Leave/SysObject",
                args: new object{},
                data: string.Empty
            );
        }
        //protected override void GetDefaultValue()
        //{
        //    if (defaultValue != null)
        //    {
        //        _default = JsonConvert.DeserializeObject<DefaultSetup>(defaultValue.ToString() ?? string.Empty) ?? new DefaultSetup();
        //    }
        //}
        //if (IJSRuntime != null)
        //{
        //    try
        //    {
        //        await IJSRuntime.InvokeVoidAsync("blazorScrollHelper.throttleScroll", typeof(Apply_leaves_day).Name, 300, "grid");
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine(ex.Message);
        //    }
        //}
        //protected virtual void InitModelContext()
        //{
        //    if (model == null) return;
        //    // 1. Khởi tạo các "vùng chứa" dữ liệu
        //    model.row = new RowContext<LeaveAboutModel>();
        //    //var rowState = (AxDynamicState)((RowContext<LeaveAboutModel>)model.row).State;
        //    rowState["EMPLOYEE_NAME"].Enabled = false;
        //    rowState["JOB_TRAN_STATUS_ID"].Enabled = false;
        //    //model.row = new LeaveAboutModel();
        //    //model.AboutState = new EnableAbout();
        //    model.filter = new ServerFilter();
        //    // Gán các mã động cho Filter (STATUS không cần khai báo trong ServerFilter)
        //    model.filter.STATUS = "DRAFT";
        //    // 2. Tạo EditContext sau khi model đã "đầy đủ phụ tùng"
        //    _ctx = new EditContext(model).InitializeAutoNotify((object)model);

        //}
        private ServerFilter? ref_filter;
        public ServerModel filter { get; set; } = default!;
        protected RowContext<LeaveAboutModel>? RowAbout;
        protected override async Task InitializedAsync()
        {
            if(defaultValue != null)
            {
                is_employeeSubPrORG = defaultValue.GetValue<bool>("is_employeeSubPrORG");
                visibleControl = defaultValue.GetValue<string>("visibleControl") ?? visibleControl;
                columnSAB = defaultValue.GetValue<string>("columnSAB");
                numDayOff = defaultValue.GetValue<string>("NUM_DAYOFF");
                numDayOffRemain = defaultValue.GetValue<string>("NUM_DAYOFF_REMAIN");
            }
            if (_ctx == null)
            {
                if (model == null) return;

                var serverFilter = new ServerModel(systemVar, tkey, true);
                serverFilter.SetPeriod(0);
                serverFilter["STATUS"] = "";

                // 1. Khởi tạo các "vùng chứa" dữ liệu
                model.row = new RowContext<LeaveAboutModel>();
                model.filter = serverFilter;
                /* Khóa ô nhập cho RowContext */
                rowState["EMPLOYEE_NAME"].Enabled = false;
                rowState["JOB_TRAN_STATUS_ID"].Enabled = false;

                //model.row = new LeaveAboutModel();
                //model.AboutState = new EnableAbout();
                //model.filter = new ServerModel(systemVar);
                //model.filter.SetPeriod(0);
                // Gán các mã động cho Filter (STATUS không cần khai báo trong ServerFilter)
                //model.filter.STATUS = "DRAFT";
                filter = model.filter as ServerModel ?? new ServerModel(systemVar, tkey, true);
                //filter.SetPeriod(0);
                //filter.STATUS = "DRAFT";
                //filter.Period = 0;

                // 2. Tạo EditContext sau khi model đã "đầy đủ phụ tùng"
                _ctx = new EditContext(model).InitializeAutoNotify((object)model);
            }
            await Task.CompletedTask;
        }
        //protected override void OnInitialized()
        //{
        //    if (!_isReady)
        //    {
        //        base.OnInitialized();
        //        // Khởi tạo model và EditContext
        //        if (_ctx == null)
        //        {
        //            InitModelContext();
        //        }
        //    }
        //}
        //public List<LeaveAboutModel> GridData { get; set; } = new ();
        //private GridReadEventArgs? currentReadArgs;
        //private int _gridTake = 0;
        //private int _gridTotal = 0;
        //private DebounceState _gridState = new DebounceState(TimeSpan.FromMilliseconds(500));
        //public string[] DefaultGroupColumns { get; set; } = new string[] { "LEAVE_REASON_NAME" };
        private void OnToolbarCustomClick()
        {
            Console.WriteLine("Custom Grid Toolbar tool clicked!");
        }
        //private int GetRowIndex(object item)
        //{
        //    // 3. Sửa: Ép kiểu an toàn sang kiểu cụ thể (Product)
        //    if (item is LeaveAboutModel typedItem)
        //    {
        //        // Tìm index của đối tượng Product trong danh sách Data
        //        var indexInTotalList = GridData.IndexOf(typedItem);

        //        if (indexInTotalList >= 0)
        //        {
        //            // Công thức tính STT có phân trang: (Page - 1) * PageSize + Index + 1
        //            //return (CurrentPage - 1) * PageSize + indexInTotalList + 1;
        //        }
        //    }
        //    return 0;
        //}


        //protected override async Task OnAfterRenderAsync(bool firstRender)
        //{
        //    await base.OnAfterRenderAsync(firstRender);
        //    if (firstRender)
        //    {
        //        if (GridRef != null && gridColumn != null)
        //        {
        //            // RecreateColumns() buộc Grid phải đọc lại cấu trúc cột trong <GridColumns>
        //            //await GridRef.RecreateColumns(); ;
        //            // Refresh() buộc Grid tải lại dữ liệu (chỉ cần nếu RecreateColumns không kích hoạt tải dữ liệu)
        //            await GridRef.Refresh();
        //        }
        //    }
        //}
        protected async Task OnSearchClick(ServerModel filterData)
        {
            if(ref_grid != null)
                await ref_grid.Read();
            if(popup2Ref != null)
               await popup2Ref.Close();
        }
        public async Task SetValueNumDay(/*LeaveAboutModel? row*/)
        {
            if(row != null)
            {
                Dictionary<string, object> keyValues = new Dictionary<string, object>()
                {
                    { "models", new List<LeaveAboutModel> { row.Adapt<LeaveAboutModel>() } },
                    { "localNetWork", "Web" },
                };
                var response = await Http.PostAsJsonAsync("api/Hr_Leave/SetValueNumDay", keyValues, true);
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<List<LeaveAboutModel>>(new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (result != null)
                    {
                        LeaveAboutModel rs = result[0];
                        _hasChanged = true;
                        row = rs;
                        _hasChanged = false;
                        //rs.Adapt(row);
                        //if (RowAbout != null)
                        //{
                        //    RowAbout.SetData(rs);
                        //}
                    }
                }
                else
                {
                    // 💡 1. Đảm bảo đọc nội dung lỗi từ API
                    var errorContent = await response.Content.ReadAsStringAsync();

                    // 💡 2. Cố gắng giải mã thành đối tượng lỗi tùy chỉnh (ví dụ: Ex)
                    Result? apiError = null;
                    try
                    {
                        // Giả sử API trả về đối tượng Ex khi có lỗi 4xx/5xx
                        apiError = System.Text.Json.JsonSerializer.Deserialize<Result>(errorContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    }
                    catch { /* Bỏ qua nếu không giải mã được */ }
                }
            }
        }

        #region AxGrid
        public LeaveAboutModel row
        {
            // Lấy Data từ trong RowContext
            get
            {
                if (RowAbout == null || !ReferenceEquals(RowAbout, model.row))
                {
                    RowAbout = model.row as RowContext<LeaveAboutModel>;
                }
                return RowAbout?.Data ?? 
                    new LeaveAboutModel() { LEAVE_REASON_ID = "TEST" };
            }
            set
            {
                if (RowAbout == null || !ReferenceEquals(RowAbout, model.row))
                {
                    RowAbout = model.row as RowContext<LeaveAboutModel> ?? new RowContext<LeaveAboutModel>();
                }
                if(RowAbout != null)
                {
                    RowAbout.SetData(value!, _hasChanged);
                    model.row = RowAbout;
                }
            }
        }
        public AxDynamicState rowState => (AxDynamicState)((RowContext<LeaveAboutModel>)model.row).State;
        private AxGrid<LeaveAboutModel>? ref_grid;
        private bool IsStart()
        {
            int NumDayAutoApproved = (systemVar?.list?.TryGetValue("NUM_DAY_AUTO_APPROVED_LEAVE", out object? valN) ?? false)
                         && valN != null
                         && valN is int num ? num : 0;

            if (NumDayAutoApproved != 0)
            {
                DateTime today = DateTime.Today;
                DateTime start = row?.RQ_DAY_START ?? DateTime.Today;
                double daysDiff = (start - today).TotalDays;
                return (daysDiff > NumDayAutoApproved);
            }
            return true;
        }
        // Đây là hàm mô phỏng việc gọi API để tải dữ liệu
        private async Task<AxGridRequest<LeaveAboutModel>> LoadAbout(AxGridRequest request)
        {
            int skip = (request.Page - 1) * request.PageSize;
            int take = request.PageSize;
            Dictionary<string, object> querydata = new Dictionary<string, object>()
            {
                { "IsManage", false },
                { "employee_id", Session?.EMPLOYEE_ID ?? string.Empty },
                { "Start", filter.FROM_DATE.ToString("yyyy-MM-dd") },
                { "End", filter.THRU_DATE.ToString("yyyy-MM-dd") },
                { "Status", filter["STATUS"] ?? string.Empty },
                { "Skip", skip },
                { "Take", take },
            };

            var response = await Http.GetAsync("api/Hr_Leave/GetAll" + querydata.ToQueryString(), true);
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<PageView<LeaveAboutModel>>(new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (result != null && result.Items != null)
                {
                    return new AxGridRequest<LeaveAboutModel>
                    {
                        Data = result.Items,
                        TotalCount = result.Total
                    };
                }
                else
                {
                    //args.Data = GridData;
                    //args.Total = 0;
                }
            }
            else
            {
                // 💡 1. Đảm bảo đọc nội dung lỗi từ API
                var errorContent = await response.Content.ReadAsStringAsync();

                // 💡 2. Cố gắng giải mã thành đối tượng lỗi tùy chỉnh (ví dụ: Ex)
                Result? apiError = null;
                try
                {
                    // Giả sử API trả về đối tượng Ex khi có lỗi 4xx/5xx
                    apiError = System.Text.Json.JsonSerializer.Deserialize<Result>(errorContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }
                catch { /* Bỏ qua nếu không giải mã được */ }
            }
            return new AxGridRequest<LeaveAboutModel>
            {
                Data = new List<LeaveAboutModel>(),
                TotalCount = 0
            };
        }
        private async Task OnGrid_AddRow(LeaveAboutModel item)
        {
            //row = item;
            //row.EMPLOYEE_ID = Session?.EMPLOYEE_ID;
            //row.EMPLOYEE_NAME = Session?.EMPLOYEE_NAME;
            //row.JOB_TRAN_STATUS_ID = "CHECK";
            try
            {
                Dictionary<string, object> keyValues = new Dictionary<string, object>()
                {
                    { "IsManage", false },
                    { "isAddNewTran", true },
                    { "employee_id", Session?.EMPLOYEE_ID ?? string.Empty },
                    { "employee_name", Session?.EMPLOYEE_NAME ?? string.Empty },
                    { "employee_id_reg", Session?.EMPLOYEE_ID ?? string.Empty },
                    { "pr_org_id", Session?.PR_ORGANIZATION_ID ?? string.Empty },
                    { "pr_org_name", Session?.PR_ORGANIZATION_NAME ?? string.Empty },
                    { "pos_id", Session?.POSITION_ID ?? string.Empty },
                    { "pos_name", Session?.POSITION_NAME ?? string.Empty },
                };
                var response = await Http.PostAsJsonAsync("api/Hr_Leave/NewRows", keyValues, true);
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<List<LeaveAboutModel>>(new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (result != null)
                    {
                        LeaveAboutModel rs = result[0];
                        rs.Adapt(item);
                    }
                }
                else
                {
                    // 💡 1. Đảm bảo đọc nội dung lỗi từ API
                    var errorContent = await response.Content.ReadAsStringAsync();

                    // 💡 2. Cố gắng giải mã thành đối tượng lỗi tùy chỉnh (ví dụ: Ex)
                    Result? apiError = null;
                    try
                    {
                        // Giả sử API trả về đối tượng Ex khi có lỗi 4xx/5xx
                        apiError = System.Text.Json.JsonSerializer.Deserialize<Result>(errorContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    }
                    catch { /* Bỏ qua nếu không giải mã được */ }
                }

                //if (ref_JTStatusID != null)
                //{
                //    await ref_JTStatusID.Read();
                //}
                //if (ref_LEAVE_REASON_ID != null)
                //{
                //    await ref_LEAVE_REASON_ID.Read();
                //}
                //if (ref_NEXT_EMPLOYEE_ID != null)
                //{
                //    await ref_NEXT_EMPLOYEE_ID.Read();
                //}

                //if (ref_Lot1 != null)
                //{
                //    await ref_Lot1.LoadInitData();
                //}
                //if (ref_Lot2 != null)
                //{
                //    await ref_Lot2.LoadInitData();
                //}
            }
            catch (Exception ex)
            {
                // Hiển thị thông báo lỗi lên UI cho người dùng thay vì để nó nổ Unhandled Exception
                Console.WriteLine($"Lỗi kết nối rồi đại ca ơi: {ex.Message}");
                // Có thể dùng một cái Dialog Service để báo lỗi ở đây
            }
            
        }
        private async Task OnGrid_EditRow(LeaveAboutModel item)
        {
            //row = item;
            //if (ref_JTStatusID != null)
            //{
            //    await ref_JTStatusID.LoadInitData();
            //}
            //if (ref_LEAVE_REASON_ID != null)
            //{
            //    await ref_LEAVE_REASON_ID.LoadInitData();
            //}
            //if (ref_NEXT_EMPLOYEE_ID != null)
            //{
            //    await ref_NEXT_EMPLOYEE_ID.RefreshData();
            //}


            //if (ref_Lot1 != null)
            //{
            //    await ref_Lot1.LoadInitData();
            //}
            //if (ref_Lot2 != null)
            //{
            //    await ref_Lot2.LoadInitData();
            //}
            //if (ref_EXCLUDE_WORKDAY_ID != null)
            //{
            //    await ref_EXCLUDE_WORKDAY_ID.LoadInitData();
            //}

            //StateHasChanged();
        }
        //private AxWindow? ref_dialogF9;
        private AxWindow? popup2Ref;
        private void onOpen_dlSearch()
        {
            popup2Ref?.Open();
            ref_filter?.SetEnabled();
        }
        private async Task OnClick_SearchGrid(MouseEventArgs e)
        {
            Console.WriteLine("Đã kích hoạt hàm xử lý click tùy chỉnh!");
            // Thực hiện logic riêng của bạn ở đây:
            // Ví dụ: Mở Modal hoặc chuyển hướng trang

            // Nếu bạn vẫn muốn gọi logic mặc định sau khi xử lý riêng, bạn có thể gọi:
            // await ParentGrid.DefaultHandleAddClick(); // Cần tham chiếu ParentGrid nếu muốn gọi
        }
        #endregion
        #region Loại bỏ ngày: EXCLUDE_WORKDAY_ID
        public record ExcludeWorkday
        {
            [JsonPropertyName("WORKDAY_ID")] 
            public string WORKDAY_ID { get; set; } = string.Empty;
            [JsonPropertyName("WORKDAY_NAME")] 
            public string WORKDAY_NAME { get; set; } = "";
        }

        private AxMultiSelect<ExcludeWorkday>? ref_EXCLUDE_WORKDAY_ID;
        public List<ExcludeWorkday> ListExcludeWorkday { get; set; } = new();

        // Hàm xử lý khi người dùng gõ tìm kiếm
        private async Task<AxMultiSelectResult<ExcludeWorkday>> OnReadExcludeWorkday(AxMultiSelectEventArgs args)
        {
            try
            {
                // 1. Tính toán phân trang
                int skip = (args.Page - 1) * args.PageSize;
                int take = args.PageSize;

                // 2. Tạo query parameters
                var queryData = new Dictionary<string, object>()
                {
                    { "values", args.Value ?? string.Empty },
                    { "Filter", args.Filter ?? "" },
                    //{ "Skip", skip },
                    //{ "Take", take }
                };

                // 3. Gọi API (Sử dụng hàm DictionaryToQueryString của bạn)
                var response = await Http.GetAsync("api/Dm_Hrm_Workday/GetDm_WorkDay" + queryData.ToQueryString());

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<PageView<ExcludeWorkday>>(
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (result != null)
                    {
                        return new AxMultiSelectResult<ExcludeWorkday>
                        {
                            Data = result.Items ?? new List<ExcludeWorkday>(),
                            SelectedItems = result.SelectedItems ?? new List<ExcludeWorkday>(),
                            Total = result.Total
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            return new AxMultiSelectResult<ExcludeWorkday>();
        }
        #endregion
        #region Mã chế độ: LEAVE_REASON_ID 
        private AxDropDownList<string, Dm_Hr_Leave_ReasonModel>? ref_LEAVE_REASON_ID;
        private async Task<AxDropDownResult<Dm_Hr_Leave_ReasonModel>> OnReadLeaveReason(AxDropDownReadEventArgs args)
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
            var response = await Http.GetAsync("api/Dm_Hr_Leave_Reason/Getlist" + queryData.ToQueryString(), true);
            if (response.IsSuccessStatusCode)
            {
                // 4. Đọc dữ liệu từ kết quả trả về (Dùng PageView như Grid)
                var result = await response.Content.ReadFromJsonAsync<PageView<Dm_Hr_Leave_ReasonModel>>(
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (result != null && result.Items != null)
                {
                    return new AxDropDownResult<Dm_Hr_Leave_ReasonModel>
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
            return new AxDropDownResult<Dm_Hr_Leave_ReasonModel>
            {
                Data = new List<Dm_Hr_Leave_ReasonModel>(),
                Total = 0
            };
        }
        private async Task OnLeaveReasonChanged(AxDropDownChangedEventArgs<string, Dm_Hr_Leave_ReasonModel> e)
        {
            if(row != null)
            {
                if (e.Item == null)
                {
                    row.LEAVE_REASON_NAME = string.Empty;
                }
                else
                {
                    row.LEAVE_REASON_NAME = e.Item.LEAVE_REASON_NAME;
                }
                rowState.BeginUpdate();
                if (ref_grid != null && ref_grid._lastAction == "Add")
                {
                    rowState["RQ_DAY_START"].Enabled = true;
                }
                else
                {
                    rowState["RQ_DAY_START"].Enabled = IsStart();
                    
                }
                rowState["RQ_END_START"].Enabled = true;
                if (row.LEAVE_REASON_ID == "" || row.LEAVE_REASON_ID == null || GetRequest<bool>("Is_Dx")) {
                    rowState["RQ_DAY_START"].Enabled = false;
                    rowState["RQ_END_START"].Enabled = false;
                }
                await rowState.EndUpdate();
                
                //if (_ctx != null)
                //{
                //    _ctx.NotifyObjectChanged((object)model.row.State);
                //}
                //row.RQ_NUM_DAY = 1;
                //row.ACP_NUM_DAY = 1;
                //row.LEAVE_HOUR = 8;
                
                await SetValueNumDay();

                /* Cập nhật tất cả các control */
                //await InvokeAsync(StateHasChanged);
                
            }
        }
        #endregion
        #region Mã trạng thái: JOB_TRAN_STATUS_ID
        public record JobStatus
        {
            [JsonPropertyName("JOB_TRAN_STATUS_ID")] public string JOB_TRAN_STATUS_ID { get; init; } = string.Empty; // init giúp dữ liệu không bị sửa sau khi tạo
            [JsonPropertyName("JOB_TRAN_STATUS_NAME")] public string JOB_TRAN_STATUS_NAME { get; init; } = string.Empty;
        }
        private AxDropDownList<string, JobStatus>? ref_JTStatusID;
        private async Task<AxDropDownResult<JobStatus>> OnReadStatus(AxDropDownReadEventArgs args)
        {
            // 1. Tính toán Skip và Take dựa trên trang hiện tại
            int skip = (args.Page - 1) * args.PageSize;
            int take = args.PageSize;

            // 2. Tạo Dictionary chứa tham số gửi lên API
            // Bổ sung thêm "Filter" để Server lọc theo tên trạng thái
            var queryData = new Dictionary<string, object>()
            {
                { "Filter", args.Filter ?? string.Empty },
                //{ "Skip", skip },
                //{ "Take", take }
            };

            // 3. Gọi API (Sử dụng DictionaryToQueryString giống hàm Grid của bạn)
            var response = await Http.GetAsync("api/Job_Tran_Status/GetAll" + queryData.ToQueryString(), true);
            if (response.IsSuccessStatusCode)
            {
                // 4. Đọc dữ liệu từ kết quả trả về (Dùng PageView như Grid)
                var result = await response.Content.ReadFromJsonAsync<PageView<JobStatus>>(
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (result != null && result.Items != null)
                {
                    return new AxDropDownResult<JobStatus>
                    {
                        Data = result.Items,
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
            return new AxDropDownResult<JobStatus>
            {
                Data = new List<JobStatus>(),
                Total = 0
            };
        }
        #endregion
        #region Tính cả ngày lễ: IS_HOLIDAY
        private async Task OnHolidayChanged(AxCheckBoxChangedEventArgs e)
        {
            if (row != null)
            {
                await SetValueNumDay();
            }
        }
        #endregion
        #region Buổi: LOT1
        public record Dm_From
        {
            [JsonPropertyName("ID")] public short? ID { get; set; }
            [JsonPropertyName("NAME")] public string NAME { get; set; } = string.Empty;
        }
        private AxDropDownList<short, Dm_From>? ref_Lot1;
        private async Task OnLOT1Changed(AxDropDownChangedEventArgs<short, Dm_From> e)
        {
            short? valMoi = e.Value; // Lấy giá trị mới từ trong bọc
            var itemCu = e.OldItem;  // Lấy dòng cũ từ trong bọc

            // Logic của bạn dùng valMoi thay vì val
            if (valMoi == 1) { }
            await Task.CompletedTask;
        }
        //private void OnLOT1Changed<T>(T val)
        //{
        //    row.LOT1 = (val?.ToString() == "1");
        //}
        private Task<AxDropDownResult<Dm_From>> OnReadFrom(AxDropDownReadEventArgs args)
        {
            AxDropDownResult<Dm_From>  result = new AxDropDownResult<Dm_From>
            {
                Data = new List<Dm_From>()
                {
                    new Dm_From() { ID = 0, NAME = "Sáng" },
                    new Dm_From() { ID = 1, NAME = "Chiều"  },
                },
                Total = 2
            };
            return Task.FromResult(result);
        }
        #endregion
        #region Buổi LOT2
        public record Dm_To
        {
            [JsonPropertyName("ID")] public short? ID { get; set; }
            [JsonPropertyName("NAME")] public string NAME { get; set; } = string.Empty;
        }
        private AxDropDownList<short, Dm_To>? ref_Lot2;
        private async Task OnLOT2Changed(AxDropDownChangedEventArgs<short, Dm_To> e)
        {
            short? valMoi = e.Value; // Lấy giá trị mới từ trong bọc
            var itemCu = e.OldItem;  // Lấy dòng cũ từ trong bọc

            // Logic của bạn dùng valMoi thay vì val
            if (valMoi == 1) { }
            await Task.CompletedTask;
        }
        private Task<AxDropDownResult<Dm_To>> OnReadTo(AxDropDownReadEventArgs args)
        {
            AxDropDownResult<Dm_To> result = new AxDropDownResult<Dm_To>
            {
                Data = new List<Dm_To>()
                {
                    new Dm_To() { ID = 0, NAME = "Chiều" },
                    new Dm_To() { ID = 1, NAME = "Sáng"  },
                },
                Total = 2
            };
            return Task.FromResult(result);
        }
        #endregion
        #region Người hỗ trợ: SUB_EMPLOYEE_ID
        public record EmployeeSub
        {
            [JsonPropertyName("EMPLOYEE_ID")] 
            public string? EMPLOYEE_ID { get; set; }
            [JsonPropertyName("EMPLOYEE_NAME")] 
            public string? EMPLOYEE_NAME { get; set; }
            [JsonPropertyName("EMPLOYEE_STATUS_ID")] 
            public string? EMPLOYEE_STATUS_ID { get; set; }
            [JsonPropertyName("EMPLOYEE_STATUS_NAME")] 
            public string? EMPLOYEE_STATUS_NAME { get; set; }
            [JsonPropertyName("PR_ORGANIZATION_ID")] 
            public string? PR_ORGANIZATION_ID { get; set; }
            [JsonPropertyName("PR_ORGANIZATION_ID_NOW")] 
            public string? PR_ORGANIZATION_ID_NOW { get; set; }
            [JsonPropertyName("PR_ORGANIZATION_NAME")] 
            public string? PR_ORGANIZATION_NAME { get; set; }
            [JsonPropertyName("POSITION_ID")] 
            public string? POSITION_ID { get; set; }
            [JsonPropertyName("POSITION_NAME")] 
            public string? POSITION_NAME { get; set; }
            [JsonPropertyName("INDEX_VIEW_RPT")] 
            public string? INDEX_VIEW_RPT { get; set; }
        }
        private async Task<AxMultiSelectResult<EmployeeSub>> OnReadEmployeeSub(AxMultiSelectEventArgs args)
        {
            bool is_employeeSubPrORG = defaultValue.TryGetValue("is_employeeSubPrORG", out object? v) && 
                (v is bool b ? b : v is string s && bool.TryParse(s, out var p) && p);
            string pr_org = (is_employeeSubPrORG) ? (Session?.PR_ORGANIZATION_ID ?? string.Empty) : string.Empty;
            // 1. Tính toán Skip và Take dựa trên trang hiện tại
            int skip = (args.Page - 1) * args.PageSize;
            int take = args.PageSize;

            // 2. Tạo Dictionary chứa tham số gửi lên API
            // Bổ sung thêm "Filter" để Server lọc theo tên trạng thái
            var queryData = new Dictionary<string, object>()
            {
                { "Filter", args.Filter ?? string.Empty },
                { "Skip", skip },
                { "Take", take },
                { "values", args.Value ?? string.Empty },
                //{ "idlist", args.Value },
                { "pr_org", "" },
                { "nviec_date", ((row != null && row.ACP_DAY_START.Year > 1) ? row.ACP_DAY_START : DateTime.Today) },
            };

            // 3. Gọi API (Sử dụng DictionaryToQueryString giống hàm Grid của bạn)
            var response = await Http.GetAsync("api/Hr_Employee_Info_View/GetEmployeeSub" + queryData.ToQueryString(), true);
            if (response.IsSuccessStatusCode)
            {
                // 4. Đọc dữ liệu từ kết quả trả về (Dùng PageView như Grid)
                var result = await response.Content.ReadFromJsonAsync<PageView<EmployeeSub>>(
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (result != null && result.Items != null)
                {
                    return new AxMultiSelectResult<EmployeeSub>
                    {
                        SelectedItems = result.SelectedItems!,
                        Data = result.Items,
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
            return new AxMultiSelectResult<EmployeeSub>
            {
                SelectedItems = new List<EmployeeSub>(),
                Data = new List<EmployeeSub>(),
                Total = 0
            };
        }
        #endregion
        #region Người duyệt kế tiếp: NEXT_EMPLOYEE_ID 
        private AxDropDownList<string, NextStepDto>? ref_NEXT_EMPLOYEE_ID;
        //public record NextEmployeeModel
        //{
        //    public string? EMPLOYEE_ID { get; set; } = string.Empty;
        //    public string? EMPLOYEE_NAME { get; set; } = string.Empty;
        //}
        private async Task<AxDropDownResult<NextStepDto>> OnReadNextEmployee(AxDropDownReadEventArgs args)
        {
            var queryData = new Dictionary<string, object>()
            {
                { "stepId", row.STEP_ID + 1 },
                { "frkeyStep", row.FR_KEY_STEP },
            };

            //3.Gọi API(Sử dụng DictionaryToQueryString giống hàm Grid của bạn)
            var response = await Http.GetAsync("api/JT_FrKey_Step/GetNextStep" + queryData.ToQueryString(), true);
            if (response.IsSuccessStatusCode)
            {
                // 4. Đọc dữ liệu từ kết quả trả về (Dùng PageView như Grid)
                var result = await response.Content.ReadFromJsonAsync<PageView<NextStepDto>>(
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (result != null && result.Items != null)
                {
                    return new AxDropDownResult<NextStepDto>
                    {
                        Data = result.Items,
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
            return new AxDropDownResult<NextStepDto>
            {
                Data = new List<NextStepDto>(),
                Total = 0
            };
        }
        #endregion
    }
    
}
