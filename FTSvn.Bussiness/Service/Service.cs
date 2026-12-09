//using AutoMapper;
using FTSvn.Bussiness.Builders;
using FTSvn.Bussiness.Cache;
using FTSvn.Bussiness.Service.JobTran;
using FTSvn.Data.Entities.Hrm.OT;
using FTSvn.Data.Entities.Hrm.TK;
using FTSvn.Data.Entities.JobTran;
using FTSvn.Data.Entities.Log;
using FTSvn.Data.Repositories;
using Main;
using Main.Builders;
using Main.Dtos;
using Main.Extensions;
using Main.Interfaces;
using Main.Utilities;
using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Org.BouncyCastle.Cms;
using Org.BouncyCastle.Crypto;
using Share.Auth;
using Share.Constants;
using Share.Incosaf;
using Share.JobTran;
using Share.Utilities;
using System.Data;
using System.Data.Common;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Reflection.Emit;
using System.Threading.Channels;
using System.Xml;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FTSvn.Bussiness.Service
{
    public class Service<TEntity> : IService<TEntity>
        where TEntity : class, new()
    {
        protected readonly IRepository<TEntity> _repository;
        protected readonly IMapper _mapper; // Use AutoMapper for mapping between entities and view models
        public SystemVar _systemVar { get; }
        protected static readonly string _machineName = Dns.GetHostName();

        /// <summary>
        /// Dùng AsyncLocal phải cần thận để tránh sung đột giữa 2 request.
        /// Cache lưu trữ tin mẫu tin tránh load lại data nhiều lần.
        /// </summary>
        private static readonly AsyncLocal<Dictionary<string, Fcm_Message>> _messageCache = new();

        public Service(IRepository<TEntity> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
            _systemVar = _repository._systemVar;
        }
        public string IdField => _repository.IdField;
        protected TService GetService<TService>() where TService : notnull
        {
            return AppServices.Get<TService>();
        }
        public static class AdaptConfig<TView>
        {
            public static readonly TypeAdapterConfig IgnoreNullConfig = Init();
            private static TypeAdapterConfig Init()
            {
                var cfg = new TypeAdapterConfig();
                cfg.NewConfig<TView, TView>().IgnoreNullValues(true);
                return cfg;
            }
        }

        protected virtual async Task Rules<TModel>(IRuleContext context) where TModel : class 
        {
            //List<TModel> request, RowState state
        }
        protected virtual async Task Rules<TUpsert>(DataChanges<TUpsert> request) where TUpsert : class
        {

        }
        public virtual async Task<int> Create<TCreate>(TCreate? request) where TCreate : class
        {
            try
            {
                if(request == null)
                    throw new ArgumentNullException(nameof(request));

                int result = await Create(new List<TCreate>() { request });
                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public virtual async Task<int> Create<TCreate>(List<TCreate> request) where TCreate : class
        {
            bool _hasError = false;
            Exception? except = null;
            using DbTransaction tran = await _repository.BeginTransactionAsync();
            try
            {
                await Rules<TCreate>(new RuleContext<TCreate, TEntity>
                {
                    Request = request,
                    State = RowState.Added
                });

                var entities = _mapper.Map<List<TEntity>>(request);
                if (entities == null || entities.Count == 0)
                    throw new Exception("MSG_ENTITY_NULL");

                int result = await _repository.Insert(entities, tran);
                await _repository.CommitTransactionAsync(tran);
                return result;
            }
            catch (Exception ex)
            {
                _hasError = true;
                except = ex;
                await _repository.RollbackTransactionAsync(tran);
                throw;
            }
            finally
            {
               _ = this.ActionLogging((_hasError ? ActionType.ADD_ERR: ActionType.ADD), request, except);
            }
        }

        public virtual async Task<int> Update<TUpdate>(TUpdate? request) where TUpdate : class
            => await Update(request , default!);

        public virtual async Task<int> Update<TUpdate>(TUpdate? request, List<string> updateColumns) where TUpdate : class
            => await Update(new List<TUpdate>() { request! }, updateColumns);

        public virtual async Task<int> Update<TUpdate>(List<TUpdate> request) where TUpdate : class
            => await Update(request, default!);

        public virtual async Task<int> Update<TUpdate>(List<TUpdate> request, List<string> updateColumns) where TUpdate : class
        {
            bool _hasError = false;
            Exception? except = null;

            // 1. Lấy dữ liệu trước khi bắt đầu transaction
            var idField = _repository.IdField;
            var upGetter = AccessorCache.GetGetter<TUpdate>(idField);
            var enGetter = AccessorCache.GetGetter<TEntity>(idField);

            if(string.IsNullOrWhiteSpace(idField) || upGetter == null)
            {
                throw new Exception(SysErrors.PrimaryKeyInvalid);
            }
            /* Tạo danh sách key */
            string[] ids = request.Select(r => upGetter(r)?.ToString() ?? string.Empty)
                .Where(s => !string.IsNullOrWhiteSpace(s)).ToArray();
            /* Lọc data cần update */
            var entities = await _repository.GetByIdlist<TEntity>(ids);
            if (entities == null || entities.Count == 0)
                throw new Exception("MSG_ENTITY_NULL");

            var context = new RuleContext<TUpdate, TEntity>
            {
                Request = request,
                Entities = entities,
                State = RowState.Modified
            };
            /* Hàm bên ngoài gọi Update tự hứng lỗi từ CheckServiceRules bằng try-catch */
            await Rules<TUpdate>(context);

            // EntityDict và Entities cùng trỏ cùng trỏ về một vùng nhớ. lên khi sửa EntityDict => Entities cũng thay đổi. Cái này bắt buộc để cập nhật Update
            var entityDict = context.EntityDict;
            entityDict.MapValuesById(request);

            //foreach (var req in request)
            //{
            //    // 1. Lấy ID từ request
            //    var id = upGetter(req)?.ToString();
            //    // 2. Tìm entity trong dictionary bằng ID (O(1) - cực nhanh)
            //    if (!string.IsNullOrEmpty(id) && entityDict.TryGetValue(id, out var entity))
            //    {
            //        // 3. Map dữ liệu từ request vào entity
            //        _mapper.Map<TUpdate, TEntity>(req, entity);
            //    }
            //}

            using DbTransaction tran = await _repository.BeginTransactionAsync();
            try
            {
                int result;
                if (updateColumns != null && updateColumns.Any())
                {
                    result = await _repository.Update(entities, updateColumns, tran);
                }
                else
                {
                    result = await _repository.Update(entities, tran);
                }
                await _repository.CommitTransactionAsync(tran);

                return result;
            }
            catch (Exception ex)
            {
                _hasError = true;
                except = ex;
                await _repository.RollbackTransactionAsync(tran);
                throw;
            }
            finally
            {
                _ = this.ActionLogging((_hasError ? ActionType.EDIT_ERR : ActionType.EDIT), request, except);
            }
        }
        public virtual async Task<int> Update<TUpdate>(DataChanges<TUpdate> request) where TUpdate : class
        {
            Exception? except = null; 
            bool _hasError = false;
            List<TUpdate> listUpdate = request.data.Where(x => x._state == RowState.Modified).Select(x => x.row).ToList();

            var entities = _mapper.Map<List<TEntity>>(listUpdate);
            if (entities == null || entities.Count == 0)
                throw new Exception("MSG_ENTITY_NULL");

            /* Hàm bên ngoài gọi Update tự hứng lỗi từ CheckServiceRules bằng try-catch */
            await Rules<TUpdate>(new RuleContext<TUpdate, TEntity>
            {
                Request = listUpdate,
                Entities = entities,
                State = RowState.Modified
            });

            using DbTransaction tran = await _repository.BeginTransactionAsync();
            try
            {
                int result = await _repository.Update(entities, request._allModifields, tran);
                await _repository.CommitTransactionAsync(tran);

                return result;
            }
            catch (Exception ex)
            {
                _hasError = true;
                except = ex;
                await _repository.RollbackTransactionAsync(tran);
                throw;
            }
            finally
            {
                _ = this.ActionLogging((_hasError ? ActionType.EDIT_ERR : ActionType.EDIT), request, except);
            }
        }

        /// <summary>
        /// Hàm có nhiệm vụ vừa Inser, vừa Update, cho kiểu Inline Grid.
        /// </summary>
        /// <typeparam name="TUpsert"></typeparam>
        /// <param name="request"></param>
        /// <returns></returns>
        public virtual async Task<int> Upsert<TUpsert>(DataChanges<TUpsert> request) where TUpsert : class
        {
            Exception? except = null;
            bool _hasError = false;

            await Rules<TUpsert>(request);

            using DbTransaction tran = await _repository.BeginTransactionAsync();
            try
            {
                List<TUpsert> listUpsert = request.data.Select(x => x.row).ToList();
                List<TEntity> entities = _mapper.Map<List<TEntity>>(listUpsert);
    
                if (entities == null || entities.Count == 0)
                    throw new Exception("MSG_ENTITY_NULL");

                int result = await _repository.Upsert(entities, tran);

                await _repository.CommitTransactionAsync(tran);

                return result;
            }
            catch (Exception ex)
            {
                _hasError = true;
                except = ex;
                await _repository.RollbackTransactionAsync(tran);
                throw;
            }
            finally
            {
                _ = this.ActionLogging((_hasError ? ActionType.UPSERT_ERR : ActionType.UPSERT), request, except);
            }
        }
        public virtual async Task<int> Delete(params string[] ids)
        {
            Exception? except = null;
            bool _hasError = false;

            var cleanIds = ids?.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToArray();
            if (cleanIds == null || cleanIds.Length == 0)
            {
                throw new Exception("MSG_ID_NULL");
            }
            using DbTransaction tran = await _repository.BeginTransactionAsync();
            try
            {
                int result = await this.Delete<TEntity>(cleanIds, tran);

                await _repository.CommitTransactionAsync(tran);
                return result;
            }
            catch (Exception ex)
            {
                _hasError = true;
                except = ex;
                await _repository.RollbackTransactionAsync(tran);
                throw;
            }
            finally
            {
                _ = this.ActionLogging((_hasError ? ActionType.DELETE_ERR : ActionType.DELETE), cleanIds!, except);
            }
        }        
        public virtual async Task<int> Delete<TView>(string[] ids, DbTransaction tran = null!)
            where TView : class
        {
            var cleanIds = ids?.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToArray();
            if (cleanIds == null || cleanIds.Length == 0)
            {
                throw new Exception(TranslateSys("MSG_ID_NULL", "ID không tồn tại"));
            }

            List<TView> listData = await _repository.GetByIdlist<TView>(cleanIds);
            if (listData == null || listData.Count == 0)
            {
                throw new Exception(TranslateSys("MSG_DATA_NOT_FOUND", "Không tìm thấy data"));
            }

            await Rules<TView>(new RuleContext<TView, TEntity>
            {
                Request = listData,
                State = RowState.Deleted
            });

            return await _repository.Delete(cleanIds, tran);
        }
        public virtual async Task<TView> NewRow<TView>() where TView : class, new()
         => await Task.FromResult(new TView());
        public virtual TView NewRow<TView>(TView data)
            where TView : class, new()
        {
            var item = new TView();
            data.Adapt(item, AdaptConfig<TView>.IgnoreNullConfig);
            return item;
        }
        public virtual async Task<TView> NewRowAsync<TView>(TView data)
            where TView : class, new()
        {
            var item = new TView();
            data.Adapt(item, AdaptConfig<TView>.IgnoreNullConfig);
            return item;
        }
        public virtual async Task<TView> NewRow<TView>(Dictionary<string, object>? data = null) where TView : class, new()
         => await Task.FromResult(new TView());

        public virtual async Task<List<TView>> NewRows<TView>(Dictionary<string, object>? data = null) where TView : class, new()
            => new() { await NewRow<TView>(data) };

        public virtual async Task<List<TView>> NewRows<TView>(List<Dictionary<string, object>> listData, bool useNewRow = true) 
            where TView : class, new()
        {
            var result = new List<TView>();

            if (listData == null || !listData.Any())
            {
                result.Add(useNewRow 
                    ? await NewRow<TView>() 
                    : new TView());
                return result;
            }
            foreach (var data in listData)
            {

                // 1. Gọi NewRow để khởi tạo 1 item TView mới sạch sẽ
                var item = useNewRow 
                    ? await NewRow<TView>(data)
                    : new TView();

                // 2. Gán dữ liệu từ dictionary vào item thông qua AccessorCache
                foreach (var kvp in data)
                {
                    if (kvp.Value == null) continue;
                    var setter = AccessorCache.GetSetter<TView>(kvp.Key);
                    setter(item, kvp.Value);
                }
                result.Add(item);
            }

            return result;
        }
        public virtual List<TView> NewRows<TView>(List<TView> listData, Func<TView, TView>? factory = null)
            where TView : class, new()
        {
            var result = new List<TView>();

            if (listData == null || !listData.Any())
            {
                var emptyItem = factory != null 
                    ? factory(new TView()) 
                    : new TView();
                result.Add(emptyItem);
                return result;
            }
            foreach (var data in listData)
            {
                // Nếu có factory, gọi nó và truyền `data` vào để xử lý
                var item = factory != null ? factory(data) : new TView();
                if (factory == null)
                {
                    data.Adapt(item, AdaptConfig<TView>.IgnoreNullConfig);
                }

                var prKeyAccessor = AccessorCache.CreatePrimaryKey<TView>();
                var prKeyType = MetaDataForModel.GetPropertyType(typeof(TView), prKeyAccessor.Field);
                if(prKeyType != null && prKeyType == typeof(Guid))
                {
                    // Lấy giá trị hiện tại của khóa chính ra để kiểm tra
                    var currentKeyValue = prKeyAccessor.Get(item);
                    // Nếu giá trị hiện tại là null hoặc bằng Guid.Empty thì mới gán Guid mới
                    if (currentKeyValue == null || (Guid)currentKeyValue == Guid.Empty)
                    {
                        prKeyAccessor.Set(item, Guid.CreateVersion7());
                    }
                }
                result.Add(item);
            }
            return result;
        }
        public virtual async Task<List<TView>> GetAll<TView>(Dictionary<string, object>? parameters = null) where TView : class, new()
            => await _repository.GetAll<TView>();

        public virtual async Task<TView> GetById<TView>(string id) where TView : class, new()
        {
            var entity = await _repository.GetById<TView>(id);
            if (entity == null)
                throw new Exception("MSG_ENTITY_NULL");
            return entity;
            //return _mapper.Map<TView>(entity);
        }
        public virtual async Task<List<TView>> GetByIdlist<TView>(string[] ids) where TView : class
            => await _repository.GetByIdlist<TView>(string.Join(",", ids));
        public virtual async Task<List<TView>> GetByIdlist<TView>(string idlist) where TView : class
            => await _repository.GetByIdlist<TView>(idlist);

        public virtual async Task<PageView<TView>> GetAllPaging<TView>(Dictionary<string, object>? parameters = null) where TView : class, new()
            => await _repository.GetAllPagingAsync<TView>(parameters);
        //{
        //    PageView<TView> pageEntity = await _repository.GetAllPagingAsync<TView>(parameters);
        //    return pageEntity;
        //    //return new PageView<TViewModel>
        //    //{
        //    //    Total = pageEntity.Total,
        //    //    Items = _mapper.Map<List<TViewModel>>(pageEntity.Items)
        //    //};
        //}
        public virtual async Task<PageView<TView>> GetAllPaging<TView>(GridRequest request) where TView : class, new()
        {
            PageView<TView> pageEntity = await _repository.GetAllPagingAsync<TView>(request);
            return pageEntity;
        }
        public virtual async Task<PageView<TView>> GetAllData<TView>(Dictionary<string, object>? parameters = null) where TView : class, new()
        {
            // Tầng Service không nên thực hiện logic phân trang và filter,
            // mà nên ủy quyền cho Repository

            // 1. Gọi Repository để lấy dữ liệu phân trang (đã được lọc)
            PageView<TView> pagedData = await _repository.GetAllDataAsync<TView>(parameters);
            return pagedData;
            // 2. Chuyển đổi Items (List<Job_Tran_Status>) thành List<TViewModel>
            //PageView<TViewModel> PageViewModel = new PageView<TViewModel>()
            //{
            //    Total = pagedData.Total,
            //    Items = _mapper.Map<List<TViewModel>>(pagedData.Items),
            //};
            //return PageViewModel;
        }
        public virtual async Task<PageView<TView>> GetAllItems<TView>(Dictionary<string, object>? parameters = null) where TView : class, new()
        {
            PageView<TView> pagedData = await _repository.GetAllItemAsync<TView>(parameters);
            return pagedData;
        }
        public virtual async Task<PageView<TView>> GetPagingItems<TView>(Dictionary<string, object>? parameters = null) where TView : class, new()
        {
            PageView<TView> pageEntity = await _repository.GetPagingItemsAsync<TView>(parameters);
            return pageEntity;
        }

        /// <summary>
        /// Hàm đổi quy trình duyệt và tính toán Form trả ra cho UI và giữ chỗ để override do tên cột đặt khác nhau ko có điểm chung
        /// </summary>
        /// <typeparam name="TView"></typeparam>
        /// <param name="row"></param>
        /// <returns></returns>
        public virtual async Task<TView> ResetStep<TView>(TView row) 
            where TView : class, new()
        {
            return row ?? new TView();
        }

        public string TranslateSys(string valId, string text = "")
            => SysTranslateCache.TranslateSys(valId, !string.IsNullOrWhiteSpace(text) ? text : SysErrors.GetDefaultMessage(valId));
        public string Translate(string frmId, string valId, string text = "")
             => SysTranslateCache.Translate(frmId, valId, text);

        /// <summary>
        /// Hàm nạp dữ liệu quy trình duyệt còn thiếu
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="models"></param>
        /// <returns></returns>
        private async Task FetchListStep<T>(List<T> models)
        {
            var frKeyStepAccessor = AccessorCache.CreateField<T>("FR_KEY_STEP");
            var listStepAccessor = AccessorCache.CreateField<T>("LIST_STEP");
            /* tìm dữ liệu chưa được nạp */
            List<T> missingModel = models
                .Where(x => string.IsNullOrWhiteSpace(listStepAccessor.Get(x)?.ToString()))
                .Where(x => frKeyStepAccessor.Get(x) is Guid g && g != Guid.Empty).ToList();
            if (missingModel.Count > 0)
            {
                string[] FrKeySteps = missingModel.Select(r => frKeyStepAccessor.Get(r)!.ToString()!).ToArray();
                /* Nạp phần dữ liệu còn thiếu */
                var frkeyStepSevice = GetService<IJT_FrKey_StepService>();
                var frStepDict = await frkeyStepSevice.GetListStepByIds(FrKeySteps);
                foreach (var mis in missingModel)
                {
                    if (frKeyStepAccessor.Get(mis) is Guid key && frStepDict.TryGetValue(key, out var listStepValue))
                    {
                        // Nếu tồn tại key trong Dictionary, cập nhật giá trị vào cột LIST_STEP
                        listStepAccessor.Set(mis, listStepValue);
                    }
                }
            }
        }
        /// <summary>
        /// Điều kiện được phép gửi thông báo
        /// </summary>
        /// <param name="listStep"></param>
        /// <param name="step"></param>
        /// <returns></returns>
        private (bool Is_Zalo, bool Is_Send_Email, bool Is_Send_FCM, bool Is_Wecom) IsSendByStep(List<FrKey_Step> listStep, int step = 0)
        {
            if (listStep.Any())
            {
                List<FrKey_Step> matchedSteps = new List<FrKey_Step>();
                if (step == 0)
                {
                    var singleStep = listStep.FirstOrDefault(x => x.STEP_ID == 0);
                    if (singleStep != null)
                    {
                        matchedSteps.Add(singleStep);
                    }
                }
                else
                {
                    // Nếu step > 0 -> Lấy TẤT CẢ các dòng thỏa mãn STEP_ID == step
                    matchedSteps = listStep.Where(x => x.STEP_ID == step).ToList();
                }
                // Nếu tìm thấy các bước thỏa mãn, nạp vào Dictionary kết quả
                if (matchedSteps.Any())
                {
                    bool Is_Zalo = matchedSteps.Any(x => x.IS_ZALO == 1);
                    bool Is_Send_Email = matchedSteps.Any(x => x.IS_SEND_EMAIL == 1);
                    bool Is_Send_FCM = matchedSteps.Any(x => x.IS_SEND_FCM == 1);
                    bool Is_Wecom = matchedSteps.Any(x => x.IS_WECOM == 1);

                    return (Is_Zalo, Is_Send_Email, Is_Send_FCM, Is_Wecom);
                }
            }
            return (false, false, false, false);
        }
        public virtual async Task<Dictionary<string, StepInfo>> GetImportInfoAsync<T>(IPushBuilder<T> builder)
           where T : class
        {
            var models = builder.Models;

            // pushDict (Danh sách gửi thông báo) chứa kết quả: Key = Mã phòng ban Khóa chính, Value = StepInfo
            var pushDict = new Dictionary<string, StepInfo>();

            return pushDict;
        }
        public virtual async Task<Dictionary<string, StepInfo>> GetStepInfoAsync<T>(IPushBuilder<T> builder)
            where T : class
        {
            var models = builder.Models;
            var idAccessor = AccessorCache.CreateField<T>(IdField);
            var frKeyStepAccessor = AccessorCache.CreateField<T>("FR_KEY_STEP");
            var listStepAccessor = AccessorCache.CreateField<T>("LIST_STEP");
            var stepIdAccessor = AccessorCache.CreateField<T>("STEP_ID");
            var employeeIdAccessor = AccessorCache.CreateField<T>("EMPLOYEE_ID");
            var employeeIdRegAccessor = AccessorCache.CreateField<T>("EMPLOYEE_ID_REG");
            var nextEmpIdAccessor = AccessorCache.CreateField<T>("NEXT_EMPLOYEE_ID");
            var tranIdAccessor = AccessorCache.CreateField<T>("JOB_TRAN_ID");

            await FetchListStep(models);

            // pushDict (Danh sách gửi thông báo) chứa kết quả: Key = Khóa chính, Value = StepInfo
            var pushDict = new Dictionary<string, StepInfo>();
            // Bổ sung bộ nhớ đệm (Cache tạm) để tránh deserialize lại các chuỗi JSON giống hệt nhau
            var stepCacheByFrKey = new Dictionary<Guid, List<FrKey_Step>>();

            foreach (var m in models)
            {
                string listStepStr = listStepAccessor.Get(m)?.ToString() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(listStepStr))
                {
                    string id = idAccessor.Get(m)?.ToString() ?? string.Empty;
                    int step = stepIdAccessor.Get(m) as int? ?? 0;
                    string employeeId = employeeIdAccessor.Get(m)?.ToString()?.Trim() ?? string.Empty;
                    string employeeIdReg = employeeIdRegAccessor.Get(m)?.ToString()?.Trim() ?? string.Empty;
                    string nextEmployeeId = nextEmpIdAccessor.Get(m)?.ToString()?.Trim() ?? string.Empty;
                    
                    // Lấy Guid FR_KEY_STEP
                    Guid frKeyStep = frKeyStepAccessor.Get(m) as Guid? ?? Guid.Empty;
                    string tranId = tranIdAccessor.Get(m)?.ToString() ?? string.Empty;

                    // Kiểm tra xem danh sách step của frKeyStep này đã được parse sẵn trong cache chưa
                    if (!stepCacheByFrKey.TryGetValue(frKeyStep, out var listStep))
                    {
                        listStep = new List<FrKey_Step>();
                        try
                        {
                            listStep = JsonConvert.DeserializeObject<List<FrKey_Step>>(listStepStr) ?? new();
                        }
                        catch (JsonException) { }

                        if (frKeyStep != Guid.Empty)
                        {
                            stepCacheByFrKey[frKeyStep] = listStep;
                        }
                    }

                    if (!listStep.Any()) continue;

                    int maxStep = listStep.Where(x => x.JOB_TRAN_STATUS_ID is Job_Tran_Status_Const.APPROVED or Job_Tran_Status_Const.ACCEPT)
                        .Select(x => x.STEP_ID)
                        .OrderBy(x => x) // Sắp xếp tăng dần để lấy bước đầu tiên được duyệt (phòng hờ config lộn xộn 4, 5, 6 thì lấy 4)
                        .FirstOrDefault(); // Lấy luôn, nếu không có trả về 0 (hoặc int mặc định)

                    var Recipient = new List<string>();

                    /* Chỉ 1 người có quyền duyệt và xem thông báo */
                    bool isOnlyOneApprover = await JobTranCache.IsOnlyOneApprover(tranId);

                    if(step >= maxStep)
                    {
                        /* Đơn dã duyệt thì gửi cho nhân viên tạo đơn */
                        if (!string.IsNullOrWhiteSpace(employeeIdReg))
                            Recipient.Add(employeeIdReg);
                        else
                            Recipient.Add(employeeId);
                    }
                    else
                    {
                        /* Đơn đang duyệt thì gửi cho người duyệt tiếp theo */
                        if (isOnlyOneApprover)
                        {
                            /* TH chỉ 1 người duyệt được nhận */
                            if (!string.IsNullOrEmpty(nextEmployeeId))
                            {
                                Recipient.Add(nextEmployeeId);
                            }
                            else
                            {
                                // Lọc ra các dòng ở step hiện tại có mã nhân viên, sau đó ưu tiên lấy dòng có IS_DEFAULT = true
                                string? empNexter = listStep
                                    .Where(x => (x.STEP_ID == step + 1) && !string.IsNullOrWhiteSpace(x.STEP_EMPLOYEE_ID))
                                    .OrderByDescending(x => x.IS_DEFAUT) // Ưu tiên IS_DEFAUT = true lên đầu
                                    .Select(x => x.STEP_EMPLOYEE_ID!)
                                    .FirstOrDefault();

                                if (!string.IsNullOrEmpty(empNexter))
                                {
                                    Recipient.Add(empNexter);
                                }
                            }
                        }
                        else
                        {
                            /* TH chỉ nhiều người duyệt cùng cấp được nhận (cấp duyệt tiếp theo) */
                            var nexter = listStep
                                .Where(x => (x.STEP_ID == step + 1) && !string.IsNullOrWhiteSpace(x.STEP_EMPLOYEE_ID))
                                .OrderByDescending(x => x.IS_DEFAUT) // Ưu tiên IS_DEFAUT = true lên đầu
                                .Select(x => x.STEP_EMPLOYEE_ID!);
                            Recipient.AddRange(nexter);

                        }
                    }

                    List<FrKey_Step> matchedSteps = new List<FrKey_Step>();
                    if (step == 0)
                    {
                        var singleStep = listStep.FirstOrDefault(x => x.STEP_ID == 0);
                        if (singleStep != null)
                        {
                            matchedSteps.Add(singleStep);
                        }
                    }
                    else
                    {
                        // Nếu step > 0 -> Lấy TẤT CẢ các dòng thỏa mãn STEP_ID == step
                        matchedSteps = listStep.Where(x => x.STEP_ID == step).ToList();
                    }
                    // Nếu tìm thấy các bước thỏa mãn, nạp vào Dictionary kết quả
                    if (Recipient.Any())
                    {
                        /* Xác đinh đơn nào được gửi, đơn nào không được gửi */
                        var send = IsSendByStep(listStep, step);
                        {
                            /* Cho phép gửi thông báo FCM */
                            if (!builder.Is_Send_FCM && send.Is_Send_FCM)
                                builder.Is_Send_FCM = true;

                            /* Cho phép gửi email */
                            if (!builder.Is_Send_Email && send.Is_Send_Email)
                                builder.Is_Send_Email = true;

                            /* Cho phép gửi zalo */
                            if (!builder.Is_Zalo && send.Is_Zalo)
                                builder.Is_Zalo = true;

                            /* Cho phép gửi thông báo Wecom */
                            if (!builder.Is_Wecom && send.Is_Wecom)
                                builder.Is_Wecom = true;
                        }
                        /* Gán người nhận thông báo cho từng đơn */
                        pushDict[id] = new StepInfo
                        {
                            Step_Id = step,
                            Recipient = Recipient,
                            // Chỉ cần 1 dòng trong matchedSteps được tích -> trả về true, ngược lại false
                            Is_Zalo = send.Is_Zalo,
                            Is_Send_Email = send.Is_Send_Email,
                            Is_Send_FCM = send.Is_Send_FCM,
                            Is_Wecom = send.Is_Wecom
                        };
                    }
                }
            }

            return pushDict;
        }

        public virtual async Task SendPushAsync<T>(List<T> models, List<Job_TransactionModel> historys, Func<T, PushTemplate> funcTemplate) where T : class
        {
            var idAccessor = AccessorCache.CreateField<T>(IdField);
            // Cấp phát Instance mới cô lập hoàn toàn cho Execution Context hiện tại.
            // Dù có 1000 request hay task chạy song song cũng không sợ bị xáo trộn hay Clear nhầm!
            _messageCache.Value = new Dictionary<string, Fcm_Message>();
            try
            {
                if(UserContext.action == UserAction.WebImport)
                {
                    // Lấy thông tin và Gửi thông báo tới cấp duyệt
                    await this.WithPush<T>(models, historys, funcTemplate)
                        .GetImportInfoAsync()
                        .SendFidsAsync();
                }
                else
                {
                    // Lấy thông tin và Gửi thông báo tới cấp duyệt
                    await this.WithPush<T>(models, historys, funcTemplate)
                        .GetStepInfoAsync()
                        .SendFidsAsync();
                }
            }
            finally
            {
                // Xong việc thì dọn sạch dữ liệu để sẵn sàng cho lần dùng tiếp theo
                _messageCache.Value?.Clear();
            }
        }

        public virtual async Task SendFidsAsync<T>(IPushBuilder<T> builder)
            where T : class
        {
            var pushDict = builder.PushDict;
            var models = builder.Models;
            var historys = builder.Historys;
            var cache = _messageCache.Value;
            var idAccessor = AccessorCache.CreateField<T>(IdField);
            var tranIdAccessor = AccessorCache.CreateField<T>("JOB_TRAN_ID");
            var statusAccessor = AccessorCache.CreateField<T>("JOB_TRAN_STATUS_ID");
            var funcTemplate = builder.FuncTemplate;
            var FcmSevice = GetService<IFcm_Job_Tran_ConfigService>();
            foreach (var m in models)
            {
                string id = idAccessor.Get(m)?.ToString() ?? string.Empty;
                string tranId = tranIdAccessor.Get(m)?.ToString() ?? string.Empty;
                string status = statusAccessor.Get(m)?.ToString() ?? string.Empty;
                /* Nếu không tìm thấy thì bỏ qua và tiếp tiếp tục vòng lặp */
                if (!pushDict.TryGetValue(id, out var stepInfo))
                    continue;

                Job_TransactionModel? history = null;
                if (builder.HistoryDict is Dictionary<(string, string, string), Job_TransactionModel> historyDict)
                {
                    //Tìm dòng lịch sử cho trạng thái hiện tại
                    if (historyDict.TryGetValue((id, tranId, status), out var matchedHistory))
                    {
                        history = matchedHistory;
                    }
                }
                if(history == null)
                    continue;

                var template = funcTemplate?.Invoke(m) ?? new PushTemplate();
                if (stepInfo.Is_Send_FCM && !string.IsNullOrWhiteSpace(template.FcmTemplate))
                {
                    // Kiểm tra cache trước khi gọi service xuống DB
                    if (cache != null && !cache.TryGetValue(template.FcmTemplate, out var message))
                    {
                        var fcmMessage = await FcmSevice.GetMessageByIdlist(template.FcmTemplate);
                        if (fcmMessage != null && fcmMessage.Count > 0)
                        {
                            message = fcmMessage[0];
                            cache[template.FcmTemplate] = message; // Lưu vào cache của luồng hiện tại
                        }
                    }
                    if(cache != null)
                    {
                        /* Cần code thêm: Tìm ds Fids dựa trên stepInfo rồi truyền vào BuildPrepareMessage */
                        await builder.BuildPrepareMessage(m, history, cache[template.FcmTemplate]).SendFidAsync();
                    }
                }
            }
        }

        public async Task ErrorLogging<TErrorLog>(TErrorLog log, bool isSubstring = false, int length = 2000) where TErrorLog : class
        {
            if (isSubstring) {
                if (log is Error_Log l)
                {
                    if (l.ERROR_MESSAGE.Length > length)
                    {
                        l.ERROR_MESSAGE = l.ERROR_MESSAGE.Substring(0, length);
                    }
                }
            }
            await _repository.ErrorLoggingAsync(log); 
        }
        public async Task ActionLogging<TLogging>(TLogging log) where TLogging : class
        {
            if (log is Logging l)
            {
                l.DESCRIPTION = l.DESCRIPTION +
                        " - LocalNetworkAdd: " +
                        " - Computer: " + _machineName +
                        " - IP:" + GetIPAddress();
            }
            await _repository.ActionLoggingAsync(log);
        }
        public async Task ActionLogging(string actiontype, dynamic description, Exception? ex = null)
        {
            try
            {
                int type = _repository._config.GetValue<int>("SysLogging:Type", 0);
                if (type == (int)LoggingType.none)
                {
                    return;
                }
                else if (type == (int)LoggingType.log)
                {
                    /* Chú ý: UserContext sẽ bị ngắt hoặc chết khi cho vào trong Task.Run hoặc chạy bất đồng bộ => ko đc phép dùng trong các hàm gốc */
                    string userId = UserContext.userId ?? string.Empty;
                    string descript = string.Empty;
                    try
                    {
                        descript = JsonConvert.SerializeObject(description) + $@" {(ex?.Message ?? string.Empty)}";
                    }
                    catch (Exception serEx)
                    {
                        // Nếu serialize đối tượng dtos bị lỗi (thủ phạm gây IndexOutOfRangeException),
                        // ta ép nó gán chuỗi báo lỗi serialize thay vì để sập hàm
                        descript = $"[ActionLogging Serialization Error: {serEx.Message}] {(ex?.Message ?? string.Empty)}";
                    }
                    _ = Task.Run(async () =>
                    {
                        await this.ActionLogging(new Logging { USER_ID = userId, ACTION_TYPE = actiontype, DESCRIPTION = descript });
                    });
                }
            }
            catch { 
            
            }
        }
        public string GetIPAddress()
        {
            try
            {
                IPHostEntry myIP = Dns.GetHostEntry(_machineName);

                foreach (var address in myIP.AddressList)
                {
                    // Lọc lấy địa chỉ IPv4 (bỏ qua IPv6)
                    if (address.AddressFamily == AddressFamily.InterNetwork)
                    {
                        return address.ToString();
                    }
                }
            }
            catch
            {
                return "GET_IP_ERR";
            }
            return string.Empty;
        }
        public string GetLocalNetwork()
        {
            string local_network = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + " - " + UserContext.userId + " - " + UserContext.clientIp;
            local_network = local_network.Length > 99 ? local_network.Substring(0, 99) : local_network;
            return local_network;
        }
    }

}
