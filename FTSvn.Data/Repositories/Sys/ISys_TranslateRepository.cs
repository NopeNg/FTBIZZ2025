using FTSvn.Data.Entities.Sys;
using Main;
using Main.Dtos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;

namespace FTSvn.Data.Repositories.Sys
{
    public interface ISys_TranslateRepository : IRepository<Sys_Translate>
    {
        Task<List<TView>> GetAllAsync<TView>() where TView : class;
        /// <summary>
        /// Hàm lấy các dòng chưa chưa tồn tại trong database
        /// </summary>
        /// <typeparam name="Sys_Translate"></typeparam>
        /// <param name="jsonInput"></param>
        /// <returns></returns>
        Task<List<Sys_Translate>> GetMissingFromJsonAsync<Sys_Translate>(string jsonInput);
    }

    public class Sys_TranslateRepository : Repository<Sys_Translate>, ISys_TranslateRepository
    {
        public Sys_TranslateRepository(FTSMain FtsMain) : base(FtsMain) { }

        public async Task<List<TView>> GetAllAsync<TView>() where TView : class
        {
            var entities = new List<TView>();
            if (string.IsNullOrEmpty(TableName))
            {
                throw new Exception("TableName is not defined.");
            }
            // 1. Định nghĩa SQL
            string sql = $"SELECT * FROM {TableName}";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            entities = await _ftsMain.DbMain.LoadEntitiesAsync<TView>(cmd);
            return entities;
        }

        /// <summary>
        /// Hàm lấy các dòng chưa chưa tồn tại trong database
        /// </summary>
        /// <typeparam name="Sys_Translate"></typeparam>
        /// <param name="jsonInput"></param>
        /// <returns></returns>
        public virtual async Task<List<Sys_Translate>> GetMissingFromJsonAsync<Sys_Translate>(string jsonInput)
        {
            string sql = $@"
                SELECT 
                    j.res_id AS RES_ID,
                    j.form_id AS FORM_ID,
                    j.value_id AS VALUE_ID
                FROM OPENJSON(@JSON_DATA) WITH (
                    res_id NVARCHAR(150) '$.res_id',
                    form_id NVARCHAR(100) '$.form_id',
                    value_id NVARCHAR(100) '$.value_id'
                ) j
                WHERE NOT EXISTS (
                    SELECT 1 FROM {TableName} t WHERE t.RES_ID = j.res_id
                )
            ";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "@JSON_DATA", DbType.String, jsonInput);
            return await _ftsMain.DbMain.LoadEntitiesAsync<Sys_Translate>(cmd);
        }


    }
}
