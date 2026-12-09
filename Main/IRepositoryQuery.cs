using Main.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Main
{
    public interface IRepositoryQuery
    {
        Task<TView> GetById<TView>(string id) where TView: class;
        Task<List<TView>> GetAll<TView>(Dictionary<string, object>? parameters = null) where TView : class;
        string GetSqlIdList(string idlist);
        //Task<(string sqlClause, DbCommand cmd)> GetConditions(Dictionary<string, object>? parameters);
        Task<int> GetTotaltAsync(Dictionary<string, object>? parameters = null);
        Task<List<TView>> GetPagingAsync<TView>(Dictionary<string, object>? parameters = null) where TView : class;
        Task<PageView<TView>> GetAllPagingAsync<TView>(Dictionary<string, object>? parameters = null) where TView : class;
        Task<PageView<TView>> GetAllDataAsync<TView>(Dictionary<string, object>? parameters = null) where TView : class;
    }
}
