using FTSvn.Data.Entities.Hrm.Hr;
using FTSvn.Data.Entities.Hrm.PR;
using Main;
using Main.Dtos;
using Share.Constants;
using Share.Hrm.PR;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;
using static FTSvn.Data.Repositories.Hrm.Hr.Hr_Employee_Info_ViewRepository;

namespace FTSvn.Data.Repositories.Hrm.PR
{
    public interface IPr_Employee_Salary_NewRepository : IRepository<Pr_Employee_Salary_New>
    {
        string TK_TYPE { get; }
        string SA_NEW { get; }
        string SA_LOCK { get; }
        string HR_INFO { get; }
        Task<List<PayslipModel>> GetPaylipsYearAsync(int Year, string EmployeeId, string? TkType);
    }

    public class Pr_Employee_Salary_NewRepository: Repository<Pr_Employee_Salary_New>, IPr_Employee_Salary_NewRepository
    {
        public string TK_TYPE => Aliases.TK_TYPE;
        public string SA_NEW => Aliases.SA_NEW;
        public string SA_LOCK => Aliases.SA_LOCK;
        public string HR_INFO => Aliases.HR_INFO;
        public Pr_Employee_Salary_NewRepository(FTSMain FtsMain) : base(FtsMain) { }

        /// <summary>
        /// GetPaylipsYearAsync: Lấy bảng lương cho cá nhân View theo năm
        /// </summary>
        /// <param name="Year"></param>
        /// <param name="EmployeeId"></param>
        /// <param name="TkType"></param>
        /// <returns></returns>
        public async Task<List<PayslipModel>> GetPaylipsYearAsync(int Year, string EmployeeId, string? TkType)
        {
            List<PayslipModel> Paylips = new();
            string sql = $@"
                WITH TBL_MONTH AS
                (
                    SELECT * FROM dbo.FUNCGetListDayMonth(@YEAR)
                )
                Select {SA_NEW}.*, {HR_INFO}.EMPLOYEE_NAME, {TK_TYPE}.TIMEKEEPING_TYPE_ID, {TK_TYPE}.TIMEKEEPING_TYPE_NAME, {SA_LOCK}.IS_VIEW_LOCK,
                    @YEAR AS YEAR_VIEW, TBL_MONTH.INT_MONTH AS MONTH_VIEW, '' AS FILE_NAME, '' AS FILE_PATH, CAST(0 AS BIT) AS FILE_EXISTS
                FROM
                (
	                SELECT PR_KEY, EMPLOYEE_ID, DAY_START, DAY_END, TIMEKEEPING_TYPE, 
		                ('FRMPR_EMPLOYEE_SALARY_NEW_' + CONVERT(VARCHAR(10), DAY_START, 12) + '_' + CONVERT(VARCHAR(10), DAY_END, 12) + '_' + TIMEKEEPING_TYPE) AS SA_LOCK_REF
	                FROM PR_EMPLOYEE_SALARY_NEW {SA_NEW}
	                WHERE EMPLOYEE_ID = @EMPLOYEE_ID
                        AND DAY_START IN (SELECT DAY_START FROM TBL_MONTH)
		                {(string.IsNullOrWhiteSpace(TkType) ? "" : "AND TIMEKEEPING_TYPE IN (SELECT DataStr from FUNCSplitToTable(@TIMEKEEPING_TYPE))")}
		                AND ACTIVE = 1
		                AND IS_TOTAL = 1
                ) {SA_NEW}
                INNER JOIN HR_EMPLOYEE_INFO {HR_INFO} ON {HR_INFO}.EMPLOYEE_ID = {SA_NEW}.EMPLOYEE_ID
                INNER JOIN PR_TIMEKEEPING_TYPE {TK_TYPE} ON {SA_NEW}.TIMEKEEPING_TYPE = {TK_TYPE}.TIMEKEEPING_TYPE_ID
                INNER JOIN PR_EMPLOYEE_SALARY_LOCK as {SA_LOCK} ON {SA_NEW}.SA_LOCK_REF = {SA_LOCK}.FORM_NAME AND {SA_LOCK}.IS_LOCK = 1
                INNER JOIN TBL_MONTH ON TBL_MONTH.DAY_START = {SA_NEW}.DAY_START
            ";

            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "YEAR", DbType.Int32, Year);
            _ftsMain.DbMain.AddParameter(cmd, "EMPLOYEE_ID", DbType.String, EmployeeId);
            _ftsMain.DbMain.AddParameter(cmd, "TIMEKEEPING_TYPE", DbType.String, TkType ?? string.Empty);
            Paylips = await _ftsMain.DbMain.LoadEntitiesAsync<PayslipModel>(cmd);

            return Paylips;
        }
    }
}
