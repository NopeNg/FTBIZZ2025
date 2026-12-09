using FTSvn.Bussiness.Service.Auth;
using FTSvn.Bussiness.Service.Sys;
using FTSvn.Data.Entities.Auth;
using Main.Utilities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Share.Constants;
using Share.Permission;
using Share.Sys;
using Share.Utilities;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace FTSvn.Bussiness.Cache
{
    public static class SysTranslateCache
    {
        private static volatile bool _isLoaded = false;
        private static IServiceScopeFactory _scopeFactory = null!;
        private static readonly SemaphoreSlim _semaphore = new(1, 1);
        private static IConfiguration _configuration = null!;
        public static string Default { get; set; } = "VN";
        public static string LanguageList { get; set; } = "VN,EN,CN,JP,KR";
        private static bool _isConfigLoaded = false;
        private static readonly ConcurrentDictionary<string, byte> _pendingInserts = new(StringComparer.OrdinalIgnoreCase);
        public static readonly List<string> languages = new List<string>();
        public static ConcurrentDictionary<string, ConcurrentDictionary<string, ConcurrentDictionary<string, string>>> Cache
            = new ConcurrentDictionary<string, ConcurrentDictionary<string, ConcurrentDictionary<string, string>>>(StringComparer.OrdinalIgnoreCase);

        private static void EnsureReady()
        {
            if (_scopeFactory == null)
                throw new InvalidOperationException("SysTranslateCache chưa được khởi tạo qua pipeline khởi động.");
        }
        internal static void Initialize(IServiceScopeFactory scopeFactory, IConfiguration configuration)
        {
            _scopeFactory = scopeFactory;
            _configuration = configuration;
            EnsureReady();
        }
        public static async Task LoadCache()
        {
            if (_isLoaded)
            {
                return;
            }
            await ReloadAsync();
        }

        public static async Task ReloadAsync()
        {
            await _semaphore.WaitAsync();
            try
            {
                if (!_isConfigLoaded)
                {
                    Default = _configuration["AppSettings:Language"]?.ToString() ?? "VN";
                    LanguageList = _configuration["AppSettings:LanguageList"]?.ToString() ?? "VN,EN,CN,JP,KR";
                    string currentLang = Default.Trim();
                    List<string> listLanguages = LanguageList
                        .Split(',')
                        .Select(x => x.Trim())
                        .Where(x => !string.IsNullOrWhiteSpace(x)).ToList();

                    if (!listLanguages.Contains(currentLang, StringComparer.OrdinalIgnoreCase))
                    {
                        listLanguages.Add(currentLang);
                    }

                    foreach (string item in listLanguages)
                    {
                        if (!string.IsNullOrWhiteSpace(item) && !languages.Contains(item, StringComparer.OrdinalIgnoreCase))
                        {
                            languages.Add(item);
                        }
                    }
                    _isConfigLoaded = true;
                }

                List<Sys_TranslateModel> translates;
                using (var scope = _scopeFactory.CreateScope())
                {
                    // Lấy các service scoped từ scope này
                    var translateService = scope.ServiceProvider.GetRequiredService<ISys_TranslateService>();
                    translates = await translateService.GetAllAsync();
                }

                /* Lúc khởi động thì phải khởi tạo để tránh sập hệ thống */
                if (translates == null || !translates.Any())
                {
                    if (Cache.Keys.Count > 0) return;

                    var initCache = new ConcurrentDictionary<string, ConcurrentDictionary<string, ConcurrentDictionary<string, string>>>(StringComparer.OrdinalIgnoreCase);
                    foreach (string lang in languages)
                    {
                        initCache.GetOrAdd(lang, _ => new ConcurrentDictionary<string, ConcurrentDictionary<string, string>>(StringComparer.OrdinalIgnoreCase));
                    }
                    // 5. Hoán đổi an toàn bằng Interlocked.Exchange
                    Interlocked.Exchange(ref Cache, initCache);
                    _isLoaded = true;
                    return;
                }

                // Tạo cây cache nháp hoàn toàn độc lập (Local Temp Cache)
                var newCache = new ConcurrentDictionary<string, ConcurrentDictionary<string, ConcurrentDictionary<string, string>>>(StringComparer.OrdinalIgnoreCase);
                foreach (var item in translates)
                {
                    string formId = string.IsNullOrWhiteSpace(item.FORM_ID) ? "SYS" : item.FORM_ID.Trim();
                    string valueId = item.VALUE_ID?.Trim() ?? string.Empty;

                    if (!string.IsNullOrWhiteSpace(valueId))
                    {
                        foreach (string lang in languages)
                        {
                            string text = lang.ToUpper() switch
                            {
                                "VN" => item.VN,
                                "CN" => item.CN,
                                "EN" => item.EN,
                                "JP" => item.JP,
                                "KR" => item.KR,
                                "LAOS" => item.LAOS,
                                _ => string.Empty
                            } ?? string.Empty;

                            var formCache = newCache
                                .GetOrAdd(lang, _ => new ConcurrentDictionary<string, ConcurrentDictionary<string, string>>(StringComparer.OrdinalIgnoreCase))
                                .GetOrAdd(formId, _ => new ConcurrentDictionary<string, string>(StringComparer.OrdinalIgnoreCase));

                            formCache[valueId] = text;
                        }
                    }
                }

                // 5. Hoán đổi an toàn bằng Interlocked.Exchange
                Interlocked.Exchange(ref Cache, newCache);
                _isLoaded = true;
            }
            finally { _semaphore.Release(); }
            // Tạo một scope tạm thời để dùng các Scoped Service
        }

        /// <summary>
        /// Hàm Lấy hoặc update dữ liệu phần dịch bảng Sys_Translate (dùng cho tableName, formId hoặc menuId)
        /// </summary>
        public static string Translate(string language, string frmId, string valId, string text = "")
        {
            string valueText = !string.IsNullOrWhiteSpace(text) ? text : valId;
            if (string.IsNullOrWhiteSpace(valId) || string.IsNullOrWhiteSpace(language))
                return valueText;

            string formId = !string.IsNullOrWhiteSpace(frmId) ? frmId.Trim() : "SYS";
            string valueId = valId.Trim();

            // 1. Thử lấy giá trị từ Cache tĩnh theo ngôn ngữ hiện tại
            if (Cache.TryGetValue(language, out var langCache) &&
                langCache.TryGetValue(formId, out var formCache) &&
                formCache.TryGetValue(valueId, out string? cachedText))
            {
                return cachedText ?? text; // Đã tìm thấy trong cache -> Trả về luôn
            }

            string uniqueKey = $"{formId}_{valueId}_{language}";
            // Chỉ gọi Task.Run nếu key này chưa có trong danh sách đang xử lý ngầm
            if (_pendingInserts.TryAdd(uniqueKey, 0))
            {
                Task.Run(async () =>
                {
                    // Lấy scope từ IServiceScopeFactory đã được lưu tĩnh hoặc thông qua Common Service Locator / DI container
                    // Hoặc nếu bạn có cách gọi service qua scopeFactory tĩnh, ví dụ:
                    // using var scope = SysTranslateCacheService.ScopeFactory.CreateScope();

                    try
                    {
                        // Mượn scope an toàn từ _scopeFactory để gọi DB chèn bản ghi mới
                        using (var scope = _scopeFactory.CreateScope())
                        {
                            var translateService = scope.ServiceProvider.GetRequiredService<ISys_TranslateService>();
                            // Gọi hàm insert của bạn xuống database
                            await translateService.InsertTranslate(language, formId, valueId, valueText);
                        }
                    }
                    catch (Exception)
                    {
                        // Bắt lỗi ngầm để tránh crash ứng dụng
                    }
                    finally
                    {
                        _pendingInserts.TryRemove(uniqueKey, out _);
                    }
                });
            }

            return valueText;
        }

        public static ConcurrentDictionary<string, string> Translate(string language, string frmId, Type type)
        {
            string formId = frmId?.Trim() ?? string.Empty;

            MetadataModel modelMeta = MetaDataForModel.GetMeta(type);

            if (string.IsNullOrWhiteSpace(language) || string.IsNullOrWhiteSpace(formId) || modelMeta == null)
            {
                return new ConcurrentDictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            }
            
            // 1. Thử lấy giá trị từ Cache tĩnh theo ngôn ngữ hiện tại
            ConcurrentDictionary<string, string> targetFormCache = null!;
            if (Cache.TryGetValue(language, out var langCache) &&
                langCache.TryGetValue(formId, out var formCache))
            {
                targetFormCache = formCache;
            }

            //2. Biến Metadata của Model thành danh sách valueDefaults 
            // (Kết hợp bốc luôn text đã dịch từ cache cũ nếu có)
            var valueDefaults = modelMeta.Properties
                .Where(p => !string.IsNullOrWhiteSpace(p.Name))
                .Select(p => new TranslateValueDefault
                {
                    res_id = formId + "_" + p.Name,
                    form_id = formId,
                    value_id = p.Name,
                    value_text = (targetFormCache != null && targetFormCache.TryGetValue(p.Name, out var cachedText) && !string.IsNullOrEmpty(cachedText))
                                 ? cachedText
                                 : p.Name
                })
                .ToList();


            // 3. Nếu model rỗng props, nhưng trong cache đã có sẵn dữ liệu -> Trả thẳng cache luôn cho an toàn
            if (valueDefaults.Count == 0)
            {
                return targetFormCache ?? new ConcurrentDictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            }
            // 4. Nếu có cache, kiểm tra xem có bị thiếu cột mới nào so với Model không
            if (targetFormCache != null)
            {
                var missingKeys = valueDefaults
                    .Where(x => !string.IsNullOrWhiteSpace(x.value_id))
                    .Select(x => x.value_id)
                    .Where(modelKey => !targetFormCache.ContainsKey(modelKey))
                    .ToList();

                // Nếu đủ 100% không thiếu cột nào -> Trả cache luôn, siêu tốc!
                if (missingKeys.Count == 0)
                {
                    return targetFormCache;
                }
            }


            string uniqueKey = $"{formId}_{language}";
            // Chỉ gọi Task.Run nếu key này chưa có trong danh sách đang xử lý ngầm
            if (_pendingInserts.TryAdd(uniqueKey, 0))
            {
                Task.Run(async () =>
                {
                    // Lấy scope từ IServiceScopeFactory đã được lưu tĩnh hoặc thông qua Common Service Locator / DI container
                    // Hoặc nếu bạn có cách gọi service qua scopeFactory tĩnh, ví dụ:
                    // using var scope = SysTranslateCacheService.ScopeFactory.CreateScope();

                    try
                    {
                        // Mượn scope an toàn từ _scopeFactory để gọi DB chèn bản ghi mới
                        using (var scope = _scopeFactory.CreateScope())
                        {
                            var translateService = scope.ServiceProvider.GetRequiredService<ISys_TranslateService>();
                            // Gọi hàm insert của bạn xuống database
                            await translateService.InsertTranslate(language, formId, valueDefaults);
                        }
                    }
                    catch (Exception)
                    {
                        // Bắt lỗi ngầm để tránh crash ứng dụng
                    }
                    finally
                    {
                        _pendingInserts.TryRemove(uniqueKey, out _);
                    }
                });
            }

            // 3. Đổ thẳng valueDefaults ra một ConcurrentDictionary trả về luôn làm fallback cache ngay lập tức
            var fallbackCache = new ConcurrentDictionary<string, string>(
                valueDefaults
                    .Where(x => !string.IsNullOrWhiteSpace(x.value_id))
                    .ToDictionary(
                        x => x.value_id,
                        x => x.value_text ?? string.Empty,
                        StringComparer.OrdinalIgnoreCase
                    ),
                StringComparer.OrdinalIgnoreCase
            );
            return fallbackCache;
        }

        /// <summary>
        /// Hàm Lấy hoặc update dữ liệu phần dịch bảng Sys_Translate (dùng cho tableName, formId hoặc menuId)
        /// </summary>
        public static string Translate(string frmId, string valId, string text = "")
            => Translate(UserContext.languageId, frmId, valId, text);

        /// <summary>
        /// Hàm Lấy hoặc update dữ liệu phần dịch hệ thống SYS
        /// </summary>
        public static string TranslateSys(string language, string valId, string text)
            => Translate(language, "SYS", valId, text);
        /// <summary>
        /// Hàm Lấy hoặc update dữ liệu phần dịch hệ thống SYS
        /// </summary>
        public static string TranslateSys(string valId, string text)
            => TranslateSys(UserContext.languageId, valId, text);
        public static string TranslateSys(string valId)
            => TranslateSys(valId, SysErrors.GetDefaultMessage(valId));
    }

    public class SysTranslateReloadTask : IStartupTask
    {
        public async Task ExecuteAsync(IServiceProvider sp)
        {
            var scopeFactory = sp.GetRequiredService<IServiceScopeFactory>();
            var configuration = sp.GetRequiredService<IConfiguration>();
            SysTranslateCache.Initialize(scopeFactory, configuration);
            await SysTranslateCache.ReloadAsync();
        }
    }
}
