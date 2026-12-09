using FTSvn.Data.Entities.Hrm.Leave;
using FTSvn.Data.Entities.JobTran;
using FTSvn.Data.Repositories.JobTran;
using Main;
using Main.Dtos;
using Main.Extensions;
using Main.Systems;
using Main.Utilities;
using Microsoft.Data.SqlClient;
using Share.Constants;
using Share.Hrm.DM;
using Share.Hrm.Leave;
using Share.JobTran;
using Share.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using static FTSvn.Data.Repositories.JobTran.Job_Tran_StepRepository;

namespace FTSvn.Data.Repositories.Hrm.Leave
{
    
    public class Hr_Employee_Leave_AboutRepository : Repository<Hr_Employee_Leave_About>, IHr_Employee_Leave_AboutRepository
    {
        private string mStatus_defaul = string.Empty;
        public Hr_Employee_Leave_AboutRepository(FTSMain FtsMain) : base(FtsMain) {}
        private string GetSqlTotalNum()
        {

            /* Do yêu cầu Phương đã chốt với ASCEND 14/12/2023 - cảnh báo tổng số ngày chế độ theo tháng và vẫn cho lưu.
             * Do ko thể cắt đúng ngày thực tế lên chỉ lấy tương đối, lấy theo tháng của ngày bắt đầu
             */
            string script = @"OUTER APPLY ( SELECT 0.0 AS NUM_TOTAL_MOTH ) TBL_ABOUT ";
            int isnotify = (_ftsMain.systemVar.list.TryGetValue("IS_NOTIFY_QUANTITY_DAY_MONTH", out object? is_notify) && is_notify is int value_isnotify)
                    ? value_isnotify
                    : 0;
            if (isnotify == 1)
            {
                script = $@"
                    OUTER APPLY (
	                    Select TOP 1 SUM(ACP_NUM_DAY) AS NUM_TOTAL_MOTH FROM HR_EMPLOYEE_LEAVE_ABOUT SUM_ABOUT 
	                    WHERE SUM_ABOUT.EMPLOYEE_ID = {TableName}.EMPLOYEE_ID 
		                    AND SUM_ABOUT.LEAVE_REASON_ID = {TableName}.LEAVE_REASON_ID 
		                    AND SUM_ABOUT.ACP_DAY_START >= DATEFROMPARTS(YEAR({TableName}.ACP_DAY_START),MONTH({TableName}.ACP_DAY_START),1) 
		                    AND SUM_ABOUT.ACP_DAY_START <= EOMONTH({TableName}.ACP_DAY_START)
                    ) TBL_ABOUT
                ";
            }
            return script;
        }
        protected override Task<(string sqlClause, DbCommand cmd)> GetConditions(Dictionary<string, object>? parameters)
        {
            string wheresql = string.Empty;
            DbCommand cmd = _ftsMain.DbMain.CreateCommand("");
            if (parameters != null && parameters.Count > 0)
            {
                int Skip = (parameters.TryGetValue("Skip", out object? skip) && skip is int valueskip)
                    ? valueskip
                    : 0;
                int Take = (parameters.TryGetValue("Take", out object? take) && take is int valuetake)
                    ? valuetake
                    : 0;
                string Employee_Id = (parameters.TryGetValue("Employee_Id", out object? emp_id) && emp_id != null)
                    ? emp_id.ToString()! 
                    : string.Empty;
                string Step_Employee_Id = (parameters.TryGetValue("Step_Employee_Id", out object? step_emp_id) && step_emp_id != null)
                    ? step_emp_id.ToString()!
                    : string.Empty;
                string ScriptStepNow = string.IsNullOrEmpty(Step_Employee_Id) ? string.Empty : $@" AND STEP_EMPLOYEE_ID = @STEP_EMPLOYEE_ID ";
                string idlist = (parameters.TryGetValue("idlist", out object? prkey_list) && prkey_list != null)
                    ? prkey_list.ToString()!
                    : string.Empty;
                bool IsManage = (parameters.TryGetValue("IsManage", out object? is_manage) && is_manage is bool valueis_manage)
                    ? valueis_manage
                    : false;
                bool diff_cancel = (parameters.TryGetValue("diff_cancel", out object? diff_can) && diff_can is bool valuediff_can)
                    ? valuediff_can
                    : false;
                bool diff_approved = (parameters.TryGetValue("diff_approved", out object? diff_app) && diff_app is bool valuediff_app)
                    ? valuediff_app
                    : false;
                string Status = (parameters.TryGetValue("Status", out object? status) && status != null)
                    ? status.ToString()!
                    : string.Empty;
                string Pr_Org_Id = (parameters.TryGetValue("Pr_Org_Id", out object? pr_org_id) && pr_org_id != null)
                    ? pr_org_id.ToString()!
                    : string.Empty;
                int IsShowByStep = (parameters.TryGetValue("IsShowByStep", out object? is_show_by_step) && is_show_by_step is int value_is_show_by_step)
                    ? value_is_show_by_step
                    : 0;
                int IsNotShowByStep = (parameters.TryGetValue("IsNotShowByStep", out object? is_not_show_by_step) && is_not_show_by_step is int value_is_not_show_by_step)
                    ? value_is_not_show_by_step
                    : 0;
                string Datefilter = (parameters.TryGetValue("Datefilter", out object? datefilter) && datefilter != null)
                    ? datefilter.ToString()!
                    : "ACP_DAY_START";
                DateTime Start = (parameters.TryGetValue("Start", out object? start) && start is DateTime valuestart) 
                    ? valuestart 
                    : DateTime.MinValue;
                DateTime End = (parameters.TryGetValue("End", out object? end) && end is DateTime valueend) 
                    ? valueend 
                    : DateTime.MinValue;

                wheresql += $@"
                    {this.GetSqlIdList(idlist)}
                    LEFT JOIN JOB_TRAN_FRKEY_STEP EMP_STEP ON {TableName}.FR_KEY_STEP = EMP_STEP.FR_KEY_STEP AND EMP_STEP.JOB_TRAN_ID = {TableName}.JOB_TRAN_ID
                    OUTER APPLY (
                            select '[' + STRING_AGG('{{""STEP_ID"":' + CONVERT(nvarchar(3),STEP_ID) + ',""STEP_EMPLOYEE_ID"":""' + STEP_EMPLOYEE_ID + '"",""JOB_TRAN_STATUS_ID"":""' + JOB_TRAN_STATUS_ID + '""}}', ',') + ']' AS STEP_NOW from OPENJSON(LIST_STEP) WITH (
                                STEP_ID int '$.STEP_ID',
                                STEP_EMPLOYEE_ID NVARCHAR(20) '$.STEP_EMPLOYEE_ID',
                                JOB_TRAN_STATUS_ID NVARCHAR(20) '$.JOB_TRAN_STATUS_ID',
                                IS_OVER_STEP NVARCHAR(20) '$.IS_OVER_STEP'
                            ) AS element 
                            where 
                                {TableName}.JOB_TRAN_STATUS_ID != 'REJECT' AND 
                                ((element.IS_OVER_STEP = 0 AND element.STEP_ID = {TableName}.STEP_ID + 1)
                                OR
				                element.IS_OVER_STEP = 1 AND element.STEP_ID > {TableName}.STEP_ID ) 
                                {ScriptStepNow}
                        ) ACCEPT_NOW
                    WHERE {TableName}.EMPLOYEE_ID != ''
                ";
                if (!string.IsNullOrEmpty(Employee_Id))
                {
                    wheresql += $@" AND {TableName}.EMPLOYEE_ID = @EMPLOYEE_ID ";
                }
                if (string.IsNullOrEmpty(idlist))
                {
                    if (IsManage)
                    {
                        wheresql += $@" AND {TableName}.JOB_TRAN_STATUS_ID != '{Job_Tran_Status_Const.WITHDRAW}' AND {TableName}.JOB_TRAN_STATUS_ID != '{Job_Tran_Status_Const.DRAFT}' ";
                        if (diff_cancel)
                        {
                            wheresql += $@" AND {TableName}.JOB_TRAN_STATUS_ID != '{Job_Tran_Status_Const.CANCEL}' ";
                        }
                        if (diff_approved)
                        {
                            wheresql += $@" AND {TableName}.JOB_TRAN_STATUS_ID != '{Job_Tran_Status_Const.APPROVED}' ";
                        }
                    }
                    if (!string.IsNullOrEmpty(Status))
                    {
                        wheresql += $@" AND {TableName}.JOB_TRAN_STATUS_ID IN (SELECT DataStr from FUNCSplitToTable(@JOB_TRAN_STATUS_ID)) ";
                    }
                    if (!string.IsNullOrEmpty(Step_Employee_Id))
                    {
                        wheresql += $@"  
                            AND 
                            (
                                (',' + EMP_STEP.LIST_VIEW + ',') LIKE @LIKE_STEP_EMPLOYEE_ID
                                OR 
                                {TableName}.EMPLOYEE_ID_CHECK = @STEP_EMPLOYEE_ID
                                OR
                                {TableName}.EMPLOYEE_ID_APPROVED = @STEP_EMPLOYEE_ID
                                OR
                                {TableName}.STEP_EMPLOYEE_ID = @STEP_EMPLOYEE_ID
                            )
                        ";
                        if (IsManage && IsShowByStep == 1)
                        {
                            wheresql += $@" AND ACCEPT_NOW.STEP_NOW LIKE @LIKE_STEP_NOW ";
                        }
                        else
                        {
                            if (IsNotShowByStep == 1)
                            {
                                wheresql += $@"AND ACCEPT_NOW.STEP_NOW IS NULL ";
                            }
                        }
                    }

                    if (Start != new DateTime(0001, 1, 1) && End != new DateTime(0001, 1, 1))
                    {
                        wheresql += $@" AND ({TableName}.{Datefilter} >= @DAY_START AND {TableName}.{Datefilter} <= @END_START) ";
                    } 
                    //if (!string.IsNullOrEmpty(this.Group_Position_Id))
                    //{
                    //    sql += $@" AND INFO.GROUP_POSITION_ID = '{this.Group_Position_Id}' ";
                    //}
                    if (!string.IsNullOrEmpty(Pr_Org_Id))
                    {
                        wheresql += $@" AND {TableName}.PR_ORGANIZATION_ID = @PR_ORGANIZATION_ID ";
                    }
                    //if (!string.IsNullOrEmpty(Organization_Id_Search))
                    //{
                    //    // Tìm kiếm theo đơn vị
                    //    sql += $@" AND INFO.ORGANIZATION_ID = {FTSMain.BuildParameterName("ORGANIZATION_ID")} ";
                    //}
                    //if (!string.IsNullOrEmpty(Position_Id_Search))
                    //{
                    //    // Tìm kiếm theo chức vụ
                    //    sql += $@" AND {TableName}.POSITION_ID = {FTSMain.BuildParameterName("POSITION_ID")} ";
                    //}
                }
                _ftsMain.DbMain.AddParameter(cmd, "EMPLOYEE_ID", DbType.String, Employee_Id);
                _ftsMain.DbMain.AddParameter(cmd, "PR_KEY_STR", DbType.String, idlist);
                _ftsMain.DbMain.AddParameter(cmd, "LIKE_STEP_EMPLOYEE_ID", DbType.String, "%," + Step_Employee_Id + ",%");
                _ftsMain.DbMain.AddParameter(cmd, "LIKE_STEP_NOW", DbType.String, $@"%""STEP_EMPLOYEE_ID"":""{Step_Employee_Id}""%");
                _ftsMain.DbMain.AddParameter(cmd, "NOT_LIKE_STEP_NOW", DbType.String, $@"%""STEP_EMPLOYEE_ID"":""{Step_Employee_Id}""%");
                _ftsMain.DbMain.AddParameter(cmd, "DAY_START", DbType.String, Start);
                _ftsMain.DbMain.AddParameter(cmd, "END_START", DbType.String, End);
                _ftsMain.DbMain.AddParameter(cmd, "JOB_TRAN_STATUS_ID", DbType.String, Status);
                _ftsMain.DbMain.AddParameter(cmd, "PR_ORGANIZATION_ID", DbType.String, Pr_Org_Id);
                //_ftsMain.AddParameter(cmd, "ORGANIZATION_ID", DbType.String, Organization_Id_Search);
                //_ftsMain.AddParameter(cmd, "POSITION_ID", DbType.String, Position_Id_Search);
                _ftsMain.DbMain.AddParameter(cmd, "SKIP", DbType.Int32, Skip);
                _ftsMain.DbMain.AddParameter(cmd, "TAKE", DbType.Int32, Take);
            }
            return Task.FromResult((wheresql, cmd));
        }
        public override async Task<int> GetTotaltAsync(Dictionary<string, object>? parameters = null)
        {
            try
            {
                int count = 0;
                if (string.IsNullOrEmpty(TableName))
                {
                    throw new Exception("TableName is not defined.");
                }
                var getCommand = await GetConditions(parameters);
                string countSql = $"SELECT COUNT(*) FROM {TableName} {getCommand.sqlClause}";
                DbCommand cmd = getCommand.cmd;
                cmd.CommandText = countSql;
                object? value = await _ftsMain.DbMain.ExecuteScalarAsync(cmd);
                if (value != DBNull.Value && value != null)
                {
                    int.TryParse(value.ToString(), out count);
                }
                return count;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<PageView<LeaveAboutModel>> GetDataByUserAsync(GridRequest request)
        {
            try
            {
                List<LeaveAboutModel> entities = new();
                if (string.IsNullOrEmpty(TableName))
                {
                    throw new Exception("TableName is not defined.");
                }
                request.Table = TableName;
                SqlDbCommand getCommand = await request.Where<LeaveAboutModel>(_ftsMain, (sqlCommand) => {
                    string idlist = request.Param.GetValue<string>("idlist", string.Empty);
                    string employee_id = request.Param.GetValue<string>("employee_id", string.Empty);
                    string employee_id_reg = request.Param.GetValue<string>("employee_id_reg", string.Empty);
                    string step_employee_id = request.Param.GetValue<string>("step_employee_id", string.Empty);
                    string apply_type = request.Param.GetValue<string>("apply_type", string.Empty);

                    string wheresql = $@"
                        {this.GetSqlIdList(idlist)}
                        LEFT JOIN JOB_TRAN_FRKEY_STEP {Aliases.FrStep} ON {TableName}.FR_KEY_STEP = {Aliases.FrStep}.FR_KEY_STEP
                        OUTER APPLY (
                                select '[' + STRING_AGG('{{""STEP_ID"":' + CONVERT(nvarchar(3),STEP_ID) + ',""STEP_EMPLOYEE_ID"":""' + STEP_EMPLOYEE_ID + '"",""JOB_TRAN_STATUS_ID"":""' + JOB_TRAN_STATUS_ID + '""}}', ',') + ']' AS STEP_NOW from OPENJSON(LIST_STEP) WITH (
                                    STEP_ID int '$.STEP_ID',
                                    STEP_EMPLOYEE_ID NVARCHAR(20) '$.STEP_EMPLOYEE_ID',
                                    JOB_TRAN_STATUS_ID NVARCHAR(20) '$.JOB_TRAN_STATUS_ID',
                                    IS_OVER_STEP bit '$.IS_OVER_STEP'
                                ) AS element 
                                where 
                                    {TableName}.JOB_TRAN_STATUS_ID != 'REJECT' AND 
                                    (
                                        (element.IS_OVER_STEP = 0 AND element.STEP_ID = {TableName}.STEP_ID + 1)
                                        OR
				                        element.IS_OVER_STEP = 1 AND element.STEP_ID > {TableName}.STEP_ID 
                                    ) 
                                    AND STEP_EMPLOYEE_ID = @STEP_EMPLOYEE_ID
                            ) ACCEPT_NOW
                        {request.BuildFilters<LeaveAboutModel>(_ftsMain, sqlCommand.cmd, FilterWhere.WhereAll)}
                    ";
                    if (!string.IsNullOrWhiteSpace(employee_id))
                    {
                        wheresql += $@" AND {TableName}.EMPLOYEE_ID = @EMPLOYEE_ID ";
                    }
                    if (!string.IsNullOrWhiteSpace(employee_id_reg))
                    {
                        wheresql += $@" AND {TableName}.EMPLOYEE_ID_REG = @EMPLOYEE_ID_REG ";
                    }
                    if (!string.IsNullOrWhiteSpace(apply_type))
                    {
                        string checkStepEmployeeId = $@" 
                                    AND 
                                    (
                                        (',' + {Aliases.FrStep}.LIST_VIEW + ',') LIKE @LIKE_STEP_EMPLOYEE_ID
                                        OR 
                                        {this.TableName}.EMPLOYEE_ID_CHECK = @STEP_EMPLOYEE_ID
                                        OR
                                        {this.TableName}.EMPLOYEE_ID_APPROVED = @STEP_EMPLOYEE_ID
                                        OR
                                        {this.TableName}.STEP_EMPLOYEE_ID = @STEP_EMPLOYEE_ID
                                    )
                                ";
                        string checkStatus = $@" AND {TableName}.JOB_TRAN_STATUS_ID != '{Job_Tran_Status_Const.WITHDRAW}' AND {TableName}.JOB_TRAN_STATUS_ID != '{Job_Tran_Status_Const.DRAFT}' ";
                        switch (apply_type)
                        {
                            case ApplyType.All:
                                wheresql += checkStatus;
                                wheresql += checkStepEmployeeId;
                                break;
                            case ApplyType.Pending:
                                wheresql += checkStatus;
                                wheresql += $@" AND {TableName}.JOB_TRAN_STATUS_ID != '{Job_Tran_Status_Const.CANCEL}' AND {TableName}.JOB_TRAN_STATUS_ID != '{Job_Tran_Status_Const.APPROVED}' ";
                                wheresql += $@" AND ACCEPT_NOW.STEP_NOW LIKE @LIKE_STEP_NOW ";
                                break;
                            case ApplyType.Unfinished:
                                wheresql += checkStatus;
                                wheresql += $@" AND {TableName}.JOB_TRAN_STATUS_ID != '{Job_Tran_Status_Const.CANCEL}' AND {TableName}.JOB_TRAN_STATUS_ID != '{Job_Tran_Status_Const.APPROVED}' ";
                                wheresql += $@" AND ACCEPT_NOW.STEP_NOW IS NULL";
                                wheresql += checkStepEmployeeId;
                                break;
                            case ApplyType.Finished:
                                wheresql += $@" AND {TableName}.JOB_TRAN_STATUS_ID IN ('{Job_Tran_Status_Const.APPROVED}','{Job_Tran_Status_Const.CANCEL}')";
                                wheresql += checkStepEmployeeId;
                                break;
                            default:
                                throw new Exception("ApplyType is not defined.");
                        }
                    }

                    sqlCommand.sqlClause = wheresql;
                    _ftsMain.DbMain.AddParameter(sqlCommand.cmd, "EMPLOYEE_ID", DbType.String, employee_id);
                    _ftsMain.DbMain.AddParameter(sqlCommand.cmd, "EMPLOYEE_ID_REG", DbType.String, employee_id_reg);
                    _ftsMain.DbMain.AddParameter(sqlCommand.cmd, "STEP_EMPLOYEE_ID", DbType.String, step_employee_id);
                    _ftsMain.DbMain.AddParameter(sqlCommand.cmd, "LIKE_STEP_EMPLOYEE_ID", DbType.String, "%," + step_employee_id + ",%");
                    _ftsMain.DbMain.AddParameter(sqlCommand.cmd, "LIKE_STEP_NOW", DbType.String, $@"%""STEP_EMPLOYEE_ID"":""{step_employee_id}""%");
                });

                int TotalRecord = await request.CountAsync<LeaveAboutModel>(_ftsMain, getCommand);
                var Items = await request.PagingAsync<LeaveAboutModel>(_ftsMain, getCommand, pageCommand => {
                    string sql = $@"
                        select  {this.TableName}.*, 
                                {Aliases.DmHrLR}.LEAVE_REASON_NAME,
	                            {Aliases.HrInfo}.EMPLOYEE_NAME as EMPLOYEE_NAME,
                                {Aliases.HrInfo}.EMPLOYEE_NAME_OTHER as EMPLOYEE_NAME_OTHER,
                                {Aliases.DmPos}.POSITION_NAME,
						        {Aliases.DmPos}.POSITION_NAME_OTHER,
                                {Aliases.HrOrg}.PR_ORGANIZATION_NAME,
                                {Aliases.HrOrg}.PR_ORGANIZATION_NAME_EN,
                                {Aliases.HrOrg}.PR_ORGANIZATION_NAME_OTHER,
	                            {Aliases.HrApprover}.EMPLOYEE_NAME as EMPLOYEE_ID_APPROVED_NAME,
                                COALESCE({Aliases.HrStep}.EMPLOYEE_NAME, '') AS STEP_EMPLOYEE_NAME,
                                COALESCE({Aliases.HrNext}.EMPLOYEE_NAME, '') AS NEXT_EMPLOYEE_NAME,
	                            {Aliases.JtStatus}.JOB_TRAN_STATUS_NAME,
                                COALESCE(ATTACH_CHECK.HAS_DATA, 0) AS IS_ATTACH,
                                {Aliases.FrStep}.LIST_VIEW, 
                                {Aliases.FrStep}.LIST_STEP, 
                                ACCEPT_NOW.STEP_NOW,
                                '' as BUTTON
	                    from {this.TableName}
                        LEFT JOIN DM_HR_LEAVE_REASON {Aliases.DmHrLR} ON {TableName}.LEAVE_REASON_ID = {Aliases.DmHrLR}.LEAVE_REASON_ID 
	                    left join HR_EMPLOYEE_INFO {Aliases.HrInfo} ON  {this.TableName}.EMPLOYEE_ID = {Aliases.HrInfo}.EMPLOYEE_ID
	                    left join HR_EMPLOYEE_INFO {Aliases.HrApprover} ON  {this.TableName}.EMPLOYEE_ID_APPROVED = {Aliases.HrApprover}.EMPLOYEE_ID
                        left join HR_EMPLOYEE_INFO {Aliases.HrStep} ON  {this.TableName}.STEP_EMPLOYEE_ID = {Aliases.HrStep}.EMPLOYEE_ID
                        left join HR_EMPLOYEE_INFO {Aliases.HrNext} ON  {this.TableName}.NEXT_EMPLOYEE_ID = {Aliases.HrNext}.EMPLOYEE_ID
	                    left join UView_PrHrOrganizationParent {Aliases.HrOrg} on  {this.TableName}.PR_ORGANIZATION_ID = {Aliases.HrOrg}.PR_ORGANIZATION_ID
	                    left join DM_POSITION {Aliases.DmPos} ON  {this.TableName}.POSITION_ID = {Aliases.DmPos}.POSITION_ID
	                    left join JOB_TRAN_STATUS {Aliases.JtStatus} ON {this.TableName}.JOB_TRAN_STATUS_ID = {Aliases.JtStatus}.JOB_TRAN_STATUS_ID
                        OUTER APPLY (
                            SELECT TOP 1 1 AS HAS_DATA FROM JOB_TRAN_FILE_ATTACH {Aliases.JtFA}
                            WHERE {Aliases.JtFA}.FR_KEY_REFERENCE = CONVERT(nvarchar(50), {this.TableName}.PR_KEY) AND {Aliases.JtFA}.JOB_TRAN_ID = {this.TableName}.JOB_TRAN_ID
                        ) ATTACH_CHECK
                        {pageCommand.sqlClause}
                        {request.BuildOrderAndPage<LeaveAboutModel>()}
                    ";
                    pageCommand.cmd.CommandText = sql;
                });
                return new PageView<LeaveAboutModel>
                {
                    Total = TotalRecord,
                    Items = Items
                };
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<List<LeaveAboutModel>> GetDataApprovalAsync(string[] ids)
        {
            try
            {
                List<LeaveAboutModel> entities = new();
                if (string.IsNullOrEmpty(TableName))
                {
                    throw new Exception("TableName is not defined.");
                }
                string idlist = ids.ToUniqueString();
                string sql = $@" 
                    select  {this.TableName}.*, 
                            {Aliases.DmHrLR}.LEAVE_REASON_NAME,
	                        {Aliases.HrInfo}.EMPLOYEE_NAME as EMPLOYEE_NAME,
                            {Aliases.HrInfo}.EMPLOYEE_NAME_OTHER as EMPLOYEE_NAME_OTHER,
                            {Aliases.DmPos}.POSITION_NAME,
						    {Aliases.DmPos}.POSITION_NAME_OTHER,
                            {Aliases.HrOrg}.PR_ORGANIZATION_NAME,
                            {Aliases.HrOrg}.PR_ORGANIZATION_NAME_OTHER,
	                        {Aliases.HrApprover}.EMPLOYEE_NAME as EMPLOYEE_ID_APPROVED_NAME,
                            COALESCE({Aliases.HrStep}.EMPLOYEE_NAME, '') AS STEP_EMPLOYEE_NAME,
                            COALESCE({Aliases.HrNext}.EMPLOYEE_NAME, '') AS NEXT_EMPLOYEE_NAME,
	                        {Aliases.JtStatus}.JOB_TRAN_STATUS_NAME,
                            {Aliases.FrStep}.LIST_VIEW, 
                            {Aliases.FrStep}.LIST_STEP, 
                            ACCEPT_NOW.STEP_NOW,
                            '' as BUTTON
	                from {this.TableName}
                    inner join dbo.FUNCSplitToTable(@PR_KEY_STR) pr_key_str on {TableName}.{IdField} = pr_key_str.DataStr
                    left join DM_HR_LEAVE_REASON {Aliases.DmHrLR} ON {TableName}.LEAVE_REASON_ID = {Aliases.DmHrLR}.LEAVE_REASON_ID 
	                left join HR_EMPLOYEE_INFO {Aliases.HrInfo} ON  {this.TableName}.EMPLOYEE_ID = {Aliases.HrInfo}.EMPLOYEE_ID
	                left join HR_EMPLOYEE_INFO {Aliases.HrApprover} ON  {this.TableName}.EMPLOYEE_ID_APPROVED = {Aliases.HrApprover}.EMPLOYEE_ID
                    left join HR_EMPLOYEE_INFO {Aliases.HrStep} ON  {this.TableName}.STEP_EMPLOYEE_ID = {Aliases.HrStep}.EMPLOYEE_ID
                    left join HR_EMPLOYEE_INFO {Aliases.HrNext} ON  {this.TableName}.NEXT_EMPLOYEE_ID = {Aliases.HrNext}.EMPLOYEE_ID
	                left join UView_PrHrOrganizationParent {Aliases.HrOrg} on  {this.TableName}.PR_ORGANIZATION_ID = {Aliases.HrOrg}.PR_ORGANIZATION_ID
	                left join DM_POSITION {Aliases.DmPos} ON  {this.TableName}.POSITION_ID = {Aliases.DmPos}.POSITION_ID
	                left join JOB_TRAN_STATUS {Aliases.JtStatus} ON {this.TableName}.JOB_TRAN_STATUS_ID = {Aliases.JtStatus}.JOB_TRAN_STATUS_ID
                    left join JOB_TRAN_FRKEY_STEP {Aliases.FrStep} ON {TableName}.FR_KEY_STEP = {Aliases.FrStep}.FR_KEY_STEP
                    OUTER APPLY (
                            select '[' + STRING_AGG('{{""STEP_ID"":' + CONVERT(nvarchar(3),STEP_ID) + ',""STEP_EMPLOYEE_ID"":""' + STEP_EMPLOYEE_ID + '"",""JOB_TRAN_STATUS_ID"":""' + JOB_TRAN_STATUS_ID + '""}}', ',') + ']' AS STEP_NOW from OPENJSON(LIST_STEP) WITH (
                                STEP_ID int '$.STEP_ID',
                                STEP_EMPLOYEE_ID NVARCHAR(20) '$.STEP_EMPLOYEE_ID',
                                JOB_TRAN_STATUS_ID NVARCHAR(20) '$.JOB_TRAN_STATUS_ID',
                                IS_OVER_STEP bit '$.IS_OVER_STEP'
                            ) AS element 
                            where 
                                {TableName}.JOB_TRAN_STATUS_ID != 'REJECT' AND 
                                (
                                    (element.IS_OVER_STEP = 0 AND element.STEP_ID = {TableName}.STEP_ID + 1)
                                    OR
				                    element.IS_OVER_STEP = 1 AND element.STEP_ID > {TableName}.STEP_ID 
                                ) 
                                AND STEP_EMPLOYEE_ID = @STEP_EMPLOYEE_ID
                        ) ACCEPT_NOW
                    order by {this.TableName}.DATE_MODIFILE desc, RQ_END_START desc
                ";

                DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
                _ftsMain.DbMain.AddParameter(cmd, "STEP_EMPLOYEE_ID", DbType.String, UserContext.employeeId);
                _ftsMain.DbMain.AddParameter(cmd, "PR_KEY_STR", DbType.String, idlist);
                var Items = await _ftsMain.DbMain.LoadEntitiesAsync<LeaveAboutModel>(cmd);

                return Items;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<RowModel<LeaveAboutModel>> GetModelApprovalAsync(string[] ids)
            => new RowModel<LeaveAboutModel>([IdField], await GetDataApprovalAsync(ids));

        public override async Task<List<LeaveAboutModel>> GetPagingAsync<LeaveAboutModel>(Dictionary<string, object>? parameters = null)
        {
            
            try
            {
                List<LeaveAboutModel> entities = new List<LeaveAboutModel>();
                if (string.IsNullOrEmpty(TableName))
                {
                    throw new Exception("TableName is not defined.");
                }
                var getCommand = await GetConditions(parameters);
                // 1. Định nghĩa SQL
                string sql = @$"
                SELECT DISTINCT 
                        --ROW_NUMBER() OVER (ORDER BY {TableName}.{IdField} ASC) AS No,
                        {TableName}.*,
                        DM_HR_LEAVE_REASON.LEAVE_REASON_NAME,DM_HR_LEAVE_REASON.LEAVE_REASON_NAME_EN, DM_HR_LEAVE_REASON.QUANTITY_DAY_MONTH,
                        INFO.EMPLOYEE_NAME, INFO.WORK_EMAIL, INFO.PR_ORGANIZATION_ID_NOW, INFO.ORGANIZATION_ID, INFO.ORGANIZATION_NAME, INFO.DATE_COMPANY,
                        INFO.EMPLOYEE_STATUS_ID, INFO.EMPLOYEE_STATUS_NAME, INFO.CONTRACT_TYPE_ID, INFO.CONTRACT_TYPE_NAME, INFO.EMPLOYEE_STATUS_NAME_EN, INFO.CONTRACT_TYPE_NAME_EN,
                        INFO.INFO_EXTRA_STRING_1,INFO.INFO_EXTRA_STRING_2,INFO.INFO_EXTRA_STRING_3,INFO.INFO_EXTRA_STRING_4,INFO.EMPLOYEE_NAME_OTHER AS EMPLOYEE_NAME_OTHER,
                        INFO1.EMPLOYEE_NAME AS EMPLOYEE_NAME_REG, INFO1.EMPLOYEE_NAME_OTHER AS EMPLOYEE_NAME_REG_OTHER, INFO1.EMPLOYEE_LEVEL_ID, INFO1.EMPLOYEE_LEVEL_NAME,
                        PR_ORG.PR_ORGANIZATION_NAME, PR_ORG.PR_ORGANIZATION_NAME_EN, PR_ORG.HR_PARENT_ORGANIZATION_ID, PR_ORG.HR_LIST_CHILD_ORGANIZATION_ID,
                        PR_ORG.PR_ORG_LV1_ID,
                        PR_ORG.PR_ORG_LV2_ID,
                        PR_ORG.PR_ORG_LV3_ID,
                        PR_ORG.PR_ORG_LV4_ID,
                        PR_ORG.PR_ORG_LV5_ID,
                        PR_ORG.PR_ORG_LV6_ID,
                        PR_ORG.PR_ORG_NAME_LV1,
                        PR_ORG.PR_ORG_NAME_EN_LV1,
                        PR_ORG.PR_ORG_NAME_OTHER_LV1,
                        PR_ORG.PR_ORG_NAME_LV2,
                        PR_ORG.PR_ORG_NAME_EN_LV2,
                        PR_ORG.PR_ORG_NAME_OTHER_LV2,
                        PR_ORG.PR_ORG_NAME_LV3,
                        PR_ORG.PR_ORG_NAME_EN_LV3,
                        PR_ORG.PR_ORG_NAME_OTHER_LV3,
                        PR_ORG.PR_ORG_NAME_LV4,
                        PR_ORG.PR_ORG_NAME_EN_LV4,
                        PR_ORG.PR_ORG_NAME_OTHER_LV4,
                        PR_ORG.PR_ORG_NAME_LV5,
                        PR_ORG.PR_ORG_NAME_EN_LV5,
                        PR_ORG.PR_ORG_NAME_OTHER_LV5,
                        PR_ORG.PR_ORG_NAME_LV6,
                        PR_ORG.PR_ORG_NAME_EN_LV6,
                        PR_ORG.PR_ORG_NAME_OTHER_LV6,
                        DM_POSITION.POSITION_NAME, DM_POSITION.POSITION_NAME_EN AS POSITION_NAME_EN,DM_POSITION.POSITION_NAME_OTHER AS POSITION_NAME_OTHER,
                        (I1.EMPLOYEE_ID + ' - ' + I1.EMPLOYEE_NAME) AS EMPLOYEE_ID_CHECK_NAME, 
                        (I2.EMPLOYEE_ID + ' - ' + I2.EMPLOYEE_NAME) AS EMPLOYEE_ID_APPROVED_NAME,
                        I3.EMPLOYEE_NAME AS LINE_MANAGER_NAME, I3.WORK_EMAIL AS LINE_MANAGER_WORK_EMAIL,
                        (CASE WHEN I4.EMPLOYEE_NAME IS NULL THEN '' ELSE I4.EMPLOYEE_NAME END) AS STEP_EMPLOYEE_NAME,
                        (CASE WHEN I5.EMPLOYEE_NAME IS NULL THEN '' ELSE I5.EMPLOYEE_NAME END) AS NEXT_EMPLOYEE_NAME,
                        JOB_TRAN_STATUS.JOB_TRAN_STATUS_NAME,
                        '' AS BUTTON, EMP_STEP.LIST_VIEW, EMP_STEP.LIST_STEP
                        , TBL_ABOUT.NUM_TOTAL_MOTH, ACCEPT_NOW.STEP_NOW 
                    FROM {TableName}
                    LEFT JOIN DM_HR_LEAVE_REASON ON DM_HR_LEAVE_REASON.LEAVE_REASON_ID = {TableName}.LEAVE_REASON_ID
                    LEFT JOIN UView_PrHrOrganizationParent PR_ORG ON PR_ORG.PR_ORGANIZATION_ID = {TableName}.PR_ORGANIZATION_ID
                    LEFT JOIN DM_POSITION ON DM_POSITION.POSITION_ID = {TableName}.POSITION_ID
                    LEFT JOIN HR_EMPLOYEE_INFO_VIEW INFO ON {TableName}.EMPLOYEE_ID = INFO.EMPLOYEE_ID
                    LEFT JOIN HR_EMPLOYEE_INFO_VIEW INFO1 ON {TableName}.EMPLOYEE_ID_REG = INFO1.EMPLOYEE_ID
                    LEFT JOIN HR_EMPLOYEE_INFO I1 ON {TableName}.EMPLOYEE_ID_CHECK = I1.EMPLOYEE_ID
                    LEFT JOIN HR_EMPLOYEE_INFO I2 ON {TableName}.EMPLOYEE_ID_APPROVED = I2.EMPLOYEE_ID
                    LEFT JOIN HR_EMPLOYEE_INFO I3  ON {TableName}.ACP_EMPLOYEE_ID = I3.EMPLOYEE_ID
                    LEFT JOIN HR_EMPLOYEE_INFO I4  ON {TableName}.STEP_EMPLOYEE_ID = I4.EMPLOYEE_ID                
                    LEFT JOIN HR_EMPLOYEE_INFO I5  ON {TableName}.NEXT_EMPLOYEE_ID = I5.EMPLOYEE_ID
                    LEFT JOIN JOB_TRAN_STATUS ON {TableName}.JOB_TRAN_STATUS_ID = JOB_TRAN_STATUS.JOB_TRAN_STATUS_ID
                    {this.GetSqlTotalNum()}
            ";
                // 2. Thực hiện Phân trang và Lấy dữ liệu
                // SQL OFFSET/FETCH (Cần có ORDER BY để hoạt động)
                //string orderByClause = $" ORDER BY {TableName}.LEAVE_REASON_ID ASC ";
                string orderByClause = $" ORDER BY {TableName}.{IdField} ASC ";
                string pagingSql = $"{sql} {getCommand.sqlClause} {orderByClause} " +
                                   $"OFFSET @SKIP ROWS FETCH NEXT @TAKE ROWS ONLY";
                DbCommand cmd = getCommand.cmd;
                cmd.CommandText = pagingSql;
                // Tải dữ liệu bằng hàm chung
                entities = await _ftsMain.DbMain.LoadEntitiesAsync<LeaveAboutModel>(cmd);
                return entities;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<Dm_Pr_Hr_OrganizationModel>> GetListPrOrganizationPerAsync(string employeeId)
        {
            employeeId ??= string.Empty;
            string sql = @"
                SELECT MAIN.PR_ORGANIZATION_ID, ORG.PR_ORGANIZATION_NAME
                FROM (
                    SELECT DataStr AS PR_ORGANIZATION_ID 
                    FROM dbo.FUNCStringToTable((
                        SELECT LIST_PR_ORGANIZATION_ID 
                        FROM DM_PROJECT_JOB_PERMISSION 
                        WHERE EMPLOYEE_ID = @EMPLOYEE_ID
                    ))
                    UNION
                    SELECT DataStr AS PR_ORGANIZATION_ID 
                    FROM dbo.FUNCStringToTable((
                        SELECT REPLACE(ORG.HR_LIST_CHILD_ORGANIZATION_ID, '''', '') 
                        FROM HR_EMPLOYEE_INFO INFO
                        LEFT JOIN DM_PR_HR_ORGANIZATION ORG 
                            ON ORG.PR_ORGANIZATION_ID = INFO.PR_ORGANIZATION_ID_NOW
                        WHERE EMPLOYEE_ID = @EMPLOYEE_ID
                    ))
                ) AS MAIN 
                LEFT JOIN DM_PR_HR_ORGANIZATION ORG ON ORG.PR_ORGANIZATION_ID = MAIN.PR_ORGANIZATION_ID";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "EMPLOYEE_ID", DbType.String, employeeId);
            List<Dm_Pr_Hr_OrganizationModel> items = await _ftsMain.DbMain.LoadEntitiesAsync<Dm_Pr_Hr_OrganizationModel>(cmd);
            return items;
        }

    }
}
