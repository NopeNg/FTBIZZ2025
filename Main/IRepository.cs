/*
 * Date Created: 27/11/2025
 * Created By: bao.nguyen
 * Email: bao.nguyen@ftsvn.com
 */
using Main.Dtos;
using Main.Utilities;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Main
{
    public interface IRepository<TEntity> where TEntity : class
    {
        string TableName { get; }
        string IdField { get; }
        IConfiguration _config { get; }
        SystemVar _systemVar { get; }
        Task <DbTransaction> BeginTransactionAsync();
        Task RollbackTransactionAsync(DbTransaction tran);
        Task CommitTransactionAsync(DbTransaction tran);
        Task SetSessionContextAsync(string key, object? value, DbTransaction? tran = null);
        Task SkipTrackerOnAsync(DbTransaction? tran = null);
        Task SkipTrackerOffAsync(DbTransaction? tran = null);
        Task<int> Insert(TEntity entity, DbTransaction? tran = null);
        Task<int> Insert(List<TEntity> entities, DbTransaction? tran = null);
        Task<int> Update(TEntity entity, DbTransaction? tran = null);
        Task<int> Update(List<TEntity> entities, DbTransaction? tran = null);
        Task<int> Update(List<TEntity> entities, List<string> updateColumns, DbTransaction? tran = null);
        Task<int> Upsert(TEntity entity, DbTransaction? tran = null);
        Task<int> Upsert(List<TEntity> entities, DbTransaction? tran = null);
        Task<int> Upsert(List<TEntity> entities, List<string> updateColumns, DbTransaction? tran = null);
        //Task<int> Delete(params string[] ids);
        Task<int> Delete(object[] ids, DbTransaction tran = null!);
        Task<int> UpdateData<T>(RowModel<T> model, DbTransaction? tran = null) where T : class;
        Task<TView> GetById<TView>(string id) where TView: class;
        Task<List<TView>> GetByIdlist<TView>(string idlist) where TView : class;
        Task<List<TView>> GetByIdlist<TView>(params string[] ids) where TView : class;
        Task<RowModel<TView>> GetModelByIdlist<TView>(params string[] ids) where TView : class;
        Task<List<TView>> GetAll<TView>(Dictionary<string, object>? parameters = null) where TView : class;
        string GetSqlIdList(string idlist);
        //Task<(string sqlClause, DbCommand cmd)> GetConditions(Dictionary<string, object>? parameters);
        Task<int> GetTotaltAsync(Dictionary<string, object>? parameters = null);
        //Task<int> GetTotaltAsync<TView>(GridRequest request, SqlDbCommand? command = null, Action<SqlDbCommand>? func = null) where TView : class;
        Task<List<TView>> GetPagingAsync<TView>(Dictionary<string, object>? parameters = null) where TView : class;
        //Task<List<TView>> GetPagingAsync<TView>(GridRequest request, SqlDbCommand? command = null, Action<SqlDbCommand>? func = null) where TView : class;
        Task<PageView<TView>> GetAllPagingAsync<TView>(Dictionary<string, object>? parameters = null) where TView : class;
        Task<PageView<TView>> GetAllPagingAsync<TView>(GridRequest request) where TView : class;
        Task<PageView<TView>> GetAllDataAsync<TView>(Dictionary<string, object>? parameters = null) where TView : class;
        
        Task<List<TView>> GetSelectItemAsync<TView>(Dictionary<string, object>? parameters = null) where TView : class;
        Task<PageView<TView>> GetPagingItemsAsync<TView>(Dictionary<string, object>? parameters = null) where TView : class;
        Task<PageView<TView>> GetAllItemAsync<TView>(Dictionary<string, object>? parameters = null) where TView : class;

        decimal GetPr_key(string tableName);
        decimal GetPr_key();

        /// <summary>
        /// Hàm Log lại nhưng những chỗ bị lỗi code
        /// </summary>
        /// <typeparam name="TErrorLog"></typeparam>
        /// <param name="errorlog"></param>
        /// <returns></returns>
        Task ErrorLoggingAsync<TErrorLog>(TErrorLog errorlog) where TErrorLog : class;
        /// <summary>
        /// Hàm log lại hành động của user
        /// </summary>
        /// <typeparam name="TLogging"></typeparam>
        /// <param name="logging"></param>
        /// <returns></returns>
        Task ActionLoggingAsync<TLogging>(TLogging logging) where TLogging : class;

    }
}
