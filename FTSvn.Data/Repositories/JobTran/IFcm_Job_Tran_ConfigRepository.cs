using FTSvn.Data.Entities.JobTran;
using Main;
using Share.Constants;
using Share.JobTran;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;

namespace FTSvn.Data.Repositories.JobTran
{
    public interface IFcm_Job_Tran_ConfigRepository : IRepository<Fcm_Job_Tran_Config>
    {
        Task<List<Fcm_Message>> GetMessageByIdlist(params string[] ids);
        Task<List<Fcm_Message>> GetMessageByIdlist(string idlist);
    }
    public class Fcm_Job_Tran_ConfigRepository : Repository<Fcm_Job_Tran_Config>, IFcm_Job_Tran_ConfigRepository
    {
        public Fcm_Job_Tran_ConfigRepository(FTSMain FtsMain) : base(FtsMain) { }

        public async Task<List<Fcm_Message>> GetMessageByIdlist(params string[] ids)
            => await this.GetMessageByIdlist(string.Join(",", ids));
        public async Task<List<Fcm_Message>> GetMessageByIdlist(string idlist)
        {
            if (string.IsNullOrEmpty(TableName) || string.IsNullOrEmpty(IdField))
            {
                throw new Exception(SysErrors.TableNameOrIdFieldDefined);
            }
            // 1. Định nghĩa SQL
            string sql = $@" SELECT FCM_TEMPLATE_ID, JOB_TRAN_ID, 
                FCM_TITLE, FCM_ICON_URL, JOB_TRAN_URL_APP, 
                JOB_TRAN_URL_REG, JOB_TRAN_URL_COL_REFERENCE, FCM_TEMPLATE_CONTENT, LIST_COL_USING 
                FROM {TableName} 
                WHERE {IdField} IN (select DataStr from dbo.FUNCSplitToTable(@PR_KEY_STR)) 
            ";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "@PR_KEY_STR", DbType.String, idlist);
            var entities = await _ftsMain.DbMain.LoadEntitiesAsync<Fcm_Message>(cmd);
            return entities;
        }
    }
}
