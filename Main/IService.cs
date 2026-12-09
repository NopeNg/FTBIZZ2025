/*
 * Date Created: 27/11/2025
 * Created By: bao.nguyen
 * Email: bao.nguyen@ftsvn.com
 */
using Main.Builders;
using Main.Dtos;
using Main.Utilities;
using System.Data.Common;

namespace Main
{
    public interface IServiceBase
    {
        // Không cần định nghĩa gì bên trong cả, dùng làm "thẻ đánh dấu" chung
        string IdField { get; }
        Task<Dictionary<string, StepInfo>> GetImportInfoAsync<T>(IPushBuilder<T> builder) where T : class;
        Task<Dictionary<string, StepInfo>> GetStepInfoAsync<T>(IPushBuilder<T> builder) where T : class;
        Task SendFidsAsync<T>(IPushBuilder<T> builder) where T : class;
    }
    public interface IService<TEntity>: IServiceBase
    where TEntity : class
    {
        SystemVar _systemVar { get; }
        Task<int> Create<TCreate>(TCreate? request) where TCreate : class;
        Task<int> Create<TCreate>(List<TCreate> request) where TCreate : class;
        Task<int> Update<TUpdate>(TUpdate? request) where TUpdate : class;
        Task<int> Update<TUpdate>(TUpdate? request, List<string> updateColumns) where TUpdate : class;
        Task<int> Update<TUpdate>(List<TUpdate> request) where TUpdate : class;
        Task<int> Update<TUpdate>(List<TUpdate> request, List<string> updateColumns) where TUpdate : class;
        Task<int> Update<TUpdate>(DataChanges<TUpdate> request) where TUpdate : class;
        Task<int> Upsert<TUpsert>(DataChanges<TUpsert> request) where TUpsert : class;
        Task<int> Delete(params string[] ids);
        Task<int> Delete<TView>(string[] ids, DbTransaction tran = null!) where TView : class;
        Task<TView> GetById<TView>(string id) where TView : class, new();
        Task<List<TView>> GetByIdlist<TView>(string[] ids) where TView : class;
        Task<List<TView>> GetByIdlist<TView>(string idlist) where TView : class;
        Task<TView> NewRow<TView>() where TView : class, new();
        TView NewRow<TView>(TView data) where TView : class, new();
        Task<TView> NewRowAsync<TView>(TView data) where TView : class, new();
        Task<TView> NewRow<TView>(Dictionary<string, object>? data = null) where TView : class, new();
        Task<List<TView>> NewRows<TView>(Dictionary<string, object>? data = null) where TView : class, new();
        Task<List<TView>> NewRows<TView>(List<Dictionary<string, object>> listData, bool useNewRow = true) where TView : class, new();
        List<TView> NewRows<TView>(List<TView> listData, Func<TView, TView>? factory = null) where TView : class, new();
        Task<List<TView>> GetAll<TView>(Dictionary<string, object>? parameters = null) where TView : class, new();
        Task<PageView<TView>> GetAllData<TView>(Dictionary<string, object>? parameters = null) where TView : class, new();
        Task<PageView<TView>> GetAllPaging<TView>(Dictionary<string, object>? parameters = null) where TView : class, new();
        Task<PageView<TView>> GetAllPaging<TView>(GridRequest request) where TView : class, new();
        /// <summary>
        /// Hàm lấy tất cả dữ liệu dùng cho DrowDownList và MultiSelect
        /// </summary>
        /// <param name="parameters"></param>
        /// <returns></returns>
        Task<PageView<TView>> GetAllItems<TView>(Dictionary<string, object>? parameters = null) where TView : class, new();
        /// <summary>
        /// Hàm phân trang dữ liệu dùng cho DrowDownList và MultiSelect
        /// </summary>
        /// <param name="parameters"></param>
        /// <returns></returns>
        Task<PageView<TView>> GetPagingItems<TView>(Dictionary<string, object>? parameters = null) where TView : class, new();
        Task<TView> ResetStep<TView>(TView row) where TView : class, new();
        string TranslateSys(string valId, string text = "");
        string Translate(string frmId, string valId, string text = "");
        /// <summary>
        /// Hàm Log lại nhưng những chỗ bị lỗi code
        /// </summary>
        /// <typeparam name="TErrorLog"></typeparam>
        /// <param name="errorlog"></param>
        /// <returns></returns>
        Task ErrorLogging<TErrorLog>(TErrorLog log, bool isSubstring = false, int length = 2000) where TErrorLog : class;
        /// <summary>
        /// Hàm Log lại hàng động của user
        /// </summary>
        /// <typeparam name="TLogging"></typeparam>
        /// <param name="log"></param>
        /// <param name="isSubstring"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        Task ActionLogging<TLogging>(TLogging log) where TLogging : class;
        Task ActionLogging(string actiontype, dynamic description, Exception? ex = null);
    }
}
