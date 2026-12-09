using FTSvn.Bussiness.Cache;
using FTSvn.Data.Entities.Auth;
using FTSvn.Data.Entities.Sys;
using FTSvn.Data.Repositories.Sys;
using Main;
using Main.Extensions;
using Main.Utilities;
using MapsterMapper;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Ocsp;
using Share.Auth;
using Share.Constants;
using Share.Sys;
using Share.Utilities;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace FTSvn.Bussiness.Service.Sys
{
    public interface ISys_TranslateService : IService<Sys_Translate>
    {
        Task<List<Sys_TranslateModel>> GetAllAsync();
        Task InsertTranslate(string language, string formId, string valueId, string value);
        Task InsertTranslate(string language, string formId, List<TranslateValueDefault> valueDefaults);
        ConcurrentDictionary<string, string> GetTranslateByForm(string formId);
    }

    public class Sys_TranslateService : Service<Sys_Translate>, ISys_TranslateService
    {
        private readonly ISys_TranslateRepository _repo;

        public Sys_TranslateService(ISys_TranslateRepository repo, IMapper mapper)
            : base(repo, mapper)
        {
            _repo = repo;
        }
        public async Task<List<Sys_TranslateModel>> GetAllAsync()
        {
            return await _repo.GetAllAsync<Sys_TranslateModel>();
        }

        public async Task InsertTranslate(string language, string formId, string valueId, string value)
        {
            if (string.IsNullOrEmpty(language) || string.IsNullOrEmpty(formId) || string.IsNullOrEmpty(valueId))
            {
                throw new Exception("MSG_RES_ID_NULL");
            }
            string res_id = formId + "_" + valueId;
            var row = await _repo.GetById<Sys_TranslateModel>(res_id);
            if (row != null && !string.IsNullOrWhiteSpace(row.RES_ID))
            {
                // Đã có rồi thì thoát luôn, không làm gì cả, khỏi mở transaction tốn kém!
                return;
            }

            Sys_Translate entity = new();
            using DbTransaction tran = await _repo.BeginTransactionAsync();
            try
            {
                row = new Sys_TranslateModel
                {
                    RES_ID = res_id,
                    FORM_ID = formId,
                    VALUE_ID = valueId
                };
                // Gán giá trị trực tiếp
                row.SetText(language, value);

                if (SysTranslateCache.Cache.Keys.Count == 0)
                {
                    /* nếu bảng rổng thì khởi tạo các loại ngôn ngữ */
                    foreach (string lang in SysTranslateCache.languages)
                    {
                        var langCache = SysTranslateCache.Cache.GetOrAdd(lang, _ => new ConcurrentDictionary<string, ConcurrentDictionary<string, string>>(StringComparer.OrdinalIgnoreCase));
                    }
                }
                // Đồng bộ an toàn vào Cache hiện tại không làm gián đoạn hệ thống
                foreach (string lang in SysTranslateCache.languages)
                {
                    // Gán giá trị mặc định cho tất cả ngôn ngữ khi insert
                    row.SetText(lang, value);
                }

                // 2. Dùng Mapper để cập nhật các thuộc tính từ DTO vào Business Model hiện tại
                _mapper.Map(row, entity);
                // 3. Bật cờ né trigger khi insert (Khi insert t ko muốn load lại cache tự động)
                await _repo.SkipTrackerOnAsync(tran);
                // 4. Thực hiện insert
                int count = await _repo.Insert(entity, tran);
                /* Commit */
                await _repo.CommitTransactionAsync(tran);

                if (count > 0)
                {
                    /* Nếu đã insert database thành công thì gán giá trị mặc định cho cache */
                    foreach (string lang in SysTranslateCache.languages)
                    {
                        var targetFormCache = SysTranslateCache.Cache
                            .GetOrAdd(lang, _ => new ConcurrentDictionary<string, ConcurrentDictionary<string, string>>(StringComparer.OrdinalIgnoreCase))
                            .GetOrAdd(formId, _ => new ConcurrentDictionary<string, string>(StringComparer.OrdinalIgnoreCase));
                        if (targetFormCache != null)
                        {
                            targetFormCache[valueId] = value;
                        }
                    }
                }
            }
            catch (Exception)
            {
                /* Rollback */
                await _repo.RollbackTransactionAsync(tran);
                throw;
            }

        }
        public async Task InsertTranslate(string language, string formId, List<TranslateValueDefault> valueDefaults)
        {
            if (string.IsNullOrEmpty(language))
                throw new Exception(TranslateSys(SysErrors.ArgumentInvaid) + ": " + nameof(language));
            if (string.IsNullOrEmpty(formId))
                throw new Exception(TranslateSys(SysErrors.ArgumentInvaid) + ": " + nameof(formId));
            if (valueDefaults == null || valueDefaults.Count == 0)
                throw new Exception(TranslateSys(SysErrors.ArgumentInvaid) + ": " + nameof(valueDefaults));

            var dictItems = valueDefaults
                .Where(x => !string.IsNullOrWhiteSpace(x.value_id))
                .DistinctBy(x => formId + "_" + x.value_id, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(
                    x => formId + "_" + x.value_id,
                    x => x.value_text,
                    StringComparer.OrdinalIgnoreCase
                );

            if (dictItems.Count == 0) return;

            var validItems = valueDefaults
                .Where(x => !string.IsNullOrWhiteSpace(x.value_id))
                .DistinctBy(x => formId + "_" + x.value_id, StringComparer.OrdinalIgnoreCase)
                .Select(x => new {
                    res_id = formId + "_" + x.value_id,
                    form_id = formId,
                    x.value_id,
                    x.value_text,
                }).ToList();
            
            try
            {
                string jsonInput = System.Text.Json.JsonSerializer.Serialize(validItems, new System.Text.Json.JsonSerializerOptions
                {
                    PropertyNamingPolicy = null // Giữ nguyên tên thuộc tính y hệt như trong code (không tự ý đổi thành chữ thường)
                });
                var rows = await _repo.GetMissingFromJsonAsync<Sys_TranslateModel>(jsonInput);
                if (rows == null || rows.Count == 0)
                    throw new Exception(TranslateSys(SysErrors.RowsNull));

                foreach(var row in rows)
                {
                    string valueText = dictItems.GetValue<string>(row.RES_ID, row.VALUE_ID) ?? row.VALUE_ID;
                    // Gán giá trị trực tiếp không dùng reflection
                    row.SetText(language, valueText);

                    if (SysTranslateCache.Cache.Keys.Count == 0)
                    {
                        /* Nếu bảng rỗng thì khởi tạo các loại ngôn ngữ */
                        foreach (string lang in SysTranslateCache.languages)
                        {
                            var langCache = SysTranslateCache.Cache.GetOrAdd(lang, _ => new ConcurrentDictionary<string, ConcurrentDictionary<string, string>>(StringComparer.OrdinalIgnoreCase));
                        }
                    }
                    // Đồng bộ an toàn vào Cache hiện tại không làm gián đoạn hệ thống
                    foreach (string lang in SysTranslateCache.languages)
                    {
                        // Gán giá trị mặc định cho tất cả ngôn ngữ khi insert
                        row.SetText(lang, valueText);
                    }
                }
                // 2. Dùng Mapper để cập nhật các thuộc tính từ DTO vào Business Model hiện tại
                var entities = _mapper.Map<List<Sys_Translate>>(rows);

                using DbTransaction tran = await _repo.BeginTransactionAsync();
                try 
                {
                    // 3. Bật cờ né trigger khi insert (Khi insert t ko muốn load lại cache tự động)
                    await _repo.SkipTrackerOnAsync(tran);
                    // 3. Gọi Repository để thực hiện insert
                    int count = await _repo.Insert(entities, tran);
                    /* Commit */
                    await _repo.CommitTransactionAsync(tran);
                    if (count > 0)
                    {
                        /* Nếu đã insert database thành công thì gán giá trị mặc định cho cache */
                        foreach (var row in rows)
                        {
                            string valueId = row.VALUE_ID;
                            // Đồng bộ an toàn vào Cache hiện tại không làm gián đoạn hệ thống
                            foreach (string lang in SysTranslateCache.languages)
                            {
                                // Gán giá trị mặc định cho tất cả ngôn ngữ khi insert
                                string valueText = row.GetText(lang);

                                var targetFormCache = SysTranslateCache.Cache
                                    .GetOrAdd(lang, _ => new ConcurrentDictionary<string, ConcurrentDictionary<string, string>>(StringComparer.OrdinalIgnoreCase))
                                    .GetOrAdd(formId, _ => new ConcurrentDictionary<string, string>(StringComparer.OrdinalIgnoreCase));
                                if (targetFormCache != null)
                                {
                                    targetFormCache[valueId] = valueText;
                                }
                            }
                        }
                    }
                    
                }
                catch (Exception)
                {
                    /* Rollback */
                    await _repo.RollbackTransactionAsync(tran);
                    throw;
                }
            }
            catch (Exception)
            {
                throw;
            }

        }

        public ConcurrentDictionary<string, string> GetTranslateByForm(string formId)
        {
            if (string.IsNullOrWhiteSpace(formId))
            {
                return new ConcurrentDictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            }
            var modelType = TranslateForm.GetTranslateForm(formId);
            if (modelType != null)
            {
               return SysTranslateCache.Translate(UserContext.languageId, formId, modelType);
            }
            return new ConcurrentDictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        }
    }
}
