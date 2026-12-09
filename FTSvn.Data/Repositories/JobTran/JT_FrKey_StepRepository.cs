using FTSvn.Data.Entities.JobTran;
using Main;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FTSvn.Data.Entities.Hrm.Hr;
using Main.Dtos;
using static FTSvn.Data.Repositories.Hrm.Hr.Hr_Employee_Info_ViewRepository;
using Share.JobTran;
using Main.Extensions;

namespace FTSvn.Data.Repositories.JobTran
{
    public interface IJT_FrKey_StepRepository : IRepository<JT_FrKey_Step> {
        Task<Guid> RenderFrkeyStep(JT_FrKey_Step row);
        Task<PageView<NextStepDto>> GetNextStepAsync(Dictionary<string, object>? parameters = null);
        Task<List<JT_FrKey_StepModel>> GetDataByHash(string hashlist);
        Task<List<FrKey_Step>> GetListStepById(Guid id);
    }
    public class JT_FrKey_StepRepository : Repository<JT_FrKey_Step>, IJT_FrKey_StepRepository
    {
        public JT_FrKey_StepRepository(FTSMain FtsMain) : base(FtsMain) {}

        public async Task<Guid> RenderFrkeyStep(JT_FrKey_Step row)
        {
            Guid fr_key_step = Guid.Empty;
            var entities = new List<JT_FrKey_Step>();
            if (string.IsNullOrEmpty(TableName))
            {
                throw new Exception("TableName is not defined.");
            }
            if(row == null) {
                throw new Exception("row is null.");
            }
            if (string.IsNullOrEmpty(row.JOB_TRAN_ID)) {
                throw new Exception("JOB_TRAN_ID is null");
            }
            if (string.IsNullOrEmpty(row.LIST_STEP)) {
                throw new Exception("LIST_STEP is null");
            }
            if(row.FR_KEY_STEP == Guid.Empty)
            {
                row.FR_KEY_STEP = Guid.NewGuid();
            }
            // 1. Định nghĩa SQL
            string sql = $"SELECT TOP 1 FR_KEY_STEP FROM {TableName} WHERE JOB_TRAN_ID=@JOB_TRAN_ID AND LIST_STEP = @LIST_STEP ";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "JOB_TRAN_ID", DbType.String, row!.JOB_TRAN_ID);
            _ftsMain.DbMain.AddParameter(cmd, "LIST_STEP", DbType.String, row!.LIST_STEP);
            object? value = await _ftsMain.DbMain.ExecuteScalarAsync(cmd);
            if(value != null)
            {
                fr_key_step = Guid.Parse(value.ToString()!);
            }
            else
            {
               int r = await this.Insert(row);
               fr_key_step = row.FR_KEY_STEP;
            }
            return fr_key_step;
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
                string idlist = (parameters.TryGetValue("idlist", out object? prkey_list) && prkey_list != null)
                    ? prkey_list.ToString()!
                    : string.Empty;
                string Status = (parameters.TryGetValue("Status", out object? status) && status != null)
                    ? status.ToString()!
                    : string.Empty;
                wheresql += $@"
                    {this.GetSqlIdList(idlist)}
                    WHERE 1=1
                ";
                _ftsMain.DbMain.AddParameter(cmd, "PR_KEY_STR", DbType.String, idlist);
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
        public override async Task<List<JT_FrKey_Step>> GetPagingAsync<JT_FrKey_Step>(Dictionary<string, object>? parameters = null)
        {
            try
            {
                List<JT_FrKey_Step> entities = new List<JT_FrKey_Step>();
                if (string.IsNullOrEmpty(TableName))
                {
                    throw new Exception("TableName is not defined.");
                }
                var getCommand = await GetConditions(parameters);
                // 1. Định nghĩa SQL
                string sql = @$"
                    SELECT DISTINCT 
                        ROW_NUMBER() OVER (ORDER BY {TableName}.{IdField} ASC) AS STT,
                        {TableName}.*
                    FROM {TableName}
                ";
                // 2. Thực hiện Phân trang và Lấy dữ liệu
                // SQL OFFSET/FETCH (Cần có ORDER BY để hoạt động)
                string orderByClause = $" ORDER BY {TableName}.{IdField} ASC ";
                string pagingSql = $"{sql} {getCommand.sqlClause} {orderByClause} " +
                                   $"OFFSET @SKIP ROWS FETCH NEXT @TAKE ROWS ONLY";
                DbCommand cmd = getCommand.cmd;
                cmd.CommandText = pagingSql;
                // Tải dữ liệu bằng hàm chung
                entities = await _ftsMain.DbMain.LoadEntitiesAsync<JT_FrKey_Step>(cmd);
                return entities;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<PageView<NextStepDto>> GetNextStepAsync(Dictionary<string, object>? parameters = null)
        {
            try
            {
                if (string.IsNullOrEmpty(TableName))
                {
                    throw new Exception("TableName is not defined.");
                }
                string sqlClause = string.Empty;


                if (parameters == null)
                {
                    parameters = new Dictionary<string, object>();
                }
                Guid frkeyStep = parameters!.GetValue<Guid>("frkeyStep", Guid.Empty);
                int? stepId = parameters!.GetValue<int>("stepId", 0);
                //Guid frkeyStep = parameters.TryGetValue("frkeyStep", out object? frkeystep) && frkeystep is Guid g ? g: Guid.Empty;
                //int? stepId = parameters.TryGetValue("StepId", out object? stepObj) && stepObj is int s ? s: null;

                DbCommand cmd = _ftsMain.DbMain.CreateCommand("");
                _ftsMain.DbMain.AddParameter(cmd, "FR_KEY_STEP", DbType.Guid, frkeyStep);
                if(stepId != null)
                {
                    sqlClause = $@" AND js.STEP_ID = @STEP_ID ";
                    _ftsMain.DbMain.AddParameter(cmd, "STEP_ID", DbType.Int32, stepId.Value);
                }

                string sql = $@" 
                    SELECT DISTINCT
	                    js.STEP_EMPLOYEE_ID AS EMPLOYEE_ID,
                        e.EMPLOYEE_NAME AS EMPLOYEE_NAME,
                        js.STEP_ID,
                        js.JOB_TRAN_STATUS_ID,
                        js.IS_OVER_STEP,
                        js.IS_DEFAUT,
                        js.IS_AUTHORIZED,
                        js.STATUS_AUTHORIZED,
                        js.ACTIVE
                    FROM {TableName} jf
                    CROSS APPLY OPENJSON(jf.LIST_STEP)
                    WITH (
	                    STEP_EMPLOYEE_ID NVARCHAR(20),
                        STEP_ID INT,
                        JOB_TRAN_STATUS_ID NVARCHAR(20),
                        IS_OVER_STEP BIT,
                        IS_DEFAUT BIT,
                        IS_AUTHORIZED BIT,
                        STATUS_AUTHORIZED NVARCHAR(100),
                        ACTIVE BIT
                    ) js
                    LEFT JOIN HR_EMPLOYEE_INFO e ON e.EMPLOYEE_ID = js.STEP_EMPLOYEE_ID
                    WHERE jf.FR_KEY_STEP = @FR_KEY_STEP {sqlClause} 
                ";

                List<NextStepDto> Items = new List<NextStepDto>();
                cmd.CommandText = sql;

                // Tải dữ liệu bằng hàm chung
                Items = await _ftsMain.DbMain.LoadEntitiesAsync<NextStepDto>(cmd);

                return new PageView<NextStepDto>
                {
                    Total = Items.Count,
                    Items = Items,
                    SelectedItems = Items
                };
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<JT_FrKey_StepModel>> GetDataByHash(string hashlist)
        {
            string sql = $@"select * from {this.TableName} where DATA_HASH IN (select DataStr from dbo.FUNCSplitToTable(@DATA_HASH_STR)) ";

            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "DATA_HASH_STR", DbType.String, hashlist);
            List<JT_FrKey_StepModel> Items = await _ftsMain.DbMain.LoadEntitiesAsync<JT_FrKey_StepModel>(cmd);
            return Items;
        }

        public async Task<List<FrKey_Step>> GetListStepById(Guid id)
        {
            string sql = $@"
                SELECT
                    s.STEP_ID,
                    s.STEP_EMPLOYEE_ID,
                    s.JOB_TRAN_STATUS_ID,
                    CAST(ISNULL(TRY_CAST(s.IS_OVER_STEP   AS BIT), 0) AS INT) AS IS_OVER_STEP,
                    CAST(ISNULL(TRY_CAST(s.IS_DEFAUT      AS BIT), 0) AS INT) AS IS_DEFAUT,
                    CAST(ISNULL(TRY_CAST(s.IS_AUTHORIZED  AS BIT), 0) AS INT) AS IS_AUTHORIZED,
                    s.STATUS_AUTHORIZED,
                    CAST(ISNULL(TRY_CAST(s.ACTIVE         AS BIT), 0) AS INT) AS ACTIVE,
                    CAST(ISNULL(TRY_CAST(s.IS_REQUIRE     AS BIT), 0) AS INT) AS IS_REQUIRE,
                    CAST(ISNULL(TRY_CAST(s.IS_SEND_EMAIL  AS BIT), 0) AS INT) AS IS_SEND_EMAIL,
                    CAST(ISNULL(TRY_CAST(s.IS_SEND_FCM    AS BIT), 0) AS INT) AS IS_SEND_FCM,
                    CAST(ISNULL(TRY_CAST(s.IS_ZALO        AS BIT), 0) AS INT) AS IS_ZALO,
                    CAST(ISNULL(TRY_CAST(s.IS_WECOM       AS BIT), 0) AS INT) AS IS_WECOM,
                    s.LIST_EMAIL_CC,
                    CAST(ISNULL(TRY_CAST(s.IS_ATTACH_FILE AS BIT), 0) AS INT) AS IS_ATTACH_FILE,
                    ISNULL(emp.EMPLOYEE_NAME, N'') AS STEP_EMPLOYEE_NAME
                FROM dbo.JOB_TRAN_FRKEY_STEP AS jts
                CROSS APPLY OPENJSON(jts.LIST_STEP)
                WITH (
                    STEP_ID             INT            '$.STEP_ID',
                    STEP_EMPLOYEE_ID    NVARCHAR(20)   '$.STEP_EMPLOYEE_ID',
                    JOB_TRAN_STATUS_ID  NVARCHAR(20)   '$.JOB_TRAN_STATUS_ID',
                    IS_OVER_STEP        NVARCHAR(6)    '$.IS_OVER_STEP',
                    IS_DEFAUT           NVARCHAR(6)    '$.IS_DEFAUT',
                    IS_AUTHORIZED       NVARCHAR(6)    '$.IS_AUTHORIZED',
                    STATUS_AUTHORIZED   NVARCHAR(200)  '$.STATUS_AUTHORIZED',
                    ACTIVE              NVARCHAR(6)    '$.ACTIVE',
                    IS_REQUIRE          NVARCHAR(6)    '$.IS_REQUIRE',
                    IS_SEND_EMAIL       NVARCHAR(6)    '$.IS_SEND_EMAIL',
                    IS_SEND_FCM         NVARCHAR(6)    '$.IS_SEND_FCM',
                    IS_ZALO             NVARCHAR(6)    '$.IS_ZALO',
                    IS_WECOM            NVARCHAR(6)    '$.IS_WECOM',
                    LIST_EMAIL_CC       NVARCHAR(MAX)  '$.LIST_EMAIL_CC',
                    IS_ATTACH_FILE      NVARCHAR(6)    '$.IS_ATTACH_FILE'
                ) AS s
                LEFT JOIN dbo.HR_EMPLOYEE_INFO AS emp
                    ON s.STEP_EMPLOYEE_ID = emp.EMPLOYEE_ID
                WHERE jts.FR_KEY_STEP = @FR_KEY_STEP;
            ";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "FR_KEY_STEP", DbType.Guid, id);
            var Items = await _ftsMain.DbMain.LoadEntitiesAsync<FrKey_Step>(cmd);
            
            return Items;
        }

    }
}
