using FTSvn.Data.Entities.JobTran;
using Main;
using Newtonsoft.Json;
using System.Data.Common;
using System.Data;
using System.Text.RegularExpressions;
using Share.Constants;
using Share.Rules;
using Main.Extensions;
using Share.JobTran;
//using static FTSvn.Data.Repositories.JobTran.Job_Tran_StepRepository;
//using FTSvn.Bussiness;
//using FTSvn.Data.Repositories.Hrm.Hr;
//using FTSvn.Data.Entities.Hrm.Hr;

namespace FTSvn.Data.Repositories.JobTran
{
    public interface IJob_Tran_StepRepository : IRepository<Job_Tran_Step>
    {
        Task<ArgsStep> GetManage(ArgsStep argsStep);
    }
    public class Job_Tran_StepRepository : Repository<Job_Tran_Step>, IJob_Tran_StepRepository
    {
        //private readonly JT_FrKey_StepRespository _jtfrkey;
        public Job_Tran_StepRepository(FTSMain FtsMain) : base(FtsMain)
        {
            //_jtfrkey = jtfrkey;
        }
        public class TableCondition
        {
            public string TABLE_NAME { get; set; } = string.Empty;
            public string WHERE { get; set; } = string.Empty;
        }
        public class StepCondition 
        {
            public string FROM_STEP_ID { get; set; } = string.Empty; 
            public string TO_STEP_ID { get; set; } = string.Empty; 
            public string CONDITION_WHERE { get; set; } = string.Empty;
            public string JOB_TRAN_STATUS_ID { get; set; } = string.Empty;
        }
        public class StepTran
        {
            public string JOB_TRAN_ID { get; set; } = string.Empty;
            public int? STEP_ORDER { get; set; }
            public string? ROLE_ID { get; set; }
            public string? STEP_TYPE { get; set; }
            public string? JOB_TRAN_STATUS_ID { get; set; }
            public bool IS_APPROVED { get; set; }
            public bool IS_OVER_STEP { get; set; }
            public bool IS_AUTHORIZED { get; set; }
            public string STATUS_AUTHORIZED { get; set; } = string.Empty;
            public bool IS_ACTIVE { get; set; }
            public string? STEP_ID { get; set; }
            public bool IS_DEFAUT { get; set; }
            public string? EMPLOYEE_ID { get; set; }
            public string? WORK_EMAIL { get; set; } = string.Empty;
            public short IS_VIEW { get; set; } = 0;
            public bool IS_EMPTY_EMPLOYEE { get; set; } = false;
            public string PR_ORGANIZATION_ID { get; set; } = string.Empty;
            public string POSITION_ID { get; set; } = string.Empty;
            public string PR_ORGANIZATION_POSITION { get; set; } = string.Empty;
            public bool IS_SEND_EMAIL { get; set; }
            public bool IS_SEND_FCM { get; set; }
            public bool IS_ZALO { get; set; }
            public bool IS_WECOM { get; set; }
            public string LIST_EMAIL_CC { get; set; } = string.Empty;
            public bool IS_ATTACH_FILE { get; set; }          
        }
        private class ManagerInfo
        {
            public string EMPLOYEE_ID { get; set; } = string.Empty;
            public string EMPLOYEE_NAME { get; set; } = string.Empty;
            public string WORK_EMAIL { get; set; } = string.Empty;
            public string EMPLOYEE_STATUS_ID { get; set; } = string.Empty;
        }
        public async Task<ArgsStep> GetManage(ArgsStep argsStep)
        {
            argsStep = argsStep ?? new();
            if(argsStep.applyRow != null)
            {
                IDictionary<string, object>? applyRow = argsStep.applyRow;
                
                argsStep.JOB_TRAN_ID = string.IsNullOrEmpty(argsStep.JOB_TRAN_ID)
                    ? applyRow.GetValue("JOB_TRAN_ID", string.Empty)
                    : argsStep.JOB_TRAN_ID;
                argsStep.EMPLOYEE_ID = string.IsNullOrEmpty(argsStep.EMPLOYEE_ID)
                    ? applyRow.GetValue("EMPLOYEE_ID", string.Empty)
                    : argsStep.EMPLOYEE_ID;
                argsStep.PR_ORG_ID = string.IsNullOrEmpty(argsStep.PR_ORG_ID)
                    ? applyRow.GetValue("PR_ORGANIZATION_ID", string.Empty)
                    : argsStep.PR_ORG_ID;
                argsStep.POSITION_ID = string.IsNullOrEmpty(argsStep.POSITION_ID)
                    ? applyRow.GetValue("POSITION_ID", string.Empty)
                    : argsStep.POSITION_ID;

                DataTable dt_View = new DataTable("DM_VIEWER");
                DataTable dt_Chk = new DataTable("DM_CHECKER");
                DataTable dt_App = new DataTable("DM_APPROVER");
                /* lấy dữ liệu của phòng ban mới nhất hiện tại */
                string sql = $@"SELECT TOP 1 
                                F0.EMPLOYEE_ID, F0.EMPLOYEE_NAME, 
                                PO.PR_ORGANIZATION_ID, PRG.PR_ORGANIZATION_NAME,
                                PRG.ORGANIZATION_ID, ORG.ORGANIZATION_NAME_DISPLAY,
                                PO.POSITION_ID, DM_POSITION.POSITION_NAME, 
                                PO.START_DATE as DATE_CHECK, PO.START_DATE as TIME_CHECK,
                                '' as EMPLOYEE_ID_CHECK, '' as EMPLOYEE_NAME_CHECK,
                                '' as EMPLOYEE_ID_APPROVED, '' as EMPLOYEE_NAME_APPROVED, 
                                0.00 as ADJ_MINUTE,
                                CONVERT(VARCHAR(5), GETDATE(), 108) AS TIME_CHECK_STRING,
                                PO.LINE_MANAGER_ID, F1.EMPLOYEE_NAME AS LINE_MANAGER_NAME, F1.WORK_EMAIL AS LINE_MANAGER_MAIL,
                                CAST('00000000-0000-0000-0000-000000000000' as uniqueidentifier) AS FR_KEY_STEP,
                                PRG.PR_PARENT_ORGANIZATION_ID
                            FROM HR_EMPLOYEE_POSITION PO
                            LEFT JOIN HR_EMPLOYEE_INFO F0 ON F0.EMPLOYEE_ID = PO.EMPLOYEE_ID
                            LEFT JOIN HR_EMPLOYEE_INFO F1 ON F1.EMPLOYEE_ID = PO.LINE_MANAGER_ID
                            LEFT JOIN DM_PR_HR_ORGANIZATION PRG ON PRG.PR_ORGANIZATION_ID = PO.PR_ORGANIZATION_ID
                            LEFT JOIN DM_ORGANIZATION ORG ON ORG.ORGANIZATION_ID = PRG.ORGANIZATION_ID
                            LEFT JOIN DM_POSITION ON DM_POSITION.POSITION_ID = PO.POSITION_ID
                            WHERE F0.EMPLOYEE_ID = @EMPLOYEE_ID 
                                AND PO.START_DATE <= @START_DATE
                            ORDER BY PO.START_DATE DESC";
                DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
                _ftsMain.DbMain.AddParameter(cmd, "EMPLOYEE_ID", DbType.String, argsStep.EMPLOYEE_ID);
                _ftsMain.DbMain.AddParameter(cmd, "START_DATE", DbType.Date, DateTime.Today);
                List<ApplyInfo> dt_org = await _ftsMain.DbMain.LoadEntitiesAsync<ApplyInfo>(cmd);
                if (dt_org.Count > 0)
                {
                    argsStep.applyInfo = dt_org[0];

                    if (!string.IsNullOrEmpty(argsStep.PR_ORG_CONTLY))
                    {
                        /* 
                         * Viết code xử lý TH 1 người kiêm nhiệm nhiều chức vụ ở nhiều phòng khác nhau 
                         */
                    }

                    List<StepRecord> dm_step = await GetStepConfig(_ftsMain, argsStep);
                    if (dm_step.Count > 0)
                    {
                        argsStep.DM_STEP = dm_step;

                        var result = new List<Dictionary<string, object>>();
                        foreach (StepRecord row in dm_step)
                        {
                            if (row.JOB_TRAN_STATUS_ID != Job_Tran_Status_Const.DRAFT)
                            {
                                int STEP = row.STEP_ID;
                                var item = new Dictionary<string, object>
                                {
                                    { "STEP_ID", STEP },
                                    { "STEP_EMPLOYEE_ID", row.STEP_EMPLOYEE_ID },
                                    { "JOB_TRAN_STATUS_ID", row.JOB_TRAN_STATUS_ID },
                                    { "IS_OVER_STEP", row.IS_OVER_STEP },
                                    { "IS_DEFAUT", row.IS_DEFAUT },
                                    { "IS_SEND_EMAIL", row.IS_SEND_EMAIL },
                                    { "IS_SEND_FCM",  row.IS_SEND_FCM },
                                    { "IS_ZALO",  row.IS_ZALO },
                                    { "IS_WECOM",  row.IS_WECOM },
                                    { "LIST_EMAIL_CC",  row.LIST_EMAIL_CC },
                                    { "IS_AUTHORIZED", row.IS_AUTHORIZED },
                                    { "IS_ATTACH_FILE", row.IS_ATTACH_FILE },
                                    { "STATUS_AUTHORIZED", row.STATUS_AUTHORIZED },
                                    { "ACTIVE", row.ACTIVE },
                                };
                                result.Add(item);
                                if (STEP == 1 && row.JOB_TRAN_STATUS_ID == Job_Tran_Status_Const.CHECKED)
                                {
                                    argsStep.applyInfo.EMPLOYEE_ID_CHECK = row.STEP_EMPLOYEE_ID;
                                }
                                if (row.JOB_TRAN_STATUS_ID == Job_Tran_Status_Const.APPROVED)
                                {
                                    argsStep.applyInfo.EMPLOYEE_ID_APPROVED = row.STEP_EMPLOYEE_ID;
                                }

                            }
                        }
                        string LIST_VIEW = String.Join(",", dm_step.Where(x => x.JOB_TRAN_STATUS_ID != Job_Tran_Status_Const.DRAFT).Select(r => r.STEP_EMPLOYEE_ID).ToArray());
                        string LIST_STEP = JsonConvert.SerializeObject(result);
                        argsStep.LIST_VIEW = LIST_VIEW;
                        argsStep.LIST_STEP = LIST_STEP;

                        #region Set vào dnah mục check và approve
                        bool countchecker = dm_step.Where(x => x.JOB_TRAN_STATUS_ID == Job_Tran_Status_Const.CHECKED).Any();
                        if (countchecker)
                        {
                            argsStep.DM_CHECKER = dm_step.Where(x => x.JOB_TRAN_STATUS_ID == Job_Tran_Status_Const.CHECKED && x.STEP_ID == 1).ToList();
                        }

                        bool countApprover = dm_step.Where(x => x.JOB_TRAN_STATUS_ID == Job_Tran_Status_Const.ACCEPT || x.JOB_TRAN_STATUS_ID == Job_Tran_Status_Const.APPROVED).Any();
                        if (countApprover)
                        {
                            argsStep.DM_APPROVER = dm_step.Where(x => x.JOB_TRAN_STATUS_ID == Job_Tran_Status_Const.ACCEPT || x.JOB_TRAN_STATUS_ID == Job_Tran_Status_Const.APPROVED).ToList();
                        }

                        bool countViewer = dm_step.Where(x => x.JOB_TRAN_STATUS_ID == Job_Tran_Status_Const.VIEW).Any();
                        if (countViewer)
                        {
                            argsStep.DM_VIEWER = dm_step.Where(x => x.JOB_TRAN_STATUS_ID == Job_Tran_Status_Const.VIEW).ToList();
                        }
                        #endregion

                        //ds.Tables.Add(ob.DataTable.Copy());
                        //ds.Tables.Add(dt_org.Copy());
                        //ds.Tables.Add(dm_step.Copy());
                        //ds.Tables.Add(dt_View.Copy());
                        //ds.Tables.Add(dt_Chk.Copy());
                        //ds.Tables.Add(dt_App.Copy());
                    }
                    else
                    {
                        //ds.Tables.Add(new DataTable("JOB_TRAN_CONFIG_EMPLOYEE_STEP"));
                        //ds.Tables.Add(dt_org.Copy());
                        //ds.Tables.Add(dt_View.Copy());
                        //ds.Tables.Add(dt_Chk.Copy());
                        //ds.Tables.Add(dt_App.Copy());
                    }

                }
            } 
            return argsStep;
        }
        private static async Task<List<StepRecord>> GetStepConfig(FTSMain ftsmain, ArgsStep argsStep)
        {
            List<StepRecord> dm_step = new();
            DbCommand? cmd = null;
            string sql = string.Empty;

            sql = $@"
                    SELECT DISTINCT
                        '' AS EMPLOYEE_ID, '' AS JOB_TRAN_ID, '' AS PR_ORGANIZATION_ID, '' AS POSITION_ID, 0 AS STEP_ID, '' AS JOB_TRAN_STATUS_ID, '' AS STEP_EMPLOYEE_ID, getdate() AS EFFECTIVE_DATE, getdate() AS EXPIRE_DATE, 0 AS IS_OVER_STEP, 0 AS IS_DEFAUT,
                        '' AS STEP_EMPLOYEE_NAME, '' AS WORK_EMAIL, 0 AS IS_LINE_MANAGER, '' AS GROUP_MANAGER_ID, '' AS LIST_EMPLOYEE_ID, 0 AS IS_AUTHORIZED, '' AS STATUS_AUTHORIZED, 0 AS ACTIVE, 0 IS_SEND_EMAIL, 0 IS_SEND_FCM,0 IS_ZALO, 0 IS_WECOM, 0 IS_ATTACH_FILE, '' LIST_EMAIL_CC
                    FROM JOB_TRAN_CONFIG IG
                    WHERE 1=0 ";
            cmd = ftsmain.DbMain.CreateCommand(sql);
            dm_step = await ftsmain.DbMain.LoadEntitiesAsync<StepRecord>(cmd);
            dm_step = await GetDmStep(ftsmain, argsStep, dm_step);

            return dm_step;
        }
        public static async Task<List<StepRecord>> GetDmStep(FTSMain ftsmain, ArgsStep argsStep, List<StepRecord> dm_step)
        {
            string job_tran_id = argsStep?.JOB_TRAN_ID ?? string.Empty;
            string employee_id = argsStep?.applyInfo?.EMPLOYEE_ID ?? string.Empty;
            string pr_org_id = argsStep?.applyInfo?.PR_ORGANIZATION_ID ?? string.Empty;
            string pr_parent_org_id = argsStep?.applyInfo?.PR_PARENT_ORGANIZATION_ID ?? string.Empty;
            string position_id = argsStep?.applyInfo?.POSITION_ID ?? string.Empty;
            string line_manager_id = argsStep?.applyInfo?.LINE_MANAGER_ID ?? string.Empty;
            string line_manager_name = argsStep?.applyInfo?.LINE_MANAGER_NAME ?? string.Empty;
            string line_manager_Mail = argsStep?.applyInfo?.LINE_MANAGER_MAIL ?? string.Empty;

            List<StepTran> dt = new List<StepTran>();
            DbCommand cmd;
            #region Xử lý thông tin trong bảng step
            string sql = $@"
                    select JOB_TRAN_ID, STEP_ORDER,STEP.ROLE_ID,STEP_TYPE, JOB_TRAN_STATUS_ID, IS_APPROVED, IS_OVER_STEP, 
                            IS_AUTHORIZED,IS_ACTIVE,STATUS_AUTHORIZED,STEP.STEP_ID, STEP.IS_DEFAUT,
                            ISNULL( ASS.EMPLOYEE_ID, '') EMPLOYEE_ID, ISNULL(ASS.WORK_EMAIL, '') WORK_EMAIL, ISNULL(IS_VIEW, 0) IS_VIEW, 
                            ISNULL(ASS.IS_EMPTY_EMPLOYEE, '') IS_EMPTY_EMPLOYEE, ISNULL(ASS.PR_ORGANIZATION_ID, '') PR_ORGANIZATION_ID,
                            ISNULL(ASS.POSITION_ID, '') POSITION_ID, ISNULL(PR_ORGANIZATION_POSITION, '') PR_ORGANIZATION_POSITION, 
                            IS_SEND_EMAIL, IS_SEND_FCM, IS_ZALO, IS_WECOM, LIST_EMAIL_CC, IS_ATTACH_FILE
                        from JOB_TRAN_STEP STEP 
                        left join (
                        	SELECT  ASS.*,INFO.WORK_EMAIL, IS_EMPTY_EMPLOYEE,
                                ROW_NUMBER() OVER (
                                    PARTITION BY ASS.ROLE_ID 
                                    ORDER BY 
                                        CASE 
                                            WHEN ASS.PR_ORGANIZATION_ID =  @PR_ORGANIZATION OR ASS.LIST_CHILD_PR_ORGANIZATION_ID LIKE @CHILD_ORGANIZATION THEN 0 
                                            ELSE 1 
                                        END,
                                        CASE 
                                            WHEN ASS.EMPLOYEE_ID IS NOT NULL AND ASS.EMPLOYEE_ID != '' THEN 0 
                                            ELSE 1 
                                        END
                                ) AS IS_EMPLOYEE
                            FROM JOB_TRAN_ROLE_ASSIGMENT ASS
                        	LEFT JOIN HR_EMPLOYEE_INFO_VIEW INFO on INFO.EMPLOYEE_ID = ASS.EMPLOYEE_ID
                            LEFT Join JOB_TRAN_ROLE ROLES on ROLES.ROLE_ID = ASS.ROLE_ID
                            WHERE  ASS.ACTIVE =1 and ASS.PR_ORGANIZATION_ID = @PR_ORGANIZATION
                                OR (
                                    NOT EXISTS (
                                        SELECT * FROM JOB_TRAN_ROLE_ASSIGMENT ASSIGMENT 
                                        WHERE ASSIGMENT.PR_ORGANIZATION_ID = @PR_ORGANIZATION AND ASSIGMENT.ROLE_ID = ASS.ROLE_ID
                                    ) 
                                AND (
                                    LIST_CHILD_PR_ORGANIZATION_ID LIKE @CHILD_ORGANIZATION
                                    OR LIST_CHILD_PR_ORGANIZATION_ID = ''
                                ))
                            ) ASS on ASS.ROLE_ID= STEP.ROLE_ID AND ASS.IS_EMPLOYEE = 1
                        where STEP.ACTIVE =1 and JOB_TRAN_ID= @JOB_TRAN_ID
                            AND (ASS.PR_ORGANIZATION_ID = @PR_ORGANIZATION 
                                OR ((ASS.PR_ORGANIZATION_ID = '' OR ASS.LIST_CHILD_PR_ORGANIZATION_ID = '') OR STEP.STEP_ID NOT IN (
                                    SELECT STEP.STEP_ID 
                                    FROM JOB_TRAN_STEP STEP 
                                    LEFT JOIN JOB_TRAN_ROLE_ASSIGMENT ASS ON ASS.ROLE_ID = STEP.ROLE_ID
                                    WHERE ASS.PR_ORGANIZATION_ID = @PR_ORGANIZATION
                            )))
                        order by STEP_ORDER";
            cmd = ftsmain.DbMain.CreateCommand(sql);
            ftsmain.DbMain.AddParameter(cmd, "JOB_TRAN_ID", DbType.String, job_tran_id);
            ftsmain.DbMain.AddParameter(cmd, "EFFECTIVE_DATE", DbType.Date, DateTime.Now.Date);
            ftsmain.DbMain.AddParameter(cmd, "CHILD_ORGANIZATION", DbType.String, "%['']" + pr_org_id + "['']%");
            ftsmain.DbMain.AddParameter(cmd, "PR_ORGANIZATION", DbType.String, pr_org_id);
            List<StepTran> dtStep = await ftsmain.DbMain.LoadEntitiesAsync<StepTran>(cmd);
            string table = argsStep?.tableName ?? string.Empty;
            #endregion

            #region Lấy từ bảng condition 
            sql = $@" select CONDITION.* from JOB_TRAN_STEP_CONDITION CONDITION 
                        where JOB_TRAN_ID= @JOB_TRAN_ID  and CONDITION_WHERE like @CONDITION_WHERE";
            cmd = ftsmain.DbMain.CreateCommand(sql);
            ftsmain.DbMain.AddParameter(cmd, "JOB_TRAN_ID", DbType.String, job_tran_id);
            ftsmain.DbMain.AddParameter(cmd, "CONDITION_WHERE", DbType.String, "%" + table + "%");
            List<StepCondition> dtCondition = await ftsmain.DbMain.LoadEntitiesAsync<StepCondition>(cmd);
            #endregion

            //dt = dtStep.Clone();

            if (dtStep.Count > 0)
            {
                bool Start = false;
                int StepNum = 1;
                int NOW_STEPS = 1;
                bool isOverStep = dtStep.Any(x => 
                !string.IsNullOrWhiteSpace(x.EMPLOYEE_ID) && 
                x.EMPLOYEE_ID.Split(',', StringSplitOptions.RemoveEmptyEntries).Any(id => id.Trim() == employee_id));
                if (isOverStep)
                {
                    StepTran newRow = new();
                    StepTran rStep = dtStep[0];
                    newRow = rStep;
                    StepNum = StepNum + 1;
                    dt.Add(newRow);

                    foreach (StepTran row in dtStep)
                    {
                        if (row.IS_DEFAUT)
                        {
                            Start = true;
                        }
                        else
                        {
                            if (row.EMPLOYEE_ID == employee_id)
                            {
                                Start = true;
                            }
                            else
                            {
                                Start = false;
                            }
                        }
                        if (row.JOB_TRAN_STATUS_ID == Job_Tran_Status_Const.VIEW)
                        {
                            NOW_STEPS = NOW_STEPS + 1;
                        }

                        if (Start && NOW_STEPS != row.STEP_ORDER)
                        {
                            newRow = new();
                            newRow = row;
                            //if (dt.Rows.Count == 0)
                            //{
                            //    newRow["STEP_TYPE"] = Job_Tran_Step_Type.START;
                            //    newRow["JOB_TRAN_STATUS_ID"] = "INIT";
                            //    NOW_STEPS = Convert.ToInt16(row["STEP_ORDER"]);
                            //}
                            newRow.STEP_ORDER = StepNum;
                            if (row.JOB_TRAN_STATUS_ID == Job_Tran_Status_Const.VIEW)
                            {
                                newRow.STEP_ORDER = StepNum - 1;
                            }
                            else
                            {
                                StepNum = StepNum + 1;
                            }
                            dt.Add(newRow);
                            NOW_STEPS = row?.STEP_ORDER ?? 0;
                        }
                    }
                }
                else
                {
                    dt = dtStep.ToList();
                }
            }

            if (dt.Count > 0)
            {
                string LIST_VIEW = String.Join(",", dt.Where(x => x.STEP_TYPE != Job_Tran_Step_Type.START).Select(r => r.EMPLOYEE_ID).ToArray().Distinct());
                sql = $@"
                    select DISTINCT INFO.EMPLOYEE_ID, INFO.EMPLOYEE_NAME, INFO.WORK_EMAIL, INFO.EMPLOYEE_STATUS_ID from HR_EMPLOYEE_INFO_VIEW INFO 
					INNER JOIN FUNCStringToTable(@EMPLOYEE_ID) Dtr on Dtr.DataStr = INFO.EMPLOYEE_ID
                ";
                cmd = ftsmain.DbMain.CreateCommand(sql);
                ftsmain.DbMain.AddParameter(cmd, "EMPLOYEE_ID", DbType.String, LIST_VIEW);
                List<ManagerInfo> dtEmp = await ftsmain.DbMain.LoadEntitiesAsync<ManagerInfo>(cmd);

                try
                {
                    string NEXT_STEP = string.Empty;
                    string STEP_NOW = string.Empty;
                    int STEP = 0;
                    foreach (StepTran row in dt)
                    {
                        bool check = false;
                        StepCondition? rowCondition = null;
                        if (row.STEP_TYPE != Job_Tran_Step_Type.START)
                        {
                            StepRecord? rowcopy = new();
                            if (STEP_NOW != row.STEP_ID)
                            {
                                if (dtCondition.Count > 0)
                                {
                                    if (argsStep != null && argsStep.applyRow != null)
                                    {
                                        List<StepCondition> listCondition = dtCondition.Where(c => c.FROM_STEP_ID == row.STEP_ID).ToList();
                                        foreach (StepCondition condition in listCondition)
                                        {
                                            if (!string.IsNullOrEmpty(condition.CONDITION_WHERE))
                                            {
                                                List<TableCondition> tblCon = JsonConvert.DeserializeObject<List<TableCondition>>(condition.CONDITION_WHERE) ?? new();
                                                TableCondition rCondition = tblCon.Where(c => c.TABLE_NAME == table).FirstOrDefault()!;
                                                if (rCondition != null)
                                                {
                                                    string Where = rCondition.WHERE;

                                                    check = EvalutionCondition(argsStep.applyRow, Where);
                                                    if (check)
                                                    {
                                                        rowCondition = condition;
                                                        break;
                                                    }
                                                }
                                            }
                                        }
                                        List<StepCondition> listToStep = dtCondition.Where(c => c.TO_STEP_ID == row.STEP_ID).ToList();
                                        foreach (StepCondition rToStep in listToStep)
                                        {
                                            check = EvalutionCondition(argsStep.applyRow, rToStep.CONDITION_WHERE);
                                            if (check)
                                            {
                                                string newType = SwichStepType(rToStep.JOB_TRAN_STATUS_ID);
                                                row.JOB_TRAN_STATUS_ID = rToStep.JOB_TRAN_STATUS_ID;
                                                row.STEP_TYPE = newType;
                                            }
                                        }
                                    }
                                }
                                if (NEXT_STEP == string.Empty)
                                {
                                    rowcopy = await GetNewRow(ftsmain, argsStep, rowcopy, dtEmp, row);
                                    if (rowcopy != null)
                                    {
                                        STEP = STEP + 1;
                                        STEP_NOW = row?.STEP_ID ?? string.Empty;
                                        rowcopy.STEP_ID = STEP;
                                        if (argsStep != null) {
                                            argsStep.STEP_NUM = STEP;
                                        }
                                        dm_step.Add(rowcopy);
                                    }
                                    if (rowCondition != null)
                                    {
                                        NEXT_STEP = rowCondition.TO_STEP_ID;
                                    }
                                }
                                else
                                {
                                    if (NEXT_STEP == row.STEP_ID)
                                    {
                                        rowcopy = await GetNewRow(ftsmain, argsStep, rowcopy, dtEmp, row);
                                        if (rowcopy != null)
                                        {
                                            STEP = STEP + 1;
                                            STEP_NOW = row.STEP_ID;
                                            rowcopy.STEP_ID = STEP;
                                            if (argsStep != null) {
                                                argsStep.STEP_NUM = STEP;
                                            }
                                            dm_step.Add(rowcopy);
                                        }
                                        if (rowCondition != null)
                                        {
                                            NEXT_STEP = rowCondition.TO_STEP_ID;
                                        }
                                        else
                                        {
                                            NEXT_STEP = string.Empty;
                                        }
                                    }
                                }

                            }
                            else
                            {
                                rowcopy = await GetNewRow(ftsmain, argsStep, rowcopy, dtEmp, row);
                                if (rowcopy != null)
                                {
                                    rowcopy.STEP_ID = STEP;
                                    if (argsStep != null)
                                    {
                                        argsStep.STEP_NUM = STEP;
                                    }
                                    dm_step.Add(rowcopy);
                                }
                            }

                        }
                        else if (row.STEP_TYPE == Job_Tran_Step_Type.START)
                        {
                            if (dtCondition.Count > 0)
                            {
                                if (argsStep != null && argsStep.applyRow != null)
                                {
                                    List<StepCondition> listCondition = dtCondition.Where(c => c.FROM_STEP_ID == row.STEP_ID).ToList();
                                    foreach (StepCondition condition in listCondition)
                                    {
                                        check = EvalutionCondition(argsStep.applyRow, condition.CONDITION_WHERE);
                                        rowCondition = condition;
                                        if (check)
                                        {
                                            if (NEXT_STEP == string.Empty)
                                            {
                                                if (rowCondition != null)
                                                {
                                                    NEXT_STEP = rowCondition.TO_STEP_ID;
                                                }
                                            }
                                        }
                                    }
                                    List<StepCondition> listToStep = dtCondition.Where(c => c.TO_STEP_ID == row.STEP_ID).ToList();
                                    foreach (StepCondition rToStep in listToStep)
                                    {
                                        check = EvalutionCondition(argsStep.applyRow, rToStep.CONDITION_WHERE);
                                        if (check)
                                        {
                                            string newType = SwichStepType(rToStep.JOB_TRAN_STATUS_ID);
                                            row.JOB_TRAN_STATUS_ID = rToStep.JOB_TRAN_STATUS_ID;
                                            row.STEP_TYPE = newType;
                                        }
                                    }
                                }
                            }

                        }
                        else if (row.STEP_TYPE == Job_Tran_Step_Type.END)
                        {
                            break;
                        }
                    }

                    StepTran? stepView = dt.Where(row => row.IS_VIEW == 1 && row.IS_APPROVED).FirstOrDefault();
                    if (stepView != null)
                    {
                        StepRecord? rowcopy = new();
                        rowcopy = await GetNewRow(ftsmain, argsStep, rowcopy, dtEmp, stepView);
                        if (rowcopy != null) {
                            rowcopy.JOB_TRAN_STATUS_ID = Job_Tran_Status_Const.VIEW;
                            rowcopy.STEP_ID = argsStep?.STEP_NUM ?? 0;
                            dm_step.Add(rowcopy);
                        }
                        
                    }
                }
                catch (Exception ex)
                {
                    string err = ex.Message;
                }
            }

            return dm_step;
        }
        #region Private
        private static async Task<StepRecord?> GetNewRow(FTSMain ftsmain, ArgsStep? argsStep, StepRecord? rowcopy, List<ManagerInfo> dtEmp, StepTran rowstep)
        {
            if (rowstep.IS_EMPTY_EMPLOYEE)
            {
                rowcopy = SetNewRow(argsStep, rowcopy, rowstep);
            }
            else
            {
                if (string.IsNullOrEmpty(rowstep.EMPLOYEE_ID))
                {
                    string pr_orgpos = rowstep.PR_ORGANIZATION_POSITION;
                    string position_id = rowstep.POSITION_ID; 
                    string Organization = pr_orgpos == string.Empty ? (argsStep?.PR_ORG_ID?? string.Empty) : pr_orgpos;

                    string sql = $@"SELECT EMPLOYEE_ID, EMPLOYEE_NAME, WORK_EMAIL FROM HR_EMPLOYEE_INFO_VIEW INFO
                                        INNER JOIN FUNCStringToTable(@POSITION_ID) Dstr on Dstr.DataStr = INFO.POSITION_ID 
                                        where INFO.PR_ORGANIZATION_ID = @PR_ORGANIZATION_ID and EMPLOYEE_STATUS_ID = 'DLV'";
                    DbCommand cmd = ftsmain.DbMain.CreateCommand(sql);
                    ftsmain.DbMain.AddParameter(cmd, "PR_ORGANIZATION_ID", DbType.String, Organization);
                    ftsmain.DbMain.AddParameter(cmd, "POSITION_ID", DbType.String, position_id);
                    List<ManagerInfo> tblEmp = await ftsmain.DbMain.LoadEntitiesAsync<ManagerInfo>(cmd);
                    if (tblEmp.Count > 0)
                    {
                        foreach (ManagerInfo rEmp in tblEmp)
                        {
                            rowcopy = SetNewRow(argsStep, rowcopy, rowstep);
                            if(rowcopy != null)
                            {
                                rowcopy.STEP_EMPLOYEE_ID = rEmp.EMPLOYEE_ID;
                                rowcopy.STEP_EMPLOYEE_NAME = rEmp.EMPLOYEE_NAME;
                                rowcopy.WORK_EMAIL = rEmp.WORK_EMAIL;
                            }
                            
                        }
                    }
                    else
                    {
                        rowcopy = null;
                    }
                }
                else
                {
                    List<string> listEmp = rowstep.EMPLOYEE_ID.Split(',').ToList();
                    foreach (string emp in listEmp)
                    {
                        ManagerInfo? rEmp = dtEmp.FirstOrDefault(x => x.EMPLOYEE_ID == emp);
                        if (rowstep.IS_EMPTY_EMPLOYEE)
                        {
                            rowcopy = SetNewRow(argsStep, rowcopy, rowstep);
                        }
                        else
                        {
                            if (rEmp != null)
                            {
                                if (rEmp.EMPLOYEE_STATUS_ID == "DLV")
                                {
                                    rowcopy = SetNewRow(argsStep, rowcopy, rowstep);
                                    if (rowcopy != null)
                                    {
                                        rowcopy.STEP_EMPLOYEE_ID = emp;
                                        rowcopy.STEP_EMPLOYEE_NAME = rEmp.EMPLOYEE_NAME;
                                        rowcopy.WORK_EMAIL = rEmp.WORK_EMAIL;
                                    }
                                }
                                else
                                {
                                    rowcopy = null;
                                }
                            }
                            else
                            {
                                rowcopy = null;
                            }
                        }
                    }
                }
            }

            return rowcopy;
        }
        private static StepRecord? SetNewRow(ArgsStep? argsStep, StepRecord? rowcopy, StepTran rowstep)
        {
            int STEP_NUM = argsStep?.STEP_NUM ?? 0;
            if (rowcopy != null)
            {
                rowcopy.EMPLOYEE_ID = argsStep?.EMPLOYEE_ID ?? string.Empty;
                rowcopy.JOB_TRAN_ID = argsStep?.JOB_TRAN_ID ?? string.Empty;
                rowcopy.STEP_ID = STEP_NUM;
                rowcopy.WORK_EMAIL = rowstep?.WORK_EMAIL ?? string.Empty;
                rowcopy.JOB_TRAN_STATUS_ID = rowstep?.JOB_TRAN_STATUS_ID ?? string.Empty;
                if ((rowstep?.IS_VIEW ?? 0) == 1)
                {
                    rowcopy.STEP_ID = STEP_NUM - 1;
                    rowcopy.JOB_TRAN_STATUS_ID = Job_Tran_Status_Const.VIEW;
                }
                rowcopy.EFFECTIVE_DATE = DateTime.Today;
                rowcopy.EXPIRE_DATE = new DateTime(9999, 12, 31, 0, 0, 0, 000);
                rowcopy.IS_OVER_STEP = rowstep?.IS_OVER_STEP ?? false;
                rowcopy.IS_DEFAUT = true;
                rowcopy.IS_LINE_MANAGER = false;
                rowcopy.GROUP_MANAGER_ID = "";
                rowcopy.LIST_EMPLOYEE_ID = "";
                rowcopy.IS_AUTHORIZED = rowstep?.IS_AUTHORIZED ?? false;
                rowcopy.STATUS_AUTHORIZED = rowstep?.STATUS_AUTHORIZED ?? string.Empty;
                rowcopy.ACTIVE = rowstep?.IS_ACTIVE ?? false;
                rowcopy.IS_SEND_EMAIL = rowstep?.IS_SEND_EMAIL ?? false;
                rowcopy.IS_SEND_FCM = rowstep?.IS_SEND_FCM ?? false;
                rowcopy.IS_ZALO = rowstep?.IS_ZALO ?? false;
                rowcopy.IS_WECOM = rowstep?.IS_WECOM ?? false;
                rowcopy.LIST_EMAIL_CC = rowstep?.LIST_EMAIL_CC ?? string.Empty;
                rowcopy.IS_ATTACH_FILE = rowstep?.IS_ATTACH_FILE ?? false;
                rowcopy.PR_ORGANIZATION_ID = argsStep?.PR_ORG_ID ?? string.Empty;
                rowcopy.POSITION_ID = argsStep?.POSITION_ID ?? string.Empty;
                rowcopy.STEP_EMPLOYEE_ID = string.Empty;
                rowcopy.STEP_EMPLOYEE_NAME = string.Empty;
            }
            return rowcopy;
        }
        private static bool EvalutionCondition(IDictionary<string, object> row, string condition)
        {
            var conditions = Regex.Split(condition.Trim(), @"\s*OR\s*|[;,]\s*");
            foreach (var c in conditions)
            {
                if (!CheckCondition(row, c))
                    return false;
            }
            return true;
        }
        private static bool CheckCondition(IDictionary<string, object> row, dynamic orCon)
        {
            ParsedRule rule = RuleParser.Parse(orCon);
            if (!row.TryGetValue(rule.Field, out var val) || val == null)
                return false;

            string left = val.ToString()!;
            string right = rule.Value;

            switch (rule.Operator)
            {
                case "=":
                    return left == right;

                case "≠":
                    return left != right;

                case ">":
                    return double.TryParse(left, out var l1)
                        && double.TryParse(right, out var r1)
                        && l1 > r1;

                case "<":
                    return double.TryParse(left, out var l2)
                        && double.TryParse(right, out var r2)
                        && l2 < r2;

                case ">=":
                    return double.TryParse(left, out var l3)
                        && double.TryParse(right, out var r3)
                        && l3 >= r3;

                case "<=":
                    return double.TryParse(left, out var l4)
                        && double.TryParse(right, out var r4)
                        && l4 <= r4;
            }

            return false;
        }
        private static string SwichStepType(string JOB_TRAN_STATUS_ID)
        {
            string Type_Job = "";
            switch (JOB_TRAN_STATUS_ID)
            {
                case "INIT":
                    Type_Job = Job_Tran_Step_Type.START;
                    break;
                case "CHECKED":
                    Type_Job = Job_Tran_Step_Type.RUN;
                    break;
                case "CANCEL":
                    Type_Job = Job_Tran_Step_Type.END;
                    break;
                case "VIEW":
                    Type_Job = Job_Tran_Step_Type.END;
                    break;
                case "ACC_ACCEPT":
                    Type_Job = Job_Tran_Step_Type.RUN;
                    break;
                case "SUBMIT":
                    Type_Job = Job_Tran_Step_Type.RUN;
                    break;
                case "ACCEPT":
                    Type_Job = Job_Tran_Step_Type.END;
                    break;
                case "APPROVED":
                    Type_Job = Job_Tran_Step_Type.END;
                    break;
                default:
                    break;
            }
            return Type_Job;
        }

        #endregion
    }
}
