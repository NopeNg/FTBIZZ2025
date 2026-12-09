using FTSvnWeb.Server.Base.Singleton;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Data;
using System.Text.Json.Serialization;
namespace FTSvnWeb.Server.Base.Scoped
{
    public class TextKeyService
    {
        [JsonIgnore]
        private LanguageService _languageService;
        private SessionService _sessionService;
        private Dictionary<string, string> langPage = new Dictionary<string, string>();
        public TextKeyService(LanguageService languageService, SessionService sessionService)
        {
            _languageService = languageService;
            _sessionService = sessionService;
            //langPage = GetSessionLang(languageService, sessionService);
        }

        public Dictionary<string, string> GetSessionLang(LanguageService languageService, SessionService sessionService)
        {
            languageService.lang.TryGetValue(sessionService.lang, out var langCode);
            if(langCode != null && langCode.Count > 0)
            {
                langCode.TryGetValue(sessionService.USER_ID, out var langpage);
                if (langCode != null && langCode.Count > 0)
                {
                    return langpage ?? new Dictionary<string, string>();
                }
            }
            return new Dictionary<string, string>();
        }
        public void GetSessionLang()
        {
            Dictionary<string, string> merged = new Dictionary<string, string>();
            _languageService.lang.TryGetValue(_sessionService.lang, out var langCode);
            if (langCode != null && langCode.Count > 0)
            {
                try
                {
                    langCode.TryGetValue("Menu", out var langMenu);
                    if (langMenu != null && langMenu.Count > 0)
                    {
                        merged = langMenu;
                    }
                    langCode.TryGetValue("Job", out var langJob);
                    if (langJob != null && langJob.Count > 0)
                    {
                        merged = merged.Concat(langJob).ToDictionary(pair => pair.Key, pair => pair.Value);
                    }

                    langCode.TryGetValue(_sessionService.MENU_ID, out var langpage);
                    if (langpage != null && langpage.Count > 0)
                    {
                        /* xử lý khi bị trùng key: => group và ưu tiên lấy khóa đầu tiên trong langJob  */
                        merged = merged.Concat(langpage).GroupBy(d => d.Key).ToDictionary(d => d.Key, d => d.First().Value);
                    }
                    langPage = merged;
                }
                catch (ArgumentException aex)
                {
                    throw new ArgumentException("Trùng key: " + aex.Message)  ;
                }
                catch (Exception ex)
                {
                    throw new Exception("Lỗi => " + ex.Message);
                }

            }
        }

        /// <summary>
        /// Indexer để truy cập các giá trị dịch thuật từ thuộc tính Text.
        /// Sử dụng cú pháp: sessionService.Text["page_name"]["key_cần_dịch"]
        /// </summary>
        public string this[string key, string text]
        {
            get
            {
                if (langPage.TryGetValue(key, out var value))
                {
                    return !string.IsNullOrEmpty(value) ? value : text;
                }
                return text;
            }
        }
    }
}
