using FTSvn.Data.Entities.Hrm.Hr;
using FTSvn.Data.Entities.JobTran;
using FTSvn.Data.Entities.Sys;
using FTSvn.Data.Repositories.Hrm.Hr;
using Main;
using Main.Utilities;
using Newtonsoft.Json;
using Org.BouncyCastle.Crypto;
using Share.Constants;
using Share.Hrm.Leave;
using Share.JobTran;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTSvn.Data.Repositories.JobTran
{
    public interface IJob_TransactionRepository : IRepository<Job_Transaction> {
        Task<List<Job_TransactionModel>> GetDataByFrKeyRef(string listprkey, string Job_Tran_Id);
        Task<List<Job_TransactionModel>> GetDataByJsonData(List<FrKeyRefRequest> requests);
        Task<List<Job_TransactionModel>> GetDataByJsonData<T>(List<T> requests) where T : class;
        Task<RowModel<Job_TransactionModel>> GetModelByJsonData<T>(List<T> listData) where T : class;
        Task<List<TransactionProcess>> GetTransactionProcess(List<FrKeyRefRequest> requests);
    }
    public class Job_TransactionRepository : Repository<Job_Transaction>, IJob_TransactionRepository
    {
        public Job_TransactionRepository(FTSMain FtsMain) : base(FtsMain) { }

        public async Task<List<Job_TransactionModel>> GetDataByFrKeyRef(string listprkey, string Job_Tran_Id)
        {
            string sql = $@"select * from {this.TableName} 
                            where FR_KEY_REFERENCE in (SELECT DataStr FROM dbo.FUNCSplitToTable(@STR_REF)) AND JOB_TRAN_ID = @JOB_TRAN_ID
                            order by JOB_TRAN_DATE ";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "STR_REF", DbType.String, listprkey ?? string.Empty);
            _ftsMain.DbMain.AddParameter(cmd, "JOB_TRAN_ID", DbType.String, Job_Tran_Id);
            var datalist = await _ftsMain.DbMain.LoadEntitiesAsync<Job_TransactionModel>(cmd);

            return datalist;
        }

        public async Task<List<Job_TransactionModel>> GetDataByJsonData(List<FrKeyRefRequest> requests)
        {
            // 1. Serialize danh sách request thành chuỗi JSON
            string jsonData = JsonConvert.SerializeObject(requests ?? new List<FrKeyRefRequest>());

            // 2. Câu lệnh SQL sử dụng OPENJSON kết hợp INNER JOIN theo cả 2 điều kiện
            string sql = $@"
                SELECT t.* 
                FROM {this.TableName} t
                INNER JOIN OPENJSON(@JSON_DATA) WITH (
                    FR_KEY_REFERENCE NVARCHAR(38) '$.FR_KEY_REFERENCE',
                    JOB_TRAN_ID NVARCHAR(20) '$.JOB_TRAN_ID'
                ) j ON t.FR_KEY_REFERENCE = j.FR_KEY_REFERENCE 
                   AND t.JOB_TRAN_ID = j.JOB_TRAN_ID
                ORDER BY t.JOB_TRAN_DATE
            ";

            // 3. Khởi tạo command và gán tham số JSON
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "JSON_DATA", DbType.String, jsonData);

            // 4. Load dữ liệu
            var datalist = await _ftsMain.DbMain.LoadEntitiesAsync<Job_TransactionModel>(cmd);

            return datalist;
        }
        public async Task<List<Job_TransactionModel>> GetDataByJsonData<T>(List<T> listData)
            where T : class
        {
            var prKeyAccessor = AccessorCache.CreatePrimaryKey<T>();
            var tranIdAccessor = AccessorCache.CreateField<T>("JOB_TRAN_ID");
            if (tranIdAccessor == null)
                throw new Exception(TranslateSys(SysErrors.ColumnInvaid) + $@": JOB_TRAN_ID");

            List<FrKeyRefRequest> frKeyRefs = listData
                .Select(x => new FrKeyRefRequest
                {
                    FR_KEY_REFERENCE = prKeyAccessor.Get(x)?.ToString() ?? string.Empty,
                    JOB_TRAN_ID = tranIdAccessor.Get(x)?.ToString() ?? string.Empty,
                })
                .DistinctBy(x => new { x.FR_KEY_REFERENCE, x.JOB_TRAN_ID }) // Lọc trùng cặp giá trị (nếu .NET hỗ trợ)
                .ToList() ?? new List<FrKeyRefRequest>();
            return await GetDataByJsonData(frKeyRefs);
        }
        public async Task<RowModel<Job_TransactionModel>> GetModelByJsonData<T>(List<T> listData)
            where T : class
        {  
            var models = new RowModel<Job_TransactionModel>([IdField], await GetDataByJsonData<T>(listData));
            models.AddIndex(["FR_KEY_REFERENCE", "JOB_TRAN_ID"]);
            return models;
        }

        public async Task<List<TransactionProcess>> GetTransactionProcess(List<FrKeyRefRequest> requests)
        {
            // 1. Serialize danh sách request thành chuỗi JSON
            string jsonData = JsonConvert.SerializeObject(requests ?? new List<FrKeyRefRequest>());

            // 2. Câu lệnh SQL sử dụng OPENJSON kết hợp INNER JOIN theo cả 2 điều kiện
            string sql = $@"
                SELECT 
                    t.JOB_TRAN_DATE, 
                    t.JOB_TRAN_STATUS_ID,
                    t.CONFIRM_STATUS_ID,
                    t.EMPLOYEE_ID_TRANSF,
                    t.EMPLOYEE_ID_ASSIGN,
                    t.JOB_COMMENT,
                    F1.EMPLOYEE_ID + ' - ' + F1.EMPLOYEE_NAME AS EMPLOYEE_NAME,  
                    F2.EMPLOYEE_ID + ' - ' + F2.EMPLOYEE_NAME AS EMPLOYEE_ID_TRANSF_NAME,
                    F2.EMPLOYEE_NAME_OTHER AS EMPLOYEE_NAME_TRANSF_OTHER,
                    F3.EMPLOYEE_ID + ' - ' + F3.EMPLOYEE_NAME AS EMPLOYEE_ID_ASSIGN_NAME         
                FROM JOB_TRANSACTION t
                INNER JOIN OPENJSON(@JSON_DATA) WITH (
                    FR_KEY_REFERENCE NVARCHAR(38) '$.FR_KEY_REFERENCE',
                    JOB_TRAN_ID NVARCHAR(20) '$.JOB_TRAN_ID',
                    TYPE_PLAN NVARCHAR(50) '$.TYPE_PLAN'
                ) j ON t.FR_KEY_REFERENCE = j.FR_KEY_REFERENCE 
                    AND t.JOB_TRAN_ID = j.JOB_TRAN_ID 
                    AND ISNULL(t.TYPE_PLAN, '') = ISNULL(j.TYPE_PLAN, '')
                LEFT JOIN HR_EMPLOYEE_INFO F1 ON F1.EMPLOYEE_ID = t.EMPLOYEE_ID
                LEFT JOIN HR_EMPLOYEE_INFO F2 ON F2.EMPLOYEE_ID = t.EMPLOYEE_ID_TRANSF
                LEFT JOIN HR_EMPLOYEE_INFO F3 ON F3.EMPLOYEE_ID = t.EMPLOYEE_ID_ASSIGN
                ORDER BY t.JOB_TRAN_DATE ASC
            ";

            // 3. Khởi tạo command và gán tham số JSON
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "JSON_DATA", DbType.String, jsonData);

            // 4. Load dữ liệu
            var datalist = await _ftsMain.DbMain.LoadEntitiesAsync<TransactionProcess>(cmd);

            foreach (var row in datalist)
            {
                row.JOB_TRAN_STATUS_NAME = Translate("DM_JOB_TRAN_STATUS_VALUE", row.JOB_TRAN_STATUS_ID);
                if (row.EMPLOYEE_ID_TRANSF_NAME.Length == 0)
                    row.EMPLOYEE_ID_TRANSF_NAME = row.EMPLOYEE_NAME;
                
            }
            return datalist;
        }

    }
}
