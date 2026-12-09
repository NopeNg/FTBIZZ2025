using FTSvn.Data.Entities.Hrm.Leave;
using FTSvn.Data.Entities.Hrm.TK;
using FTSvn.Data.Entities.JobTran;
using FTSvn.Data.Repositories.Hrm.Leave;
using Main;
using Main.Dtos;
using Main.Extensions;
using Main.Utilities;
using Mapster;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json.Linq;
using Share.Constants;
using Share.Hrm.DM;
using Share.Hrm.Leave;
using Share.Hrm.TK;
using Share.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Net.NetworkInformation;
using System.Text;

namespace FTSvn.Data.Repositories.Hrm.TK
{
    public class Hr_Time_Checkinout_MapRepository : Repository<Hr_Time_Checkinout_Map>, IHr_Time_Checkinout_MapRepository
    {
        public string JtStatus => Aliases.JtStatus;
        public string FrStep => Aliases.FrStep;
        public string HrOrg => Aliases.HrOrg;
        public string DmPos => Aliases.DmPos;
        public string HrInfo => Aliases.HrInfo;
        public string HrStep => Aliases.HrStep;
        public string HrNext => Aliases.HrNext;
        public string HrApprover => Aliases.HrApprover;
        public Hr_Time_Checkinout_MapRepository(FTSMain FtsMain) : base(FtsMain) { }

        public async Task<List<Dm_Reason_Err_TimesheetModel>> GetReasonErr()
        {
            string sql = $@" SELECT * FROM Dm_Reason_Err_Timesheet where ACTIVE = 1 ";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            var items = await _ftsMain.DbMain.LoadEntitiesAsync<Dm_Reason_Err_TimesheetModel>(cmd);
            return items;
        }

        public async Task<PageView<TView>> GetMobilePagingAsync<TView>(GridRequest request) 
            where TView : class
        {
            try
            {
                List<TView> entities = new List<TView>();
                if (string.IsNullOrEmpty(TableName))
                {
                    throw new Exception("TableName is not defined.");
                }
                request.Table = TableName;
                SqlDbCommand getCommand = await request.Where<TView>(_ftsMain, (sqlCommand) => {
                    string idlist = request.Param.GetValue<string>("idlist", string.Empty);
                    string employee_id = request.Param.GetValue<string>("employee_id", string.Empty);
                    string employee_id_reg = request.Param.GetValue<string>("employee_id_reg", string.Empty);
                    string step_employee_id = request.Param.GetValue<string>("step_employee_id", string.Empty);
                    string apply_type = request.Param.GetValue<string>("apply_type", string.Empty);

                    string wheresql = $@"
                        {this.GetSqlIdList(idlist)}
                        LEFT JOIN JOB_TRAN_FRKEY_STEP {FrStep} ON {TableName}.FR_KEY_STEP = {FrStep}.FR_KEY_STEP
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
                        {request.BuildFilters<TView>(_ftsMain, sqlCommand.cmd, FilterWhere.WhereAll)}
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
                                        {this.TableName}.APPROVED_EMPLOYEE_ID = @STEP_EMPLOYEE_ID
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
                                wheresql += $@" AND ACCEPT_NOW.STEP_NOW LIKE @LIKE_STEP_NOW";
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

                int TotalRecord = await request.CountAsync<TView>(_ftsMain, getCommand);
                var Items = await request.PagingAsync<TView>(_ftsMain, getCommand, pageCommand => {
                    string sql = $@" 
                        select  {this.TableName}.*, 
	                            {HrInfo}.EMPLOYEE_NAME as EMPLOYEE_NAME,
                                {HrInfo}.EMPLOYEE_NAME_OTHER as EMPLOYEE_NAME_OTHER,
                                {DmPos}.POSITION_NAME,
						        {DmPos}.POSITION_NAME_OTHER,
                                {HrOrg}.PR_ORGANIZATION_NAME,
                                {HrOrg}.PR_ORGANIZATION_NAME_OTHER,
	                            {HrApprover}.EMPLOYEE_NAME as 'EMPLOYEE_ID_APPROVED_NAME',
                                COALESCE({HrStep}.EMPLOYEE_NAME, '') AS STEP_EMPLOYEE_NAME,
                                COALESCE({HrNext}.EMPLOYEE_NAME, '') AS NEXT_EMPLOYEE_NAME,
	                            {JtStatus}.JOB_TRAN_STATUS_NAME,
                                COALESCE(ATTACH_CHECK.HAS_DATA, 0) AS IS_ATTACH,
                                {FrStep}.LIST_VIEW, 
                                {FrStep}.LIST_STEP, 
                                ACCEPT_NOW.STEP_NOW,
                                '' as BUTTON
	                    from HR_TIME_CHECKINOUT_MAP {this.TableName}
	                    left join HR_EMPLOYEE_INFO {HrInfo} ON  {this.TableName}.EMPLOYEE_ID = {HrInfo}.EMPLOYEE_ID
	                    left join HR_EMPLOYEE_INFO {HrApprover} ON  {this.TableName}.APPROVED_EMPLOYEE_ID = {HrApprover}.EMPLOYEE_ID
                        left join HR_EMPLOYEE_INFO {HrStep} ON  {this.TableName}.STEP_EMPLOYEE_ID = {HrStep}.EMPLOYEE_ID
                        left join HR_EMPLOYEE_INFO {HrNext} ON  {this.TableName}.NEXT_EMPLOYEE_ID = {HrNext}.EMPLOYEE_ID
	                    left join UView_PrHrOrganizationParent {HrOrg} on  {this.TableName}.PR_ORGANIZATION_ID = {HrOrg}.PR_ORGANIZATION_ID
	                    left join DM_POSITION {DmPos} ON  {this.TableName}.POSITION_ID = {DmPos}.POSITION_ID
	                    left join JOB_TRAN_STATUS {JtStatus} ON {this.TableName}.JOB_TRAN_STATUS_ID = {JtStatus}.JOB_TRAN_STATUS_ID
                        OUTER APPLY (
                            SELECT TOP 1 1 AS HAS_DATA FROM JOB_TRAN_FILE_ATTACH FA
                            WHERE FA.FR_KEY_REFERENCE = CONVERT(nvarchar(50), {this.TableName}.PR_KEY) AND FA.JOB_TRAN_ID = {this.TableName}.JOB_TRAN_ID
                        ) ATTACH_CHECK
                        {pageCommand.sqlClause} 
                        {request.BuildOrderAndPage<TView>()}
                    ";
                    pageCommand.cmd.CommandText = sql;
                });
                return new PageView<TView>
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

        public async Task<List<StoreResult>> Usp_ValidateTimeCheckInOut_All(string JsonData)
        {
            DbCommand cmd = _ftsMain.DbMain.CreateCommand("Usp_ValidateTimeCheckInOut_All", CommandType.StoredProcedure);
            _ftsMain.DbMain.AddParameter(cmd, "@JsonData", DbType.String, JsonData);
            var listdata = await _ftsMain.DbMain.LoadEntitiesAsync<StoreResult>(cmd);
            return listdata;
        }

        public async Task<List<HrTimeCheckinoutMapModel>> GetDataApprovalAsync(string[] ids)
        {
            try
            {
                List<HrTimeCheckinoutMapModel> entities = new();
                if (string.IsNullOrEmpty(TableName))
                {
                    throw new Exception("TableName is not defined.");
                }
                string idlist = ids.ToUniqueString();
                string sql = $@" 
                    select  {this.TableName}.*,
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
	                left join HR_EMPLOYEE_INFO {Aliases.HrInfo} ON  {this.TableName}.EMPLOYEE_ID = {Aliases.HrInfo}.EMPLOYEE_ID
	                left join HR_EMPLOYEE_INFO {Aliases.HrApprover} ON  {this.TableName}.APPROVED_EMPLOYEE_ID = {Aliases.HrApprover}.EMPLOYEE_ID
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
                    order by {this.TableName}.DATE_MODIFILE desc, {this.TableName}.TIME_CHECK desc
                ";

                DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
                _ftsMain.DbMain.AddParameter(cmd, "STEP_EMPLOYEE_ID", DbType.String, UserContext.employeeId);
                _ftsMain.DbMain.AddParameter(cmd, "PR_KEY_STR", DbType.String, idlist);
                var Items = await _ftsMain.DbMain.LoadEntitiesAsync<HrTimeCheckinoutMapModel>(cmd);

                return Items;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<RowModel<HrTimeCheckinoutMapModel>> GetModelApprovalAsync(string[] ids)
            => new RowModel<HrTimeCheckinoutMapModel>([IdField], await GetDataApprovalAsync(ids));
         
    }
}
