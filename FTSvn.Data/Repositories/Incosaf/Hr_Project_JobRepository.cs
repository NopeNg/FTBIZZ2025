using FTSvn.Data.Entities.Hrm.Hr;
using FTSvn.Data.Entities.Incosaf;
using FTSvn.Data.Entities.JobTran;
using FTSvn.Data.Repositories.JobTran;
using Main;
using Main.Dtos;
using Main.Extensions;
using Main.Utilities;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using Share.Auth;
using Share.Hrm.DM;
using Share.Hrm.Hr;
using Share.Incosaf;
using Share.JobTran;
using Share.Utilities;
using System.Data;
using System.Data.Common;

namespace FTSvn.Data.Repositories.Incosaf
{
    public class Hr_Project_JobRepository : Repository<Hr_Project_Job>, IHr_Project_JobRepository
    {
        private readonly IJob_Tran_StepRepository _jobTranStepRepo;
        private readonly IJob_TransactionRepository _jobTranRepo;
        public Hr_Project_JobRepository(FTSMain ftsMain, IJob_Tran_StepRepository jobTranStepRepo, IJob_TransactionRepository jobTranRepo) : base(ftsMain)
        {
            _jobTranStepRepo = jobTranStepRepo;
            _jobTranRepo = jobTranRepo;
        }

        public async Task<PageView<TView>> GetProvincesPagingAsync<TView>(GridRequest request) where TView : class
        {
            string provinceId = request.Param.GetValue<string>("ProvinceId", string.Empty);
            string filterlike = request.Param.GetValue<string>("FilterLike", string.Empty);

            SqlDbCommand getCommand = await request.Where<TView>(_ftsMain, (sqlCommand) =>
            {
                string wheresql = $@" WHERE ACTIVE = 1 ";
                if (!string.IsNullOrWhiteSpace(provinceId))
                {
                    wheresql += @" AND PROVINCE_ID = @PROVINCE_ID";
                }
                if (!string.IsNullOrWhiteSpace(filterlike))
                {
                    wheresql += $" AND {request.Table}.PROVINCE_NAME like @LIKE_PROVINCE_NAME ";
                }
                sqlCommand.sqlClause = wheresql;
                _ftsMain.DbMain.AddParameter(sqlCommand.cmd, "PROVINCE_ID", DbType.String, provinceId);
                _ftsMain.DbMain.AddParameter(sqlCommand.cmd, "LIKE_PROVINCE_NAME", DbType.String, $"%{filterlike}%");
            });

            int TotalRecord = await request.CountAsync<TView>(_ftsMain, getCommand);
            var items = await request.PagingAsync<TView>(_ftsMain, getCommand);
            return new PageView<TView>
            {
                Total = TotalRecord,
                Items = items
            };
        }
        public async Task<PageView<TView>> GetDistrictsPagingAsync<TView>(GridRequest request) where TView : class
        {
            string versionId = request.Param.GetValue<string>("VersionId", string.Empty);
            string provinceId = request.Param.GetValue<string>("ProvinceId", string.Empty);
            string districtId = request.Param.GetValue<string>("DistrictId", string.Empty);
            string filterlike = request.Param.GetValue<string>("FilterLike", string.Empty);
            if (versionId == "02")
            {
                return new PageView<TView>
                {
                    Total = 0,
                    Items = new List<TView>()
                };
            }
            
            request.Table = "DM_DISTRICTS";
            SqlDbCommand getCommand = await request.Where<TView>(_ftsMain, (sqlCommand) =>
            {
                string wheresql = (versionId == "02") ? $@" WHERE 1=0 " : $@" WHERE ACTIVE = 1 ";
                
                if (!string.IsNullOrWhiteSpace(provinceId))
                {
                    wheresql += @" AND PROVINCE_ID = @PROVINCE_ID";
                }
                if (!string.IsNullOrWhiteSpace(districtId))
                {
                    wheresql += @" AND DISTRICT_ID = @DISTRICT_ID";
                }
                if (!string.IsNullOrWhiteSpace(filterlike))
                {
                    wheresql += $" AND {request.Table}.DISTRICT_NAME like @LIKE_DISTRICT_NAME ";
                }
                _ftsMain.DbMain.AddParameter(sqlCommand.cmd, "PROVINCE_ID", DbType.String, provinceId);
                _ftsMain.DbMain.AddParameter(sqlCommand.cmd, "DISTRICT_ID", DbType.String, districtId);
                _ftsMain.DbMain.AddParameter(sqlCommand.cmd, "LIKE_DISTRICT_NAME", DbType.String, $"%{filterlike}%");
                sqlCommand.sqlClause = wheresql;
            });
            int totalRecord = await request.CountAsync<TView>(_ftsMain, getCommand);
            var items = await request.PagingAsync<TView>(_ftsMain, getCommand);

            return new PageView<TView>
            {
                Total = totalRecord,
                Items = items
            };
        }

        public async Task<PageView<TView>> GetCommunesPagingAsync<TView>(GridRequest request) where TView : class
        {
            string versionId = request.Param.GetValue<string>("VersionId", string.Empty);
            string provinceId = request.Param.GetValue<string>("ProvinceId", string.Empty);
            string districtId = request.Param.GetValue<string>("DistrictId", string.Empty);
            string communesId = request.Param.GetValue<string>("CommunesId", string.Empty);
            string filterlike = request.Param.GetValue<string>("FilterLike", string.Empty);
            SqlDbCommand getCommand = await request.Where<TView>(_ftsMain, (sqlCommand) =>
            {
                string wheresql = $@" LEFT JOIN DM_DISTRICTS on DM_DISTRICTS.DISTRICT_ID = {request.Table}.DISTRICT_ID ";
                wheresql += $@" WHERE {request.Table}.ACTIVE = 1 ";
                if (!string.IsNullOrWhiteSpace(provinceId)) {
                    wheresql += @" AND DM_DISTRICTS.PROVINCE_ID = @PROVINCE_ID ";
                }
                if (!string.IsNullOrWhiteSpace(districtId)) {
                    wheresql += $@" AND {request.Table}.DISTRICT_ID = @DISTRICT_ID ";
                }
                if (!string.IsNullOrWhiteSpace(communesId)) {
                    wheresql += $" AND {request.Table}.COMMUNES_ID = @COMMUNES_ID ";
                }
                if (!string.IsNullOrWhiteSpace(filterlike))
                {
                    wheresql += $" AND {request.Table}.COMMUNES_NAME like @LIKE_COMMUNES_NAME ";
                }
                _ftsMain.DbMain.AddParameter(sqlCommand.cmd, "PROVINCE_ID", DbType.String, provinceId.Trim());
                _ftsMain.DbMain.AddParameter(sqlCommand.cmd, "DISTRICT_ID", DbType.String, districtId.Trim());
                _ftsMain.DbMain.AddParameter(sqlCommand.cmd, "COMMUNES_ID", DbType.String, communesId.Trim());
                _ftsMain.DbMain.AddParameter(sqlCommand.cmd, "LIKE_COMMUNES_NAME", DbType.String, $"%{filterlike}%");
                sqlCommand.sqlClause = wheresql;
            });
            int totalRecord = await request.CountAsync<TView>(_ftsMain, getCommand);
            var items = await request.PagingAsync<TView>(_ftsMain, getCommand);
            return new PageView<TView> 
            { 
                Total = totalRecord, 
                Items = items 
            };
        }
        public async Task<PageView<TView>> GetCommunesNewPagingAsync<TView>(GridRequest request) where TView : class
        {
            string versionId = request.Param.GetValue<string>("VersionId", string.Empty);
            string provinceId = request.Param.GetValue<string>("ProvinceId", string.Empty);
            string communesId = request.Param.GetValue<string>("CommunesId", string.Empty);
            string filterlike = request.Param.GetValue<string>("FilterLike", string.Empty);
            SqlDbCommand getCommand = await request.Where<TView>(_ftsMain, (sqlCommand) =>
            {
                string wheresql = $@" WHERE {request.Table}.ACTIVE = 1 ";
                if (!string.IsNullOrWhiteSpace(provinceId))
                {
                    wheresql += $@" AND {request.Table}.PROVINCE_ID = @PROVINCE_ID ";
                }
                if (!string.IsNullOrWhiteSpace(communesId))
                {
                    wheresql += $" AND {request.Table}.COMMUNES_ID = @COMMUNES_ID ";
                }
                if (!string.IsNullOrWhiteSpace(filterlike))
                {
                    wheresql += $" AND {request.Table}.COMMUNES_NAME like @LIKE_COMMUNES_NAME ";
                }
                _ftsMain.DbMain.AddParameter(sqlCommand.cmd, "PROVINCE_ID", DbType.String, provinceId.Trim());
                _ftsMain.DbMain.AddParameter(sqlCommand.cmd, "COMMUNES_ID", DbType.String, communesId.Trim());
                _ftsMain.DbMain.AddParameter(sqlCommand.cmd, "LIKE_COMMUNES_NAME", DbType.String, $"%{filterlike.Trim()}%");
                sqlCommand.sqlClause = wheresql;
            });
            int totalRecord = await request.CountAsync<TView>(_ftsMain, getCommand);
            var items = await request.PagingAsync<TView>(_ftsMain, getCommand);
            return new PageView<TView>
            {
                Total = totalRecord,
                Items = items
            };
        }

        public async Task<PageView<TView>> GetEmployeeFilterAsync<TView>(GridRequest request) where TView : class
        {
            string list_child_org_id = request.Param.GetValue<string>("list_child_org_id", string.Empty);

            SqlDbCommand getCommand = await request.Where<TView>(_ftsMain, (sqlCommand) =>
            {
                string wheresql = $@" WHERE {request.Table}.ACTIVE = 1 ";
                if (!string.IsNullOrWhiteSpace(list_child_org_id))
                {
                    wheresql += $@" AND {request.Table}.PR_ORGANIZATION_ID_NOW IN ({list_child_org_id}) ";
                } 
                sqlCommand.sqlClause = wheresql;
            });
            int totalRecord = await request.CountAsync<TView>(_ftsMain, getCommand);
            var items = await request.PagingAsync<TView>(_ftsMain, getCommand);
            return new PageView<TView>
            {
                Total = totalRecord,
                Items = items
            };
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

        // 1. GET LIST CUSTOMER
        // Lấy danh sách khách hàng
        public async Task<List<List_CustommerModel>> GetListCustommerAsync(int skip, int take, string find, string orgShortName)
        {
            find ??= string.Empty;
            orgShortName ??= string.Empty;
            string sql = @"
                SELECT * FROM INFCMS_CUSTOMER_VIEW
                WHERE 
                    (
                        (@MaKH = '' OR MaKH LIKE '%' + ISNULL(@MaKH, MaKH) + '%')
                        OR  
                        (@NAME = '' OR Name LIKE '%' + ISNULL(@NAME, Name) + '%')
                    )
                    AND (@BRANCH = '' OR Branch = @BRANCH)
                ORDER BY Id
                OFFSET @SKIP ROWS
                FETCH NEXT @TAKE ROWS ONLY ";

            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "SKIP", DbType.Int32, skip);
            _ftsMain.DbMain.AddParameter(cmd, "TAKE", DbType.Int32, take <= 0 ? 50 : take);
            _ftsMain.DbMain.AddParameter(cmd, "MaKH", DbType.String, find);
            _ftsMain.DbMain.AddParameter(cmd, "NAME", DbType.String, find);
            _ftsMain.DbMain.AddParameter(cmd, "BRANCH", DbType.String, orgShortName);
            return await _ftsMain.DbMain.LoadEntitiesAsync<List_CustommerModel>(cmd);
        }

        // 2. GET LIST CONTRACT
        // Lấy danh sách hợp đồng của một khách hàng
        public async Task<List<List_ContractModel>> GetListContractAsync(int skip, int take, string find, int customerId)
        {
            find ??= string.Empty;

            string sql = @"
                SELECT Id, Name, Value, SignDate, customer_Id, MaHD  
                FROM INFCMS_CONTRACT_VIEW
                WHERE 
                    (
                        (@MaHD = '' OR MaHD LIKE '%' + ISNULL(@MaHD,MaHD) + '%')
                        OR  
                        (@NAME = '' OR Name LIKE '%' + ISNULL(@NAME,Name) + '%')
                    )
                    AND customer_Id = @CUSTOMER_ID
                ORDER BY CreateDate DESC
                OFFSET @SKIP ROWS
                FETCH NEXT @TAKE ROWS ONLY";

            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "SKIP", DbType.Int32, skip);
            _ftsMain.DbMain.AddParameter(cmd, "TAKE", DbType.Int32, take <= 0 ? 50 : take);
            _ftsMain.DbMain.AddParameter(cmd, "MaHD", DbType.String, find);
            _ftsMain.DbMain.AddParameter(cmd, "NAME", DbType.String, find);
            _ftsMain.DbMain.AddParameter(cmd, "CUSTOMER_ID", DbType.Int32, customerId);

            return await _ftsMain.DbMain.LoadEntitiesAsync<List_ContractModel>(cmd);
        }
        // 4 GET PROJECT INFO
        // Lấy danh sách công việc/kế hoạch dự án
        public async Task<List<Hr_Project_JobModel>> GetProjectInfoAsync(string find, string employeeId, DateTime startDate, DateTime endDate, int skip, int take, string prOrganizationId, bool isViewAll)
        {
            find ??= string.Empty;
            prOrganizationId ??= string.Empty;
            employeeId ??= string.Empty;
            string sql = @"
                SELECT HR_PROJECT_JOB.*,F0.EMPLOYEE_NAME, 
                    COALESCE(DM_PROVINCES.PROVINCE_NAME, DM_PROVINCES_NEW.PROVINCE_NAME) AS PROVINCE_NAME,
                    DM_DISTRICTS.DISTRICT_NAME, 
                    COALESCE(DM_COMMUNES.COMMUNES_NAME, DM_COMMUNES_NEW.COMMUNES_NAME) AS COMMUNES_NAME, 
                    ORG.PR_ORGANIZATION_NAME,AS3.LIST_ASSET_ID,
                       ISNULL(FILE_ATTACH.FILE_COUNT, 0) AS FILE_COUNT,
                       CASE WHEN HR_PROJECT_JOB.PR_ORGANIZATION_ID IN (
                           SELECT DataStr FROM dbo.FUNCStringToTable((
                               SELECT LIST_PR_ORGANIZATION_ID FROM DM_PROJECT_JOB_PERMISSION WHERE EMPLOYEE_ID = @EMPLOYEE_ID))
                       ) OR @EMPLOYEE_ID = HR_PROJECT_JOB.EMPLOYEE_ID
                       THEN 1 ELSE 0 END AS IS_VIEW_DETAIL
                FROM HR_PROJECT_JOB
                LEFT JOIN HR_EMPLOYEE_INFO F0 ON F0.EMPLOYEE_ID = HR_PROJECT_JOB.EMPLOYEE_ID
                LEFT JOIN DM_PROVINCES ON (ADDRESS_VERSION_ID IS NULL OR ADDRESS_VERSION_ID = '' OR ADDRESS_VERSION_ID = '01') AND HR_PROJECT_JOB.PROVINCE_ID = DM_PROVINCES.PROVINCE_ID
                LEFT JOIN DM_PROVINCES_NEW ON ADDRESS_VERSION_ID = '02' AND HR_PROJECT_JOB.PROVINCE_ID = DM_PROVINCES_NEW.PROVINCE_ID
                LEFT JOIN DM_DISTRICTS ON DM_DISTRICTS.DISTRICT_ID = HR_PROJECT_JOB.DISTRICT_ID
                LEFT JOIN DM_COMMUNES ON (ADDRESS_VERSION_ID IS NULL OR ADDRESS_VERSION_ID = '' OR ADDRESS_VERSION_ID = '01') AND HR_PROJECT_JOB.COMMUNES_ID = DM_COMMUNES.COMMUNES_ID
                LEFT JOIN DM_COMMUNES_NEW ON ADDRESS_VERSION_ID = '02' AND HR_PROJECT_JOB.COMMUNES_ID = DM_COMMUNES_NEW.COMMUNES_ID
                LEFT JOIN DM_PR_HR_ORGANIZATION ORG ON ORG.PR_ORGANIZATION_ID = HR_PROJECT_JOB.PR_ORGANIZATION_ID
                OUTER APPLY (
                    SELECT COUNT(*) AS FILE_COUNT 
                    FROM JOB_TRAN_FILE_ATTACH 
                    WHERE FR_KEY_REFERENCE = HR_PROJECT_JOB.JOB_ID 
                      AND JOB_TRAN_ID = HR_PROJECT_JOB.JOB_TRAN_ID
                ) FILE_ATTACH
                LEFT JOIN (
                    SELECT DISTINCT AS2.JOB_ID,
                           SUBSTRING((
                               SELECT ',' + AS1.ASSET_ID AS [text()]
                               FROM AS_ASSET_RQ_DETAIL AS1
                               WHERE AS1.JOB_ID = AS2.JOB_ID
                               ORDER BY AS1.JOB_ID
                               FOR XML PATH ('')
                           ), 2, 1000) AS LIST_ASSET_ID
                    FROM AS_ASSET_RQ_DETAIL AS2
                ) AS AS3 ON AS3.JOB_ID = HR_PROJECT_JOB.JOB_ID
                WHERE (HR_PROJECT_JOB.JOB_DAY_START_PLAN BETWEEN @START_DATE AND @END_DATE)
                  AND (
                      @FIND = '' 
                      OR F0.EMPLOYEE_NAME LIKE '%' + @FIND + '%'
                      OR HR_PROJECT_JOB.JOB_NAME LIKE '%' + @FIND + '%'
                      OR HR_PROJECT_JOB.CUS_NAME LIKE '%' + @FIND + '%'
                      OR HR_PROJECT_JOB.JOB_CONTENT LIKE '%' + @FIND + '%'
                  )";

            if (!string.IsNullOrEmpty(prOrganizationId))
            {
                sql += @" AND @PR_ORGANIZATION_ID IN (
                              SELECT DataStr FROM dbo.FUNCStringToTable(ORG.PR_LIST_PARENT_ORGANIZATION_ID)
                          )";
            }
            else if (isViewAll)
            {
                sql += @" AND HR_PROJECT_JOB.PR_ORGANIZATION_ID IN (
                              SELECT DataStr FROM dbo.FUNCStringToTable((
                                  SELECT LIST_PR_ORGANIZATION_ID FROM DM_PROJECT_JOB_PERMISSION WHERE EMPLOYEE_ID = @EMPLOYEE_ID
                              ))
                              UNION
                              SELECT DataStr AS PR_ORGANIZATION_ID FROM dbo.FUNCStringToTable((
                                  SELECT REPLACE(ORG.HR_LIST_CHILD_ORGANIZATION_ID, '''', '') 
                                  FROM HR_EMPLOYEE_INFO INFO
                                  LEFT JOIN DM_PR_HR_ORGANIZATION ORG ON ORG.PR_ORGANIZATION_ID = INFO.PR_ORGANIZATION_ID_NOW
                                  WHERE EMPLOYEE_ID = @EMPLOYEE_ID
                              ))
                          )";
            }
            else
            {
                sql += " AND HR_PROJECT_JOB.EMPLOYEE_ID = @EMPLOYEE_ID";
            }
            sql += @" ORDER BY HR_PROJECT_JOB.JOB_DAY_START_PLAN DESC
                      OFFSET @SKIP ROWS
                      FETCH NEXT @TAKE ROWS ONLY";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "START_DATE", DbType.DateTime, startDate.Start());
            _ftsMain.DbMain.AddParameter(cmd, "END_DATE", DbType.DateTime, endDate.End());
            _ftsMain.DbMain.AddParameter(cmd, "FIND", DbType.String, find);
            _ftsMain.DbMain.AddParameter(cmd, "EMPLOYEE_ID", DbType.String, employeeId);
            _ftsMain.DbMain.AddParameter(cmd, "PR_ORGANIZATION_ID", DbType.String, prOrganizationId);
            _ftsMain.DbMain.AddParameter(cmd, "SKIP", DbType.Int32, skip);
            _ftsMain.DbMain.AddParameter(cmd, "TAKE", DbType.Int32, take <= 0 ? 50 : take);
            List<Hr_Project_JobModel> items = await _ftsMain.DbMain.LoadEntitiesAsync<Hr_Project_JobModel>(cmd);
            return items;
        }

        // 7 GET JOB TRANSACTION
        public async Task<List<Job_TransactionModel>> GetJobTransactionAsync(string jobTranId, DateTime startDate, DateTime endDate, int skip, int take)
        {
            jobTranId ??= string.Empty;
            string sql = @"
                SELECT JT.PR_KEY, JT.FR_KEY, JT.JOB_TRAN_ID, JT.JOB_TRAN_DATE, JT.JOB_TRAN_STATUS_ID,
                       JT.EMPLOYEE_ID, JT.EMPLOYEE_ID_ASSIGN, JT.EMPLOYEE_ID_ASSIGN_LIST,
                       JT.PR_ORGANIZATION_ID, JT.JOB_COMMENT, JT.JOB_ATTACH_FILE_URL,
                       JT.ORGANIZATION_ID, JT.USER_ID, JT.EMPLOYEE_ID_TRANSF, JT.EMPLOYEE_ID_APPROVED,
                       JT.CONFIRM_STATUS_ID, JT.TYPE_PLAN, JT.FR_KEY_REFERENCE,
                       JOB_TRAN.JOB_TRAN_NAME, JOB_TRAN_STATUS.JOB_TRAN_STATUS_NAME,
                       INFO.EMPLOYEE_NAME, INFO_ASS.EMPLOYEE_NAME AS EMPLOYEE_NAME_ASSIGN,
                       ORG.PR_ORGANIZATION_NAME, DM_ORGANIZATION.ORGANIZATION_NAME,
                       INFO_APP.EMPLOYEE_NAME AS EMPLOYEE_NAME_APPROVED
                FROM JOB_TRANSACTION JT
                LEFT JOIN JOB_TRAN ON JOB_TRAN.JOB_TRAN_ID = JT.JOB_TRAN_ID
                LEFT JOIN JOB_TRAN_STATUS ON JOB_TRAN_STATUS.JOB_TRAN_STATUS_ID = JT.JOB_TRAN_STATUS_ID
                LEFT JOIN HR_EMPLOYEE_INFO INFO ON INFO.EMPLOYEE_ID = JT.EMPLOYEE_ID
                LEFT JOIN HR_EMPLOYEE_INFO INFO_ASS ON INFO_ASS.EMPLOYEE_ID = JT.EMPLOYEE_ID_ASSIGN
                LEFT JOIN HR_EMPLOYEE_INFO INFO_APP ON INFO_APP.EMPLOYEE_ID = JT.EMPLOYEE_ID_APPROVED
                LEFT JOIN DM_PR_HR_ORGANIZATION ORG ON ORG.PR_ORGANIZATION_ID = JT.PR_ORGANIZATION_ID
                LEFT JOIN DM_ORGANIZATION ON DM_ORGANIZATION.ORGANIZATION_ID = JT.ORGANIZATION_ID
                WHERE (JT.JOB_TRAN_ID = @JOB_TRAN_ID OR @JOB_TRAN_ID = '')
                  AND JT.JOB_TRAN_DATE BETWEEN @START_DATE AND @END_DATE
                ORDER BY JT.JOB_TRAN_DATE DESC
                OFFSET @SKIP ROWS
                FETCH NEXT @TAKE ROWS ONLY";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "JOB_TRAN_ID", DbType.String, jobTranId);
            _ftsMain.DbMain.AddParameter(cmd, "START_DATE", DbType.DateTime, startDate);
            _ftsMain.DbMain.AddParameter(cmd, "END_DATE", DbType.DateTime, endDate);
            _ftsMain.DbMain.AddParameter(cmd, "SKIP", DbType.Int32, skip);
            _ftsMain.DbMain.AddParameter(cmd, "TAKE", DbType.Int32, take <= 0 ? 50 : take);
            return await _ftsMain.DbMain.LoadEntitiesAsync<Job_TransactionModel>(cmd);
        }
        // lấy danh sách người chủ trì và người tham gia
        public async Task<List<EmployeeICS>> GetEmployeesAsync(Dictionary<string, object>? parameters = null)
        {
            int skip = 0;
            int take = 50;
            if (parameters != null)
            {
                if (parameters.TryGetValue("Skip", out var s) && s != null) int.TryParse(s.ToString(), out skip);
                if (parameters.TryGetValue("Take", out var t) && t != null) int.TryParse(t.ToString(), out take);
            }
            if (take <= 0) take = 50;
            string sql = @"
                SELECT EMPLOYEE_ID, EMPLOYEE_NAME 
                FROM HR_EMPLOYEE_INFO 
                WHERE EMPLOYEE_STATUS_ID = 'DLV' AND ACTIVE = 1 
                ORDER BY EMPLOYEE_ID 
                OFFSET @SKIP ROWS FETCH NEXT @TAKE ROWS ONLY";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "SKIP", DbType.Int32, skip);
            _ftsMain.DbMain.AddParameter(cmd, "TAKE", DbType.Int32, take);
            return await _ftsMain.DbMain.LoadEntitiesAsync<EmployeeICS>(cmd);
        }
        public DataTable GetJobOrg(string employeeid)
        {
            string sql = $@"SELECT TOP 1 
                                F0.EMPLOYEE_ID, F0.EMPLOYEE_NAME, 
                                PO.PR_ORGANIZATION_ID, PRG.PR_ORGANIZATION_NAME,
                                PRG.ORGANIZATION_ID, ORG.ORGANIZATION_NAME_DISPLAY,
                                PO.POSITION_ID, DM_POSITION.POSITION_NAME, 
                                PO.START_DATE as DATE_CHECK, PO.START_DATE as TIME_CHECK,
                                '' as EMPLOYEE_ID_CHECK, '' as EMPLOYEE_NAME_CHECK,
                                '' as EMPLOYEE_ID_APPROVED, '' as EMPLOYEE_NAME_APPROVED, 
                                0.00 as ADJ_MINUTE,
                                '' AS LIST_EMPLOYEE_ID_CHECK, 
                                '' AS LIST_EMPLOYEE_ID_APPROVED,
                                0 AS IS_CHECK_APPROVAL,
                                CONVERT(VARCHAR(5), GETDATE(), 108) AS TIME_CHECK_STRING
                            FROM HR_EMPLOYEE_POSITION PO
                            LEFT JOIN HR_EMPLOYEE_INFO F0 ON F0.EMPLOYEE_ID = PO.EMPLOYEE_ID
                            LEFT JOIN DM_PR_HR_ORGANIZATION PRG ON PRG.PR_ORGANIZATION_ID = PO.PR_ORGANIZATION_ID
                            LEFT JOIN DM_ORGANIZATION ORG ON ORG.ORGANIZATION_ID = PRG.ORGANIZATION_ID
                            LEFT JOIN DM_POSITION ON DM_POSITION.POSITION_ID = PO.POSITION_ID
                            WHERE F0.EMPLOYEE_ID = @EMPLOYEE_ID
                                AND PO.START_DATE <= @START_DATE
                            ORDER BY PO.START_DATE DESC";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "EMPLOYEE_ID", DbType.String, employeeid);
            _ftsMain.DbMain.AddParameter(cmd, "START_DATE", DbType.Date, DateTime.Today);
            DataTable tblorganization = _ftsMain.DbMain.LoadDataTable(cmd, "HR_EMPLOYEE_ORGANIZATION");
            return tblorganization;
        }
        public DataTable GetConfigSpecial(string job_tran_id, string employee_id)
        {
            DataTable? dt = null;
            DbCommand? cmd = null;
            string sql = string.Empty;
            /* trường hợp 2 thằng trong cùng 1 phòng ban, được phân cho 2 người khác quản lý riêng biệt */
            sql = $@"
                    SELECT TOP 1
                        LIST_EMPLOYEE_ID, IG.PR_ORGANIZATION_ID,
                        EMPLOYEE_ID_CHECK, EMPLOYEE_ID_FINISH, LIST_EMPLOYEE_ID_CHECK, LIST_EMPLOYEE_ID_APPROVED,
                        IS_ZALO, IS_SEND_EMAIL, IS_LINE_MANAGER, IS_CHECK_APPROVAL, JOB_TRAN_STATUS_ID_FINISH,
                        I1.EMPLOYEE_NAME AS EMPLOYEE_NAME_CHECK, I2.EMPLOYEE_NAME AS EMPLOYEE_NAME_FINISH
                    FROM JOB_TRAN_CONFIG IG
                    LEFT JOIN HR_EMPLOYEE_INFO I1 ON I1.EMPLOYEE_ID = IG.EMPLOYEE_ID_CHECK
                    LEFT JOIN HR_EMPLOYEE_INFO I2 ON I2.EMPLOYEE_ID = IG.EMPLOYEE_ID_FINISH
                    WHERE IG.ACTIVE=1 
                        AND IG.JOB_TRAN_ID = @JOB_TRAN_ID
                        AND (',' + LIST_EMPLOYEE_ID + ',') like @EMPLOYEE_ID
                    ORDER BY STEP_ORDER";
            cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "JOB_TRAN_ID", DbType.String, job_tran_id);
            _ftsMain.DbMain.AddParameter(cmd, "EMPLOYEE_ID", DbType.String, $@"%,{employee_id},%");
            dt = _ftsMain.DbMain.LoadDataTable(cmd, "JOB_TRAN_CONFIG");
            return dt;
        }
        public DataTable GetConfigOrg(string job_tran_id, string pr_org_id)
        {
            DataTable? dt = null;
            DbCommand? cmd = null;
            string sql = string.Empty;
            Job_item item = new Job_item();

            /* nếu không có TH phân riêng biệt thì load dữ liệu phân theo phòng ban nhân viên */
            sql = $@"
                    SELECT TOP 1
                        LIST_EMPLOYEE_ID, IG.PR_ORGANIZATION_ID, 
                        EMPLOYEE_ID_CHECK, EMPLOYEE_ID_FINISH, LIST_EMPLOYEE_ID_CHECK, LIST_EMPLOYEE_ID_APPROVED,
                        IS_ZALO, IS_SEND_EMAIL, IS_LINE_MANAGER, IS_CHECK_APPROVAL, JOB_TRAN_STATUS_ID_FINISH,
                        I1.EMPLOYEE_NAME AS EMPLOYEE_NAME_CHECK, I2.EMPLOYEE_NAME AS EMPLOYEE_NAME_FINISH
                    FROM JOB_TRAN_CONFIG IG
                    LEFT JOIN HR_EMPLOYEE_INFO I1 ON I1.EMPLOYEE_ID = IG.EMPLOYEE_ID_CHECK
                    LEFT JOIN HR_EMPLOYEE_INFO I2 ON I2.EMPLOYEE_ID = IG.EMPLOYEE_ID_FINISH
                    WHERE IG.ACTIVE=1 
                        AND IG.JOB_TRAN_ID = @JOB_TRAN_ID
                        AND IG.PR_ORGANIZATION_ID = @PR_ORGANIZATION_ID
                        AND (IG.LIST_EMPLOYEE_ID IS NULL OR IG.LIST_EMPLOYEE_ID = '')
                    ORDER BY STEP_ORDER";
            cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "JOB_TRAN_ID", DbType.String, job_tran_id);
            _ftsMain.DbMain.AddParameter(cmd, "PR_ORGANIZATION_ID", DbType.String, pr_org_id);
            dt = _ftsMain.DbMain.LoadDataTable(cmd, "JOB_TRAN_CONFIG");
            return dt;
        }
        
        public DataTable GetConfigLine(string employee_id)
        {
            //Lấy người quản lý trực tiếp
            DataTable? dt = null;
            DbCommand? cmd = null;
            string sql = string.Empty;
            sql = $@" select TOP 1 LINE_MANAGER_ID, I0.EMPLOYEE_NAME AS LINE_MANAGER_NAME
                          from HR_EMPLOYEE_POSITION POS
                          INNER JOIN HR_EMPLOYEE_INFO I0 ON I0.EMPLOYEE_ID = POS.LINE_MANAGER_ID
                          WHERE POS.IS_CURRENT=1 and POS.EMPLOYEE_ID = @EMPLOYEE_ID 
                          ORDER BY POS.START_DATE DESC  
                       ";

            cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "EMPLOYEE_ID", DbType.String, employee_id);
            dt = _ftsMain.DbMain.LoadDataTable(cmd, "HR_EMPLOYEE_POSITION");
            return dt;
        }
        public DataTable GetEmplyeeIds(string idlist, string tableName)
        {
            //Lấy người quản lý trực tiếp
            DataTable? dt = null;
            DbCommand? cmd = null;
            string sql = string.Empty;
            sql = $@" SELECT EMPLOYEE_ID, EMPLOYEE_NAME AS EMPLOYEE_NAME 
                    FROM HR_EMPLOYEE_INFO 
                    WHERE EMPLOYEE_ID IN (SELECT DataStr FROM dbo.FUNCSplitToTable(@STR_EMPLOYEE))
            ";
            cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "STR_EMPLOYEE", DbType.String, idlist);
            dt = _ftsMain.DbMain.LoadDataTable(cmd, tableName);
            return dt;
        }
        private sealed class PEInfoRow
        {
            public string EMPLOYEE_ID { get; set; } = string.Empty;
            public string EMPLOYEE_NAME { get; set; } = string.Empty;
        }
        public async Task<Dictionary<string, string>> GetEmplyeeNames(string[] ids)
        {
            string idlist = string.Join(",", ids);
            return await GetEmplyeeNames(idlist);
        }
        public async Task<Dictionary<string, string>> GetEmplyeeNames(string idlist)
        {
            //Lấy người quản lý trực tiếp
            DbCommand? cmd = null;
            string sql = string.Empty;
            sql = $@" SELECT EMPLOYEE_ID, EMPLOYEE_NAME 
                    FROM HR_EMPLOYEE_INFO 
                    WHERE EMPLOYEE_ID IN (SELECT DataStr FROM dbo.FUNCSplitToTable(@STR_EMPLOYEE))
            ";
            cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "STR_EMPLOYEE", DbType.String, idlist);
            var datalist = await _ftsMain.DbMain.LoadEntitiesAsync<PEInfoRow>(cmd);
            return datalist
                .Where(x => !string.IsNullOrEmpty(x.EMPLOYEE_ID))
                .ToDictionary(
                    x => x.EMPLOYEE_ID,
                    x => x.EMPLOYEE_NAME ?? string.Empty
                );
        }

        private sealed class EmployeeOrgRow
        {
            public string EMPLOYEE_ID { get; set; } = string.Empty;
            public string PR_ORGANIZATION_ID { get; set; } = string.Empty;
        }
        /// <summary>
        /// Lấy ds nhân viên phòng ban
        /// </summary>
        /// <param name="idPrOrg"></param>
        /// <returns></returns>
        public async Task<Dictionary<string, string[]>> GetEmplyeeIds(string idPrOrg)
        {
            DbCommand? cmd = null;
            string sql = string.Empty;
            sql = $@" SELECT DISTINCT EMPLOYEE_ID, PR_ORGANIZATION_ID_NOW AS PR_ORGANIZATION_ID
                FROM HR_EMPLOYEE_INFO 
                WHERE PR_ORGANIZATION_ID_NOW IN (SELECT DataStr FROM dbo.FUNCSplitToTable(@PR_ORG_STR)) 
                    AND EMPLOYEE_STATUS_ID = 'DLV' AND ACTIVE = 1
            ";
            cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "PR_ORG_STR", DbType.String, Functions.PopulateString(idPrOrg));
            var datalist = await _ftsMain.DbMain.LoadEntitiesAsync<EmployeeOrgRow>(cmd);
            if (datalist == null)
                return new Dictionary<string, string[]>();

            return datalist.Where(x =>
                !string.IsNullOrWhiteSpace(x.PR_ORGANIZATION_ID) &&
                !string.IsNullOrWhiteSpace(x.EMPLOYEE_ID))
                .GroupBy(x => x.PR_ORGANIZATION_ID, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.Select(x => x.EMPLOYEE_ID).Distinct().ToArray(), StringComparer.OrdinalIgnoreCase);
        }

        public async Task<(List<Hr_Project_JobModel> a, List<Hr_Project_JobModel> b)> TestProjectInfo(string id)
        {
            string sql = $@" SELECT * FROM HR_PROJECT_JOB WHERE JOB_ID = @JOB_ID ";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "JOB_ID", DbType.String, id);
            List<Hr_Project_JobModel> itemsA = await _ftsMain.DbMain.LoadEntitiesAsync<Hr_Project_JobModel>(cmd);

             sql = $@" SELECT JOB_ID, JOB_NAME FROM HR_PROJECT_JOB WHERE JOB_ID = @JOB_ID ";
            cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "JOB_ID", DbType.String, id);
            List<Hr_Project_JobModel> itemsB = await _ftsMain.DbMain.LoadEntitiesAsync<Hr_Project_JobModel>(cmd);
            return (itemsA, itemsB);
        }
    }
}

